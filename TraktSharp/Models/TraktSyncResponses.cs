using System;
using System.Collections.Generic;

namespace TraktSharp.Models;

/// <summary>The outcome of adding or removing sync items.</summary>
public sealed class TraktSyncResult : TraktObject {

	/// <summary>What was added.</summary>
	public TraktSyncCounts? Added { get; set; }

	/// <summary>What was updated.</summary>
	public TraktSyncCounts? Updated { get; set; }

	/// <summary>What was already there.</summary>
	public TraktSyncCounts? Existing { get; set; }

	/// <summary>What was removed.</summary>
	public TraktSyncCounts? Deleted { get; set; }

	/// <summary>Items that could not be matched.</summary>
	public TraktSyncItems? NotFound { get; set; }

	/// <summary>The list after the change, for watchlist, favorites and list requests.</summary>
	public TraktListUpdate? List { get; set; }

}

/// <summary>Counts of changed items by kind.</summary>
public sealed class TraktSyncCounts : TraktObject {

	/// <summary>Movies.</summary>
	public int? Movies { get; set; }

	/// <summary>Shows.</summary>
	public int? Shows { get; set; }

	/// <summary>Seasons.</summary>
	public int? Seasons { get; set; }

	/// <summary>Episodes.</summary>
	public int? Episodes { get; set; }

	/// <summary>People.</summary>
	public int? People { get; set; }

	/// <summary>Users (hidden items).</summary>
	public int? Users { get; set; }

}

/// <summary>A list's state after a change.</summary>
public sealed class TraktListUpdate : TraktObject {

	/// <summary>When the list was last changed.</summary>
	public DateTimeOffset? UpdatedAt { get; set; }

	/// <summary>Items on the list.</summary>
	public int? ItemCount { get; set; }

}

/// <summary>The outcome of reordering lists or list items.</summary>
public sealed class TraktReorderResult : TraktObject {

	/// <summary>How many were moved.</summary>
	public int? Updated { get; set; }

	/// <summary>IDs that were not found.</summary>
	public IReadOnlyList<long>? SkippedIds { get; set; }

	/// <summary>The list after the change, when items were reordered.</summary>
	public TraktListUpdate? List { get; set; }

}

/// <summary>A play in a user's watch history.</summary>
public sealed class TraktHistoryItem : TraktObject {

	/// <summary>The history entry ID, for removing this play.</summary>
	public long Id { get; set; }

	/// <summary>When it was watched.</summary>
	public DateTimeOffset? WatchedAt { get; set; }

	/// <summary><c>scrobble</c>, <c>checkin</c> or <c>watch</c>.</summary>
	public string? Action { get; set; }

	/// <summary><c>movie</c> or <c>episode</c>.</summary>
	public string? Type { get; set; }

	/// <summary>The movie.</summary>
	public TraktMovie? Movie { get; set; }

	/// <summary>The episode.</summary>
	public TraktEpisode? Episode { get; set; }

	/// <summary>The show.</summary>
	public TraktShow? Show { get; set; }

}

/// <summary>A movie or show a user has watched, with play counts.</summary>
public sealed class TraktWatchedItem : TraktObject {

	/// <summary>Total plays.</summary>
	public int? Plays { get; set; }

	/// <summary>When it was last watched.</summary>
	public DateTimeOffset? LastWatchedAt { get; set; }

	/// <summary>When the entry last changed.</summary>
	public DateTimeOffset? LastUpdatedAt { get; set; }

	/// <summary>When the user last reset their progress, for shows.</summary>
	public DateTimeOffset? ResetAt { get; set; }

	/// <summary><c>movie</c> or <c>show</c>, when present.</summary>
	public string? Type { get; set; }

	/// <summary>The movie.</summary>
	public TraktMovie? Movie { get; set; }

	/// <summary>The show.</summary>
	public TraktShow? Show { get; set; }

	/// <summary>Watched seasons and episodes, for shows (unless <c>noseasons</c> was requested).</summary>
	public IReadOnlyList<TraktWatchedSeason>? Seasons { get; set; }

}

/// <summary>A watched season.</summary>
public sealed class TraktWatchedSeason : TraktObject {

	/// <summary>The season number.</summary>
	public int? Number { get; set; }

	/// <summary>Watched episodes.</summary>
	public IReadOnlyList<TraktWatchedEpisode>? Episodes { get; set; }

}

/// <summary>A watched episode.</summary>
public sealed class TraktWatchedEpisode : TraktObject {

	/// <summary>The episode number.</summary>
	public int? Number { get; set; }

	/// <summary>Plays.</summary>
	public int? Plays { get; set; }

	/// <summary>When it was last watched.</summary>
	public DateTimeOffset? LastWatchedAt { get; set; }

}

/// <summary>A user's rating of an item.</summary>
public sealed class TraktRatingItem : TraktObject {

	/// <summary>When it was rated.</summary>
	public DateTimeOffset? RatedAt { get; set; }

	/// <summary>The rating, from 1 to 10.</summary>
	public int? Rating { get; set; }

	/// <summary><c>movie</c>, <c>show</c>, <c>season</c> or <c>episode</c>.</summary>
	public string? Type { get; set; }

	/// <summary>The movie.</summary>
	public TraktMovie? Movie { get; set; }

	/// <summary>The show.</summary>
	public TraktShow? Show { get; set; }

	/// <summary>The season.</summary>
	public TraktSeason? Season { get; set; }

	/// <summary>The episode.</summary>
	public TraktEpisode? Episode { get; set; }

}

/// <summary>A collected movie, show or episode.</summary>
public sealed class TraktCollectionItem : TraktObject {

	/// <summary><c>movie</c>, <c>show</c> or <c>episode</c>.</summary>
	public string? Type { get; set; }

	/// <summary>When it was collected.</summary>
	public DateTimeOffset? CollectedAt { get; set; }

	/// <summary>When the entry last changed.</summary>
	public DateTimeOffset? UpdatedAt { get; set; }

	/// <summary>When an episode of the show was last collected.</summary>
	public DateTimeOffset? LastCollectedAt { get; set; }

	/// <summary>When the show's entry last changed.</summary>
	public DateTimeOffset? LastUpdatedAt { get; set; }

	/// <summary>Where the item is available, such as <c>digital</c>, <c>plex</c> or <c>jellyfin</c>.</summary>
	public IReadOnlyList<TraktNamedValue>? AvailableOn { get; set; }

	/// <summary>Media details, when requested with <c>extended=metadata</c>.</summary>
	public TraktCollectionMetadata? Metadata { get; set; }

	/// <summary>The movie.</summary>
	public TraktMovie? Movie { get; set; }

	/// <summary>The show.</summary>
	public TraktShow? Show { get; set; }

	/// <summary>The episode.</summary>
	public TraktEpisode? Episode { get; set; }

	/// <summary>Collected seasons and episodes, for shows.</summary>
	public IReadOnlyList<TraktCollectedSeason>? Seasons { get; set; }

}

/// <summary>A collected season.</summary>
public sealed class TraktCollectedSeason : TraktObject {

	/// <summary>The season number.</summary>
	public int? Number { get; set; }

	/// <summary>Collected episodes.</summary>
	public IReadOnlyList<TraktCollectedEpisode>? Episodes { get; set; }

}

/// <summary>A collected episode.</summary>
public sealed class TraktCollectedEpisode : TraktObject {

	/// <summary>The episode number.</summary>
	public int? Number { get; set; }

	/// <summary>When it was collected.</summary>
	public DateTimeOffset? CollectedAt { get; set; }

	/// <summary>Where it is available.</summary>
	public IReadOnlyList<TraktNamedValue>? AvailableOn { get; set; }

	/// <summary>Media details.</summary>
	public TraktCollectionMetadata? Metadata { get; set; }

}

/// <summary>Details of a collected copy.</summary>
public sealed class TraktCollectionMetadata : TraktObject {

#pragma warning disable CS1591
	public string? MediaType { get; set; }
	public string? Resolution { get; set; }
	public string? Hdr { get; set; }
	public string? Audio { get; set; }
	public string? AudioChannels { get; set; }

	[System.Text.Json.Serialization.JsonPropertyName("3d")]
	public bool? Is3D { get; set; }
#pragma warning restore CS1591

}

/// <summary>A value with a name.</summary>
public sealed class TraktNamedValue : TraktObject {

	/// <summary>The name.</summary>
	public string? Name { get; set; }

}

/// <summary>Paused playback progress for a movie or episode.</summary>
public sealed class TraktPlaybackItem : TraktObject {

	/// <summary>The playback ID, for removing it.</summary>
	public long Id { get; set; }

	/// <summary>Progress, from 0 to 100.</summary>
	public double? Progress { get; set; }

	/// <summary>When it was paused.</summary>
	public DateTimeOffset? PausedAt { get; set; }

	/// <summary><c>movie</c> or <c>episode</c>.</summary>
	public string? Type { get; set; }

	/// <summary>The movie.</summary>
	public TraktMovie? Movie { get; set; }

	/// <summary>The episode.</summary>
	public TraktEpisode? Episode { get; set; }

	/// <summary>The show.</summary>
	public TraktShow? Show { get; set; }

}

/// <summary>A show with the user's progress, for up next and watched progress.</summary>
public sealed class TraktShowWithProgress : TraktObject {

	/// <summary>The show.</summary>
	public TraktShow? Show { get; set; }

	/// <summary>The user's progress.</summary>
	public TraktShowProgress? Progress { get; set; }

}

/// <summary>When each kind of user data last changed. Compare with stored values to sync only what changed.</summary>
public sealed class TraktLastActivities : TraktObject {

#pragma warning disable CS1591
	public DateTimeOffset? All { get; set; }
	public TraktActivityTimes? Movies { get; set; }
	public TraktActivityTimes? Episodes { get; set; }
	public TraktActivityTimes? Shows { get; set; }
	public TraktActivityTimes? Seasons { get; set; }
	public TraktActivityTimes? Comments { get; set; }
	public TraktActivityTimes? Lists { get; set; }
	public TraktActivityTimes? Watchlist { get; set; }
	public TraktActivityTimes? Favorites { get; set; }
	public TraktActivityTimes? Collaborations { get; set; }
	public TraktActivityTimes? Account { get; set; }
	public TraktActivityTimes? SavedFilters { get; set; }
	public TraktActivityTimes? Notes { get; set; }
	public TraktActivityTimes? Recommendations { get; set; }
#pragma warning restore CS1591

}

/// <summary>Last-change times for one kind of user data. Only the times that apply are set.</summary>
public sealed class TraktActivityTimes : TraktObject {

#pragma warning disable CS1591
	public DateTimeOffset? WatchedAt { get; set; }
	public DateTimeOffset? CollectedAt { get; set; }
	public DateTimeOffset? RatedAt { get; set; }
	public DateTimeOffset? WatchlistedAt { get; set; }
	public DateTimeOffset? FavoritedAt { get; set; }
	public DateTimeOffset? CommentedAt { get; set; }
	public DateTimeOffset? PausedAt { get; set; }
	public DateTimeOffset? HiddenAt { get; set; }
	public DateTimeOffset? DroppedAt { get; set; }
	public DateTimeOffset? LikedAt { get; set; }
	public DateTimeOffset? ReactedAt { get; set; }
	public DateTimeOffset? BlockedAt { get; set; }
	public DateTimeOffset? UpdatedAt { get; set; }
	public DateTimeOffset? SettingsAt { get; set; }
	public DateTimeOffset? FollowedAt { get; set; }
	public DateTimeOffset? FollowingAt { get; set; }
	public DateTimeOffset? PendingAt { get; set; }
	public DateTimeOffset? RequestedAt { get; set; }
	public DateTimeOffset? RecommendationsAt { get; set; }
#pragma warning restore CS1591

}
