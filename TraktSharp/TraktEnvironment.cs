using System;

namespace TraktSharp;

/// <summary>Well-known Trakt API hosts.</summary>
public static class TraktEnvironment {

	/// <summary>The production API host used by standard apps: <c>https://api.trakt.tv</c>.</summary>
	public static Uri Production { get; } = new("https://api.trakt.tv/");

	/// <summary>The production API host used by Premium apps: <c>https://apiz.trakt.tv</c>.</summary>
	public static Uri Premium { get; } = new("https://apiz.trakt.tv/");

	/// <summary>The staging API host: <c>https://api-staging.trakt.tv</c>.</summary>
	public static Uri Staging { get; } = new("https://api-staging.trakt.tv/");

	/// <summary>The host that serves every OAuth route: <c>https://auth.trakt.tv</c>.</summary>
	public static Uri Auth { get; } = new("https://auth.trakt.tv/");

}
