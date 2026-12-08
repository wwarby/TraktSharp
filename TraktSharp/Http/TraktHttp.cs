using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Exceptions;
using TraktSharp.Serialization;

namespace TraktSharp.Http;

/// <summary>Sends requests to the Trakt API: headers, authentication, retries, errors, pagination and JSON.</summary>
internal sealed class TraktHttp {

	private static readonly string _defaultUserAgent = $"TraktSharp/{typeof(TraktHttp).Assembly.GetName().Version?.ToString(3) ?? "1.0.0"}";

#if NET
	private static readonly Random _jitter = Random.Shared;
#else
	private static readonly Random _jitter = new();
#endif

	private readonly TraktClient _client;

	private readonly HttpClient _httpClient;

	internal TraktHttp(TraktClient client, HttpClient httpClient) {
		_client = client;
		_httpClient = httpClient;
	}

	private TraktClientOptions Options => _client.Options;

	internal async Task<T> SendAsync<T>(TraktRequest request, CancellationToken cancellationToken) {
		var (_, body, _) = await SendCoreAsync(request, cancellationToken).ConfigureAwait(false);
		return Deserialize<T>(body)!;
	}

	internal async Task<T?> SendOptionalAsync<T>(TraktRequest request, CancellationToken cancellationToken) where T : class {
		var (_, body, _) = await SendCoreAsync(request, cancellationToken).ConfigureAwait(false);
		return Deserialize<T>(body);
	}

	internal async Task SendAsync(TraktRequest request, CancellationToken cancellationToken) => await SendCoreAsync(request, cancellationToken).ConfigureAwait(false);

	internal async Task<TraktPagedList<T>> SendPagedAsync<T>(TraktRequest request, CancellationToken cancellationToken) {
		var (_, body, headers) = await SendCoreAsync(request, cancellationToken).ConfigureAwait(false);
		var items = Deserialize<List<T>>(body) ?? [];
		return new TraktPagedList<T>(items, Header(headers, "X-Pagination-Page"), Header(headers, "X-Pagination-Limit"), Header(headers, "X-Pagination-Page-Count"), Header(headers, "X-Pagination-Item-Count"));
	}

	internal async Task<IReadOnlyList<T>> SendListAsync<T>(TraktRequest request, CancellationToken cancellationToken) =>
		await SendAsync<List<T>?>(request, cancellationToken).ConfigureAwait(false) ?? [];

	internal static T? Deserialize<T>(string body) => string.IsNullOrWhiteSpace(body) ? default : JsonSerializer.Deserialize<T>(body.TrimStart('\uFEFF'), TraktJson.Options);

	private static string? Serialize(object? body) {
		if (body is Dictionary<string, object?> map) {
			// Dictionaries ignore DefaultIgnoreCondition, so leave out null entries here.
			body = map.Where(p => p.Value != null).ToDictionary(p => p.Key, p => p.Value);
		}

		return body == null ? null : JsonSerializer.Serialize(body, body.GetType(), TraktJson.Options);
	}

	private async Task<(HttpStatusCode Status, string Body, HttpResponseHeaders Headers)> SendCoreAsync(TraktRequest request, CancellationToken cancellationToken) {
		var auth = _client.Authentication;
		var sendToken = request.Auth == TraktAuthRequirement.Required || (request.Auth == TraktAuthRequirement.Optional && Options.SendTokenWhenOptional && auth.IsAuthenticated);
		if (request.Auth == TraktAuthRequirement.Required && !auth.IsAuthenticated) {
			throw new InvalidOperationException("This Trakt API method needs a signed-in user. Set Authentication.AccessToken or complete a sign-in flow first.");
		}

		if (sendToken && Options.AutoRefreshToken && auth.AccessToken is { } current && current.CanRefresh && current.IsExpired(Options.TokenRefreshMargin)) {
			await auth.RefreshIfStillCurrentAsync(current, cancellationToken).ConfigureAwait(false);
		}

		var requestBody = Serialize(request.Body);
		var baseUri = request.UseAuthHost ? Options.AuthBaseUri : Options.ApiBaseUri;
		var uri = new Uri(baseUri, request.BuildRelativeUri());
		var refreshedAfter401 = false;

		for (var attempt = 1;; attempt++) {
			using var message = new HttpRequestMessage(request.Method, uri);
			if (requestBody != null) {
				message.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");
			}

			message.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
			message.Headers.TryAddWithoutValidation("User-Agent", Options.UserAgent ?? _defaultUserAgent);
			if (!request.UseAuthHost) {
				message.Headers.TryAddWithoutValidation("trakt-api-key", Options.ClientId);
				message.Headers.TryAddWithoutValidation("trakt-api-version", Options.ApiVersion);
			}

			var token = sendToken ? auth.AccessToken?.AccessToken : null;
			if (!string.IsNullOrEmpty(token)) {
				message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
			}

			_client.OnBeforeRequest(new TraktRequestEventArgs(message, requestBody, attempt));
			var stopwatch = Stopwatch.StartNew();
			using var response = await _httpClient.SendAsync(message, HttpCompletionOption.ResponseContentRead, cancellationToken).ConfigureAwait(false);
#if NET
			var responseBody = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
#else
			var responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
#endif
			stopwatch.Stop();
			_client.OnAfterRequest(new TraktResponseEventArgs(message, requestBody, response, responseBody, stopwatch.Elapsed, attempt));

			if (response.IsSuccessStatusCode) {
				return (response.StatusCode, responseBody, response.Headers);
			}

			var status = (int) response.StatusCode;

			// An expired or revoked token: refresh once and try again.
			if (status == 401 && token != null && !refreshedAfter401 && Options.AutoRefreshToken && auth.AccessToken is { CanRefresh: true } stale && !request.UseAuthHost) {
				refreshedAfter401 = true;
				await auth.RefreshIfStillCurrentAsync(stale, cancellationToken).ConfigureAwait(false);
				attempt--;
				continue;
			}

			var retryAfter = GetRetryAfter(response);
			if (!request.RetriesDisabled && attempt <= Options.MaxRetries && IsRetryable(status, request.Method)) {
				var delay = retryAfter ?? Backoff(attempt);
				if (delay > Options.MaxRetryDelay) {
					delay = Options.MaxRetryDelay;
				}

				await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
				continue;
			}

			throw CreateException(request, message, requestBody, response, responseBody, retryAfter);
		}
	}

	private static bool IsRetryable(int status, HttpMethod method) =>
		status == 429 || (method == HttpMethod.Get && status is 500 or 502 or 503 or 504 or 520 or 521 or 522);

	private TimeSpan Backoff(int attempt) {
		var baseMs = Options.RetryBaseDelay.TotalMilliseconds * Math.Pow(2, attempt - 1);
		double jitter;
		lock (_jitter) {
			jitter = _jitter.NextDouble() * Options.RetryBaseDelay.TotalMilliseconds;
		}

		return TimeSpan.FromMilliseconds(baseMs + jitter);
	}

	private static TimeSpan? GetRetryAfter(HttpResponseMessage response) {
		var retryAfter = response.Headers.RetryAfter;
		if (retryAfter?.Delta is { } delta) {
			return delta;
		}

		if (retryAfter?.Date is { } date) {
			var wait = date - DateTimeOffset.UtcNow;
			return wait > TimeSpan.Zero ? wait : TimeSpan.Zero;
		}

		return null;
	}

	private static int? Header(HttpResponseHeaders headers, string name) =>
		headers.TryGetValues(name, out var values) && int.TryParse(values.FirstOrDefault(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : null;

	private static TraktException CreateException(TraktRequest request, HttpRequestMessage message, string? requestBody, HttpResponseMessage response, string responseBody, TimeSpan? retryAfter) {
		var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (var header in response.Headers.Concat(response.Content.Headers)) {
			headers[header.Key] = string.Join(",", header.Value);
		}

		string? error = null, description = null;
		DateTimeOffset? expiresAt = null;
		if (!string.IsNullOrWhiteSpace(responseBody)) {
			try {
				using var document = JsonDocument.Parse(responseBody);
				if (document.RootElement.ValueKind == JsonValueKind.Object) {
					error = ReadString(document.RootElement, "error");
					description = ReadString(document.RootElement, "error_description") ?? ReadString(document.RootElement, "message");
					if (ReadString(document.RootElement, "expires_at") is { } expires && DateTimeOffset.TryParse(expires, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed)) {
						expiresAt = parsed;
					}
				}
			} catch (JsonException) {
				// Not JSON (for example an HTML error page from a proxy); keep the raw body only.
			}
		}

		var context = new TraktErrorContext {
			StatusCode = response.StatusCode,
			Error = error,
			ErrorDescription = description,
			RequestMethod = request.Method.Method,
			RequestUri = message.RequestUri,
			RequestBody = requestBody,
			ResponseBody = responseBody,
			ResponseHeaders = headers
		};

		var status = (int) response.StatusCode;
		var reason = description ?? error ?? response.ReasonPhrase ?? "error";
		var text = $"Trakt API returned {status} for {request.Method.Method} /{request.Path}: {reason}";
		return status switch {
			400 => new TraktBadRequestException(text, context),
			401 => new TraktUnauthorizedException(text, context),
			403 => new TraktForbiddenException(text, context),
			404 => new TraktNotFoundException(text, context),
			405 => new TraktMethodNotFoundException(text, context),
			409 => new TraktConflictException(text, context, expiresAt),
			412 => new TraktPreconditionFailedException(text, context),
			420 => new TraktAccountLimitExceededException(text, context),
			422 => new TraktValidationException(text, context),
			423 => new TraktLockedUserAccountException(text, context),
			426 => new TraktVipRequiredException(text, context),
			429 => new TraktRateLimitExceededException(text, context, retryAfter),
			>= 500 => new TraktServerException(text, context),
			_ => new TraktException(text, context)
		};
	}

	private static string? ReadString(JsonElement element, string name) =>
		element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

}
