using System;

namespace TraktSharp.Models;

/// <summary>Which social networks to share a check-in to. Omitted networks use the user's settings.</summary>
public sealed class TraktSharing : TraktObject {

	/// <summary>Share to X (Twitter).</summary>
	public bool? Twitter { get; set; }

	/// <summary>Share to Mastodon.</summary>
	public bool? Mastodon { get; set; }

	/// <summary>Share to Tumblr.</summary>
	public bool? Tumblr { get; set; }

}

/// <summary>The result of a check-in.</summary>
public sealed class TraktCheckinResult : TraktObject {

	/// <summary>The history ID of the check-in.</summary>
	public long Id { get; set; }

	/// <summary>When the item is marked as watched.</summary>
	public DateTimeOffset? WatchedAt { get; set; }

	/// <summary>Where the check-in was shared.</summary>
	public TraktSharing? Sharing { get; set; }

	/// <summary>The movie.</summary>
	public TraktMovie? Movie { get; set; }

	/// <summary>The episode.</summary>
	public TraktEpisode? Episode { get; set; }

	/// <summary>The show.</summary>
	public TraktShow? Show { get; set; }

}

/// <summary>The result of a scrobble.</summary>
public sealed class TraktScrobbleResult : TraktObject {

	/// <summary>The playback or history ID.</summary>
	public long Id { get; set; }

	/// <summary>Progress, from 0 to 100.</summary>
	public double? Progress { get; set; }

	/// <summary><c>start</c>, <c>pause</c> or <c>scrobble</c> (when stopped at 80% or more).</summary>
	public string? Action { get; set; }

	/// <summary>Where the scrobble was shared.</summary>
	public TraktSharing? Sharing { get; set; }

	/// <summary>The movie.</summary>
	public TraktMovie? Movie { get; set; }

	/// <summary>The episode.</summary>
	public TraktEpisode? Episode { get; set; }

	/// <summary>The show.</summary>
	public TraktShow? Show { get; set; }

}

/// <summary>A movie or episode on a calendar.</summary>
public sealed class TraktCalendarItem : TraktObject {

	/// <summary>When the episode airs (show calendars).</summary>
	public DateTimeOffset? FirstAired { get; set; }

	/// <summary>When the movie is released (movie calendars).</summary>
	public DateTimeOffset? Released { get; set; }

	/// <summary>The episode.</summary>
	public TraktEpisode? Episode { get; set; }

	/// <summary>The show.</summary>
	public TraktShow? Show { get; set; }

	/// <summary>The movie.</summary>
	public TraktMovie? Movie { get; set; }

}
