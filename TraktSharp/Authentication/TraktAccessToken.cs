using System;
using System.Text.Json.Serialization;

namespace TraktSharp.Authentication;

/// <summary>
///     An OAuth access token. Serialize it with <see cref="Serialization.TraktJson.Options" /> to store it, and pass it
///     back in <see cref="TraktClientOptions.AccessToken" /> or <see cref="TraktAuthentication.AccessToken" />.
/// </summary>
public sealed class TraktAccessToken {

	/// <summary>The access token sent as <c>Authorization: Bearer ...</c>.</summary>
	public string AccessToken { get; set; } = string.Empty;

	/// <summary>The token type, normally <c>bearer</c>.</summary>
	public string? TokenType { get; set; }

	/// <summary>How long the token was valid for when it was issued, in seconds.</summary>
	public long ExpiresIn { get; set; }

	/// <summary>The single-use refresh token. Every refresh returns a new one.</summary>
	public string? RefreshToken { get; set; }

	/// <summary>The granted scope, normally <c>public</c>.</summary>
	public string? Scope { get; set; }

	/// <summary>When the token was issued, as Unix time in seconds.</summary>
	public long CreatedAt { get; set; }

	/// <summary>When the token was issued.</summary>
	[JsonIgnore]
	public DateTimeOffset CreatedAtUtc => DateTimeOffset.FromUnixTimeSeconds(CreatedAt);

	/// <summary>When the token expires. <c>null</c> if the API did not say.</summary>
	[JsonIgnore]
	public DateTimeOffset? ExpiresAtUtc => ExpiresIn > 0 ? CreatedAtUtc.AddSeconds(ExpiresIn) : null;

	/// <summary>Whether the token can be refreshed.</summary>
	[JsonIgnore]
	public bool CanRefresh => !string.IsNullOrEmpty(RefreshToken);

	/// <summary>Whether the token has expired, or will within <paramref name="margin" />.</summary>
	public bool IsExpired(TimeSpan margin = default) => ExpiresAtUtc is { } expires && DateTimeOffset.UtcNow + margin >= expires;

}
