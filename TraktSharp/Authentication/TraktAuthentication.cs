using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Exceptions;
using TraktSharp.Http;

namespace TraktSharp.Authentication;

/// <summary>
///     Signs users in with OAuth and holds the current access token. Supports the authorization code flow (with PKCE,
///     recommended), the device code flow, token refresh and revocation. All OAuth calls go to
///     <see cref="TraktClientOptions.AuthBaseUri" />.
/// </summary>
public sealed class TraktAuthentication {

	private readonly TraktClient _client;

	private readonly SemaphoreSlim _refreshLock = new(1, 1);

	private TraktAccessToken? _accessToken;

	internal TraktAuthentication(TraktClient client) {
		_client = client;
		_accessToken = client.Options.AccessToken;
	}

	/// <summary>
	///     The current access token. Set this to restore a stored token. TraktSharp replaces it after a sign-in or refresh
	///     and raises <see cref="AccessTokenChanged" />.
	/// </summary>
	public TraktAccessToken? AccessToken {
		get => _accessToken;
		set {
			if (ReferenceEquals(_accessToken, value)) {
				return;
			}

			_accessToken = value;
			AccessTokenChanged?.Invoke(this, new TraktAccessTokenChangedEventArgs(value));
		}
	}

	/// <summary>Whether an access token is set.</summary>
	public bool IsAuthenticated => !string.IsNullOrEmpty(_accessToken?.AccessToken);

	/// <summary>
	///     Raised when the access token changes, including after an automatic refresh. Refresh tokens are single-use, so
	///     store the new token here.
	/// </summary>
	public event EventHandler<TraktAccessTokenChangedEventArgs>? AccessTokenChanged;

	private TraktClientOptions Options => _client.Options;

	/// <summary>
	///     Builds the URL to send the user to for the authorization code flow. PKCE is used by default, which is
	///     Trakt's recommended way to sign users in and does not need the client secret.
	/// </summary>
	/// <param name="usePkce">Add a PKCE code challenge. Keep the returned request for the token exchange.</param>
	/// <param name="state">An anti-forgery value. A random one is generated if omitted.</param>
	/// <param name="signup">Show the sign-up page first.</param>
	/// <param name="forceLogin">Make the user sign in even if they already are.</param>
	public TraktAuthorizationRequest CreateAuthorizationRequest(bool usePkce = true, string? state = null, bool signup = false, bool forceLogin = false) {
		RequireClientId();
		state ??= CreateRandomString(16);
		var codeVerifier = usePkce ? CreateRandomString(64) : null;
		var query = new List<KeyValuePair<string, string>> {
			new("response_type", "code"),
			new("client_id", Options.ClientId),
			new("redirect_uri", Options.RedirectUri),
			new("state", state)
		};
		if (codeVerifier != null) {
			query.Add(new KeyValuePair<string, string>("code_challenge", CreateCodeChallenge(codeVerifier)));
			query.Add(new KeyValuePair<string, string>("code_challenge_method", "S256"));
		}

		if (signup) {
			query.Add(new KeyValuePair<string, string>("signup", "true"));
		}

		if (forceLogin) {
			query.Add(new KeyValuePair<string, string>("prompt", "login"));
		}

		var queryString = string.Join("&", query.Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value)}"));
		return new TraktAuthorizationRequest(new Uri(Options.AuthBaseUri, $"oauth/authorize?{queryString}"), state, codeVerifier, Options.RedirectUri);
	}

	/// <summary>
	///     Completes the authorization code flow from the URL Trakt redirected to: checks the state, then exchanges the
	///     code for an access token and stores it in <see cref="AccessToken" />.
	/// </summary>
	/// <param name="redirectUri">The full URL Trakt redirected the user to.</param>
	/// <param name="request">The request returned by <see cref="CreateAuthorizationRequest" />.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <exception cref="InvalidOperationException">The state does not match, or the redirect has no code.</exception>
	public Task<TraktAccessToken> ExchangeRedirectAsync(Uri redirectUri, TraktAuthorizationRequest request, CancellationToken cancellationToken = default) {
		if (redirectUri == null) {
			throw new ArgumentNullException(nameof(redirectUri));
		}

		if (request == null) {
			throw new ArgumentNullException(nameof(request));
		}

		var query = ParseQuery(redirectUri.Query);
		if (query.TryGetValue("error", out var error)) {
			throw new InvalidOperationException($"Trakt sign-in failed: {error}");
		}

		if (!query.TryGetValue("state", out var state) || !string.Equals(state, request.State, StringComparison.Ordinal)) {
			throw new InvalidOperationException("The state in the redirect does not match the sign-in request. The request may have been forged.");
		}

		if (!query.TryGetValue("code", out var code) || string.IsNullOrEmpty(code)) {
			throw new InvalidOperationException("The redirect does not contain an authorization code.");
		}

		return ExchangeCodeAsync(code, request.CodeVerifier, cancellationToken);
	}

	/// <summary>Exchanges an authorization code for an access token and stores it in <see cref="AccessToken" />.</summary>
	/// <param name="code">The <c>code</c> from the redirect.</param>
	/// <param name="codeVerifier">The PKCE code verifier, when PKCE was used. Otherwise the client secret is sent.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public async Task<TraktAccessToken> ExchangeCodeAsync(string code, string? codeVerifier = null, CancellationToken cancellationToken = default) {
		RequireClientId();
		var body = new Dictionary<string, string?> {
			["code"] = code,
			["client_id"] = Options.ClientId,
			["client_secret"] = codeVerifier == null ? Options.ClientSecret : null,
			["redirect_uri"] = Options.RedirectUri,
			["grant_type"] = "authorization_code",
			["code_verifier"] = codeVerifier
		};
		var token = await _client.Http.SendAsync<TraktAccessToken>(TraktRequest.Post(TraktAuthRequirement.None, "oauth/token").OnAuthHost().WithBody(Compact(body)), cancellationToken).ConfigureAwait(false);
		AccessToken = token;
		return token;
	}

	/// <summary>
	///     Gets a new access token using the refresh token, and stores it in <see cref="AccessToken" />. TraktSharp does
	///     this automatically when <see cref="TraktClientOptions.AutoRefreshToken" /> is on.
	/// </summary>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <exception cref="InvalidOperationException">There is no refresh token.</exception>
	public async Task<TraktAccessToken> RefreshAccessTokenAsync(CancellationToken cancellationToken = default) {
		await _refreshLock.WaitAsync(cancellationToken).ConfigureAwait(false);
		try {
			return await RefreshCoreAsync(cancellationToken).ConfigureAwait(false);
		} finally {
			_refreshLock.Release();
		}
	}

	/// <summary>Refreshes the token unless another caller already replaced <paramref name="expected" />.</summary>
	internal async Task RefreshIfStillCurrentAsync(TraktAccessToken expected, CancellationToken cancellationToken) {
		await _refreshLock.WaitAsync(cancellationToken).ConfigureAwait(false);
		try {
			if (ReferenceEquals(_accessToken, expected)) {
				await RefreshCoreAsync(cancellationToken).ConfigureAwait(false);
			}
		} finally {
			_refreshLock.Release();
		}
	}

	private async Task<TraktAccessToken> RefreshCoreAsync(CancellationToken cancellationToken) {
		RequireClientId();
		var refreshToken = _accessToken?.RefreshToken;
		if (string.IsNullOrEmpty(refreshToken)) {
			throw new InvalidOperationException("There is no refresh token to use.");
		}

		var body = new Dictionary<string, string?> {
			["refresh_token"] = refreshToken,
			["client_id"] = Options.ClientId,
			["client_secret"] = Options.ClientSecret,
			["redirect_uri"] = Options.RedirectUri,
			["grant_type"] = "refresh_token"
		};
		var token = await _client.Http.SendAsync<TraktAccessToken>(TraktRequest.Post(TraktAuthRequirement.None, "oauth/token").OnAuthHost().WithBody(Compact(body)), cancellationToken).ConfigureAwait(false);
		AccessToken = token;
		return token;
	}

	/// <summary>Revokes the current access token (signs the user out of your app) and clears <see cref="AccessToken" />.</summary>
	/// <param name="cancellationToken">Cancels the request.</param>
	public async Task RevokeAccessTokenAsync(CancellationToken cancellationToken = default) {
		RequireClientId();
		var token = _accessToken?.AccessToken;
		if (!string.IsNullOrEmpty(token)) {
			var body = new Dictionary<string, string?> {
				["token"] = token,
				["client_id"] = Options.ClientId,
				["client_secret"] = Options.ClientSecret
			};
			await _client.Http.SendAsync(TraktRequest.Post(TraktAuthRequirement.None, "oauth/revoke").OnAuthHost().WithBody(Compact(body)), cancellationToken).ConfigureAwait(false);
		}

		AccessToken = null;
	}

	/// <summary>
	///     Starts the device code flow, for TVs, consoles, command line tools and other devices without a browser. Show
	///     the user <see cref="TraktDeviceCode.UserCode" /> and <see cref="TraktDeviceCode.VerificationUrl" />, then call
	///     <see cref="PollDeviceTokenAsync" />.
	/// </summary>
	/// <param name="cancellationToken">Cancels the request.</param>
	public async Task<TraktDeviceCode> GetDeviceCodeAsync(CancellationToken cancellationToken = default) {
		RequireClientId();
		var code = await _client.Http.SendAsync<TraktDeviceCode>(TraktRequest.Post(TraktAuthRequirement.None, "oauth/device/code").OnAuthHost().WithBody(new Dictionary<string, string> { ["client_id"] = Options.ClientId }), cancellationToken).ConfigureAwait(false);
		code.IssuedAt = DateTimeOffset.UtcNow;
		return code;
	}

	/// <summary>
	///     Polls until the user approves the device code, at the interval Trakt asked for, then stores the access token in
	///     <see cref="AccessToken" />.
	/// </summary>
	/// <param name="deviceCode">The codes from <see cref="GetDeviceCodeAsync" />.</param>
	/// <param name="cancellationToken">Stops polling.</param>
	/// <exception cref="TraktDeviceAuthorizationException">The code expired, was denied, was already used or is not valid.</exception>
	public async Task<TraktAccessToken> PollDeviceTokenAsync(TraktDeviceCode deviceCode, CancellationToken cancellationToken = default) {
		if (deviceCode == null) {
			throw new ArgumentNullException(nameof(deviceCode));
		}

		RequireClientId();
		var interval = TimeSpan.FromSeconds(Math.Max(1, deviceCode.Interval));
		while (true) {
			if (DateTimeOffset.UtcNow >= deviceCode.ExpiresAt) {
				throw new TraktDeviceAuthorizationException(TraktDeviceAuthorizationFailure.Expired);
			}

			await Task.Delay(interval, cancellationToken).ConfigureAwait(false);
			var body = new Dictionary<string, string?> {
				["code"] = deviceCode.DeviceCode,
				["client_id"] = Options.ClientId,
				["client_secret"] = Options.ClientSecret
			};
			try {
				var token = await _client.Http.SendAsync<TraktAccessToken>(TraktRequest.Post(TraktAuthRequirement.None, "oauth/device/token").OnAuthHost().WithoutRetries().WithBody(Compact(body)), cancellationToken).ConfigureAwait(false);
				if (token != null && !string.IsNullOrEmpty(token.AccessToken)) {
					AccessToken = token;
					return token;
				}
			} catch (TraktException ex) {
				switch ((int) ex.StatusCode) {
					case 400:
						break; // Pending: the user hasn't approved yet.
					case 429:
						interval += TimeSpan.FromSeconds(1); // Slow down.
						break;
					case 404:
						throw new TraktDeviceAuthorizationException(TraktDeviceAuthorizationFailure.InvalidCode);
					case 409:
						throw new TraktDeviceAuthorizationException(TraktDeviceAuthorizationFailure.AlreadyUsed);
					case 410:
						throw new TraktDeviceAuthorizationException(TraktDeviceAuthorizationFailure.Expired);
					case 418:
						throw new TraktDeviceAuthorizationException(TraktDeviceAuthorizationFailure.Denied);
					default:
						throw;
				}
			}
		}
	}

	private void RequireClientId() {
		if (string.IsNullOrWhiteSpace(Options.ClientId)) {
			throw new InvalidOperationException("TraktClientOptions.ClientId must be set.");
		}
	}

	private static Dictionary<string, string> Compact(Dictionary<string, string?> values) =>
		values.Where(p => !string.IsNullOrEmpty(p.Value)).ToDictionary(p => p.Key, p => p.Value!);

	private static string CreateRandomString(int bytes) {
		var buffer = new byte[bytes];
#if NET
		RandomNumberGenerator.Fill(buffer);
#else
		using (var rng = RandomNumberGenerator.Create()) {
			rng.GetBytes(buffer);
		}
#endif
		return Base64Url(buffer);
	}

	internal static string CreateCodeChallenge(string codeVerifier) {
#if NET
		var hash = SHA256.HashData(Encoding.ASCII.GetBytes(codeVerifier));
#else
		byte[] hash;
		using (var sha = SHA256.Create()) {
			hash = sha.ComputeHash(Encoding.ASCII.GetBytes(codeVerifier));
		}
#endif
		return Base64Url(hash);
	}

	private static string Base64Url(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

	private static Dictionary<string, string> ParseQuery(string query) {
		var result = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var part in query.TrimStart('?').Split(['&'], StringSplitOptions.RemoveEmptyEntries)) {
			var index = part.IndexOf('=');
			var key = WebUtility.UrlDecode(index < 0 ? part : part.Substring(0, index));
			var value = index < 0 ? string.Empty : WebUtility.UrlDecode(part.Substring(index + 1));
			result[key] = value;
		}

		return result;
	}

}

/// <summary>Raised when <see cref="TraktAuthentication.AccessToken" /> changes.</summary>
public sealed class TraktAccessTokenChangedEventArgs : EventArgs {

	internal TraktAccessTokenChangedEventArgs(TraktAccessToken? accessToken) => AccessToken = accessToken;

	/// <summary>The new token, or <c>null</c> after sign-out.</summary>
	public TraktAccessToken? AccessToken { get; }

}
