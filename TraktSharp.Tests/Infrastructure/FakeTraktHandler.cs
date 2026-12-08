using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Authentication;

namespace TraktSharp.Tests.Infrastructure;

/// <summary>A captured request, with its body read before the message is disposed.</summary>
public sealed record RecordedRequest(HttpMethod Method, Uri Uri, IReadOnlyDictionary<string, string> Headers, string? Body) {

	public string PathAndQuery => Uri.PathAndQuery;

	public string? Header(string name) => Headers.TryGetValue(name, out var value) ? value : null;

}

/// <summary>An <see cref="HttpMessageHandler" /> that records requests and replays queued responses.</summary>
public sealed class FakeTraktHandler : HttpMessageHandler {

	private readonly ConcurrentQueue<Func<HttpRequestMessage, HttpResponseMessage>> _responses = new();

	public List<RecordedRequest> Requests { get; } = [];

	public RecordedRequest LastRequest => Requests[^1];

	public FakeTraktHandler Respond(HttpStatusCode status, string? body = null, Action<HttpResponseMessage>? configure = null) {
		_responses.Enqueue(_ => {
			var response = new HttpResponseMessage(status) { Content = new StringContent(body ?? string.Empty, Encoding.UTF8, "application/json") };
			configure?.Invoke(response);
			return response;
		});
		return this;
	}

	public FakeTraktHandler RespondJson(string body, Action<HttpResponseMessage>? configure = null) => Respond(HttpStatusCode.OK, body, configure);

	public FakeTraktHandler RespondFile(string relativePath, Action<HttpResponseMessage>? configure = null) =>
		Respond(HttpStatusCode.OK, Fixture(relativePath), configure);

	public FakeTraktHandler RespondNoContent() => Respond(HttpStatusCode.NoContent);

	public static string Fixture(string relativePath) =>
		File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Response", relativePath.Replace('/', Path.DirectorySeparatorChar)));

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
		var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (var header in request.Headers) {
			headers[header.Key] = string.Join(",", header.Value);
		}

		string? body = null;
		if (request.Content != null) {
			foreach (var header in request.Content.Headers) {
				headers[header.Key] = string.Join(",", header.Value);
			}

			body = await request.Content.ReadAsStringAsync(cancellationToken);
		}

		Requests.Add(new RecordedRequest(request.Method, request.RequestUri!, headers, body));
		if (!_responses.TryDequeue(out var factory)) {
			throw new InvalidOperationException($"No response queued for {request.Method} {request.RequestUri}.");
		}

		var response = factory(request);
		response.RequestMessage = request;
		return response;
	}

}

/// <summary>Builds clients wired to a <see cref="FakeTraktHandler" />.</summary>
public static class TestClient {

	public const string ClientId = "test-client-id";

	public static TraktClient Create(FakeTraktHandler handler, Action<TraktClientOptions>? configure = null, TraktAccessToken? token = null) {
		var options = new TraktClientOptions {
			ClientId = ClientId,
			ClientSecret = "test-secret",
			RetryBaseDelay = TimeSpan.FromMilliseconds(1),
			MaxRetryDelay = TimeSpan.FromMilliseconds(50),
			AccessToken = token
		};
		configure?.Invoke(options);
		return new TraktClient(options, new HttpClient(handler));
	}

	public static TraktAccessToken Token(string accessToken = "access-1", string? refreshToken = "refresh-1", int expiresIn = 7776000, DateTimeOffset? createdAt = null) => new() {
		AccessToken = accessToken,
		RefreshToken = refreshToken,
		TokenType = "bearer",
		ExpiresIn = expiresIn,
		CreatedAt = (createdAt ?? DateTimeOffset.UtcNow).ToUnixTimeSeconds(),
		Scope = "public"
	};

}
