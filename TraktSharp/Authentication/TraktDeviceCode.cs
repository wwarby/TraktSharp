using System;
using System.Text.Json.Serialization;

namespace TraktSharp.Authentication;

/// <summary>The codes for the device sign-in flow, from <see cref="TraktAuthentication.GetDeviceCodeAsync" />.</summary>
public sealed class TraktDeviceCode {

	/// <summary>The code your app polls with. Keep it private.</summary>
	public string DeviceCode { get; set; } = string.Empty;

	/// <summary>The code to show the user.</summary>
	public string UserCode { get; set; } = string.Empty;

	/// <summary>The page where the user enters <see cref="UserCode" />. Show this value rather than hardcoding it.</summary>
	public string VerificationUrl { get; set; } = string.Empty;

	/// <summary>How long the codes are valid, in seconds.</summary>
	public int ExpiresIn { get; set; }

	/// <summary>How often to poll, in seconds.</summary>
	public int Interval { get; set; }

	/// <summary>When the codes were issued (set by TraktSharp).</summary>
	[JsonIgnore]
	public DateTimeOffset IssuedAt { get; internal set; } = DateTimeOffset.UtcNow;

	/// <summary>When the codes expire.</summary>
	[JsonIgnore]
	public DateTimeOffset ExpiresAt => IssuedAt.AddSeconds(ExpiresIn);

}
