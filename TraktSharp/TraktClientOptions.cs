using System;
using TraktSharp.Authentication;

namespace TraktSharp;

/// <summary>Settings for a <see cref="TraktClient" />.</summary>
public sealed class TraktClientOptions {

	/// <summary>The redirect URI to use for apps that cannot receive a redirect (the code is shown to the user instead).</summary>
	public const string OutOfBandRedirectUri = "urn:ietf:wg:oauth:2.0:oob";

	/// <summary>Your app's Client ID, from <c>https://app.trakt.tv/settings/apps/api</c>. Sent with every request as <c>trakt-api-key</c>.</summary>
	public string ClientId { get; set; } = string.Empty;

	/// <summary>
	///     Your app's Client Secret, if it has one. Trakt has deprecated client secrets in favour of PKCE and no longer issues
	///     them to new apps; when this is null, TraktSharp leaves <c>client_secret</c> out of every request. Only set it in code
	///     that runs on your own server.
	/// </summary>
	public string? ClientSecret { get; set; }

	/// <summary>The redirect URI registered for your app. Defaults to <see cref="OutOfBandRedirectUri" />.</summary>
	public string RedirectUri { get; set; } = OutOfBandRedirectUri;

	/// <summary>The API host. Defaults to <see cref="TraktEnvironment.Production" />.</summary>
	public Uri ApiBaseUri { get; set; } = TraktEnvironment.Production;

	/// <summary>The OAuth host. Defaults to <see cref="TraktEnvironment.Auth" />.</summary>
	public Uri AuthBaseUri { get; set; } = TraktEnvironment.Auth;

	/// <summary>The value of the <c>trakt-api-version</c> header. Defaults to <c>2</c>.</summary>
	public string ApiVersion { get; set; } = "2";

	/// <summary>
	///     The <c>User-Agent</c> header. Trakt asks apps to identify themselves, for example <c>MyApp/1.0.0</c>.
	///     Defaults to <c>TraktSharp/{version}</c>.
	/// </summary>
	public string? UserAgent { get; set; }

	/// <summary>An access token to start with, for example one restored from storage.</summary>
	public TraktAccessToken? AccessToken { get; set; }

	/// <summary>
	///     If <c>true</c> (the default), an expired or nearly expired access token is refreshed automatically before a
	///     request, and once more after a <c>401</c> response, when a refresh token is available.
	/// </summary>
	public bool AutoRefreshToken { get; set; } = true;

	/// <summary>How long before expiry an access token is treated as expired. Defaults to 5 minutes.</summary>
	public TimeSpan TokenRefreshMargin { get; set; } = TimeSpan.FromMinutes(5);

	/// <summary>
	///     If <c>true</c> (the default), the access token is sent on endpoints where OAuth is optional, so responses
	///     include the signed-in user's data. Endpoints that require OAuth always send it.
	/// </summary>
	public bool SendTokenWhenOptional { get; set; } = true;

	/// <summary>
	///     How many times a request is retried after a <c>429 Too Many Requests</c> response, or after a
	///     <c>5xx</c> response to a <c>GET</c>. Defaults to 3. Set to 0 to disable retries.
	/// </summary>
	public int MaxRetries { get; set; } = 3;

	/// <summary>The longest a single retry will wait, even if <c>Retry-After</c> asks for longer. Defaults to 60 seconds.</summary>
	public TimeSpan MaxRetryDelay { get; set; } = TimeSpan.FromSeconds(60);

	/// <summary>The base delay for exponential backoff when the API does not send <c>Retry-After</c>. Defaults to 1 second.</summary>
	public TimeSpan RetryBaseDelay { get; set; } = TimeSpan.FromSeconds(1);

	/// <summary>The timeout for each HTTP request when TraktSharp creates its own <c>HttpClient</c>. Defaults to 100 seconds.</summary>
	public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(100);

}
