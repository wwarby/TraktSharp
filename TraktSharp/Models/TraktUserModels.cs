using System;
using System.Collections.Generic;

namespace TraktSharp.Models;

/// <summary>A relationship with another user: a follower, followed user, friend or blocked user.</summary>
public sealed class TraktUserRelation : TraktObject {

	/// <summary>When the follow started.</summary>
	public DateTimeOffset? FollowedAt { get; set; }

	/// <summary>When the users became friends.</summary>
	public DateTimeOffset? FriendsAt { get; set; }

	/// <summary>When the user was blocked.</summary>
	public DateTimeOffset? BlockedAt { get; set; }

	/// <summary>When a follow request was approved. Null while it is pending.</summary>
	public DateTimeOffset? ApprovedAt { get; set; }

	/// <summary>The other user.</summary>
	public TraktUser? User { get; set; }

}

/// <summary>A pending follow request.</summary>
public sealed class TraktFollowRequest : TraktObject {

	/// <summary>The request ID.</summary>
	public long Id { get; set; }

	/// <summary>When it was requested.</summary>
	public DateTimeOffset? RequestedAt { get; set; }

	/// <summary>The other user.</summary>
	public TraktUser? User { get; set; }

}

/// <summary>A comment or list the user liked or reacted to.</summary>
public sealed class TraktLikedItem : TraktObject {

	/// <summary>When it was liked.</summary>
	public DateTimeOffset? LikedAt { get; set; }

	/// <summary>When the user reacted.</summary>
	public DateTimeOffset? ReactedAt { get; set; }

	/// <summary>The reaction.</summary>
	public TraktReactionInfo? Reaction { get; set; }

	/// <summary><c>comment</c> or <c>list</c>.</summary>
	public string? Type { get; set; }

	/// <summary>The comment.</summary>
	public TraktComment? Comment { get; set; }

	/// <summary>The list.</summary>
	public TraktList? List { get; set; }

	/// <summary>The movie the comment is about.</summary>
	public TraktMovie? Movie { get; set; }

	/// <summary>The show the comment is about.</summary>
	public TraktShow? Show { get; set; }

	/// <summary>The season the comment is about.</summary>
	public TraktSeason? Season { get; set; }

	/// <summary>The episode the comment is about.</summary>
	public TraktEpisode? Episode { get; set; }

}

/// <summary>An item hidden from a section.</summary>
public sealed class TraktHiddenItem : TraktObject {

	/// <summary>When it was hidden.</summary>
	public DateTimeOffset? HiddenAt { get; set; }

	/// <summary><c>movie</c>, <c>show</c>, <c>season</c> or <c>user</c>.</summary>
	public string? Type { get; set; }

	/// <summary>The movie.</summary>
	public TraktMovie? Movie { get; set; }

	/// <summary>The show.</summary>
	public TraktShow? Show { get; set; }

	/// <summary>The season.</summary>
	public TraktSeason? Season { get; set; }

	/// <summary>The user.</summary>
	public TraktUser? User { get; set; }

}

/// <summary>A saved filter.</summary>
public sealed class TraktSavedFilter : TraktObject {

	/// <summary>Position.</summary>
	public int? Rank { get; set; }

	/// <summary>The filter ID.</summary>
	public long? Id { get; set; }

	/// <summary><c>movies</c>, <c>shows</c>, <c>calendars</c> or <c>search</c>.</summary>
	public string? Section { get; set; }

	/// <summary>The name.</summary>
	public string? Name { get; set; }

	/// <summary>The API path it applies to.</summary>
	public string? Path { get; set; }

	/// <summary>The query string to append.</summary>
	public string? Query { get; set; }

	/// <summary>When it was last changed.</summary>
	public DateTimeOffset? UpdatedAt { get; set; }

}

/// <summary>A play by someone in the user's network.</summary>
public sealed class TraktSocialActivity : TraktObject {

	/// <summary>The activity ID.</summary>
	public long Id { get; set; }

	/// <summary>When it happened.</summary>
	public DateTimeOffset? ActivityAt { get; set; }

	/// <summary><c>scrobble</c>, <c>watch</c> or <c>checkin</c>.</summary>
	public string? Action { get; set; }

	/// <summary>Who watched.</summary>
	public TraktUser? User { get; set; }

	/// <summary>Their rating.</summary>
	public int? UserRating { get; set; }

	/// <summary><c>movie</c> or <c>episode</c>.</summary>
	public string? Type { get; set; }

	/// <summary>The movie.</summary>
	public TraktMovie? Movie { get; set; }

	/// <summary>The episode.</summary>
	public TraktEpisode? Episode { get; set; }

	/// <summary>The show.</summary>
	public TraktShow? Show { get; set; }

}

/// <summary>What a user is watching right now.</summary>
public sealed class TraktWatching : TraktObject {

	/// <summary>When it started.</summary>
	public DateTimeOffset? StartedAt { get; set; }

	/// <summary>When it ends.</summary>
	public DateTimeOffset? ExpiresAt { get; set; }

	/// <summary><c>scrobble</c> or <c>checkin</c>.</summary>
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

/// <summary>A note on a user's profile, with what it is about.</summary>
public sealed class TraktUserNote : TraktObject {

	/// <summary>What the note is attached to.</summary>
	public TraktNoteAttachment? AttachedTo { get; set; }

	/// <summary><c>movie</c>, <c>show</c>, <c>season</c>, <c>episode</c> or <c>person</c>.</summary>
	public string? Type { get; set; }

	/// <summary>The movie.</summary>
	public TraktMovie? Movie { get; set; }

	/// <summary>The show.</summary>
	public TraktShow? Show { get; set; }

	/// <summary>The season.</summary>
	public TraktSeason? Season { get; set; }

	/// <summary>The episode.</summary>
	public TraktEpisode? Episode { get; set; }

	/// <summary>The person.</summary>
	public TraktPerson? Person { get; set; }

	/// <summary>The note.</summary>
	public TraktNote? Note { get; set; }

}

/// <summary>A user's statistics.</summary>
public sealed class TraktUserStats : TraktObject {

#pragma warning disable CS1591
	public TraktUserStatsGroup? Movies { get; set; }
	public TraktUserStatsGroup? Shows { get; set; }
	public TraktUserStatsGroup? Seasons { get; set; }
	public TraktUserStatsGroup? Episodes { get; set; }
	public TraktUserNetworkStats? Network { get; set; }
	public TraktUserRatingStats? Ratings { get; set; }
	public TraktUserProgressStats? Progress { get; set; }
	public int? Lists { get; set; }
	public int? ListComments { get; set; }
	public long? TotalMinutes { get; set; }
	public int? TotalPlays { get; set; }
#pragma warning restore CS1591

}

/// <summary>Counts for one kind of item.</summary>
public sealed class TraktUserStatsGroup : TraktObject {

#pragma warning disable CS1591
	public int? Plays { get; set; }
	public int? Watched { get; set; }
	public long? Minutes { get; set; }
	public int? Collected { get; set; }
	public int? Ratings { get; set; }
	public int? Comments { get; set; }
#pragma warning restore CS1591

}

/// <summary>Social counts.</summary>
public sealed class TraktUserNetworkStats : TraktObject {

#pragma warning disable CS1591
	public int? Friends { get; set; }
	public int? Followers { get; set; }
	public int? Following { get; set; }
#pragma warning restore CS1591

}

/// <summary>Rating counts.</summary>
public sealed class TraktUserRatingStats : TraktObject {

	/// <summary>Total ratings.</summary>
	public int? Total { get; set; }

	/// <summary>Count by rating value, keyed <c>1</c> to <c>10</c>.</summary>
	public IReadOnlyDictionary<string, int>? Distribution { get; set; }

}

/// <summary>Show progress counts.</summary>
public sealed class TraktUserProgressStats : TraktObject {

#pragma warning disable CS1591
	public int? Started { get; set; }
	public int? Finished { get; set; }
	public int? Dropped { get; set; }
#pragma warning restore CS1591

}

/// <summary>
///     The signed-in user's settings. Common values are typed; the full browsing preferences are in
///     <see cref="TraktObject.AdditionalData" /> of <see cref="Browsing" />.
/// </summary>
public sealed class TraktUserSettings : TraktObject {

	/// <summary>The user's profile, including private fields such as email.</summary>
	public TraktSettingsUser? User { get; set; }

	/// <summary>Account settings.</summary>
	public TraktAccountSettings? Account { get; set; }

	/// <summary>Browsing preferences (requested with <c>extended=browsing</c>).</summary>
	public TraktBrowsingSettings? Browsing { get; set; }

	/// <summary>What the user may do.</summary>
	public IReadOnlyDictionary<string, bool>? Permissions { get; set; }

	/// <summary>Connected services.</summary>
	public IReadOnlyDictionary<string, bool?>? Connections { get; set; }

	/// <summary>Sharing message templates.</summary>
	public IReadOnlyDictionary<string, string?>? SharingText { get; set; }

	/// <summary>Account limits for lists, watchlist and favorites.</summary>
	public TraktUserLimits? Limits { get; set; }

}

/// <summary>The signed-in user's own profile.</summary>
public sealed class TraktSettingsUser : TraktUser {

	/// <summary>Email address.</summary>
	public string? Email { get; set; }

	/// <summary>Date of birth.</summary>
	public string? Dob { get; set; }

}

/// <summary>Account settings.</summary>
public sealed class TraktAccountSettings : TraktObject {

#pragma warning disable CS1591
	public string? Timezone { get; set; }
	public string? DateFormat { get; set; }
	[System.Text.Json.Serialization.JsonPropertyName("time_24hr")]
	public bool? Time24hr { get; set; }
	public string? CoverImage { get; set; }
	public string? Token { get; set; }
	public string? ShareCode { get; set; }
	public bool? DisplayAds { get; set; }
#pragma warning restore CS1591

}

/// <summary>Browsing preferences. Less common values are in <see cref="TraktObject.AdditionalData" />.</summary>
public sealed class TraktBrowsingSettings : TraktObject {

#pragma warning disable CS1591
	public string? Locale { get; set; }
	public string? WeekStartDay { get; set; }
	public bool? WatchOnlyOnce { get; set; }
	public bool? ShowRatingPrompt { get; set; }
	public bool? HideWatchingNow { get; set; }
	public string? DarkKnight { get; set; }
	public string? AppTheme { get; set; }
	public TraktWatchNowSettings? Watchnow { get; set; }
	public TraktGenreSettings? Genres { get; set; }
	public IReadOnlyDictionary<string, string?>? Spoilers { get; set; }
#pragma warning restore CS1591

}

/// <summary>Where-to-watch preferences.</summary>
public sealed class TraktWatchNowSettings : TraktObject {

#pragma warning disable CS1591
	public string? Country { get; set; }
	public IReadOnlyList<string>? Favorites { get; set; }
	public bool? OnlyFavorites { get; set; }
#pragma warning restore CS1591

}

/// <summary>Genre preferences.</summary>
public sealed class TraktGenreSettings : TraktObject {

#pragma warning disable CS1591
	public IReadOnlyList<string>? Favorites { get; set; }
	public IReadOnlyList<string>? Disliked { get; set; }
#pragma warning restore CS1591

}

/// <summary>Account limits.</summary>
public sealed class TraktUserLimits : TraktObject {

#pragma warning disable CS1591
	public TraktLimit? List { get; set; }
	public TraktLimit? Watchlist { get; set; }
	public TraktLimit? Favorites { get; set; }
	public TraktLimit? Search { get; set; }
	public TraktLimit? Collection { get; set; }
	public TraktLimit? Notes { get; set; }
	public TraktLimit? SavedFilters { get; set; }
	public TraktLimit? Streaming { get; set; }
	public TraktLimit? Recommendations { get; set; }
#pragma warning restore CS1591

}

/// <summary>A limit.</summary>
public sealed class TraktLimit : TraktObject {

	/// <summary>Maximum number of things (lists, saved filters and so on).</summary>
	public int? Count { get; set; }

	/// <summary>Maximum number of items (per list, or in the watchlist, collection and so on).</summary>
	public int? ItemCount { get; set; }

	/// <summary>Maximum number of recent searches kept (search limit).</summary>
	public int? RecentCount { get; set; }

	/// <summary>Maximum number of connected streaming services (streaming limit).</summary>
	public int? ConnectionCount { get; set; }

}

/// <summary>Settings to change. Leave a value null to keep it.</summary>
public sealed class TraktUserSettingsUpdate {

	/// <summary>Profile values.</summary>
	public TraktProfileUpdate? User { get; set; }

	/// <summary>Browsing values.</summary>
	public TraktBrowsingUpdate? Browsing { get; set; }

}

/// <summary>Profile values to change.</summary>
public sealed class TraktProfileUpdate {

#pragma warning disable CS1591
	public string? Name { get; set; }
	public string? About { get; set; }
	public string? Location { get; set; }
	public bool? Private { get; set; }
	public string? Dob { get; set; }
#pragma warning restore CS1591

}

/// <summary>Browsing values to change.</summary>
public sealed class TraktBrowsingUpdate {

#pragma warning disable CS1591
	public TraktGenreSettings? Genres { get; set; }

	/// <summary>Keys <c>episodes</c>, <c>shows</c> and <c>movies</c>; values <c>show</c> or <c>hide</c>.</summary>
	public Dictionary<string, string>? Spoilers { get; set; }

	public TraktWatchNowSettings? Watchnow { get; set; }

	/// <summary><c>true</c>, <c>false</c> or <c>auto</c>.</summary>
	public string? DarkKnight { get; set; }

	public bool? WatchOnlyOnce { get; set; }
	public bool? ShowRatingPrompt { get; set; }
	public string? Locale { get; set; }
#pragma warning restore CS1591

}

/// <summary>A new smart list, or changes to one.</summary>
public sealed class TraktSmartListDefinition {

	/// <summary>The name.</summary>
	public string? Name { get; set; }

	/// <summary>
	///     Where items come from: <c>trending</c>, <c>popular</c>, <c>anticipated</c>, <c>recommendations</c>,
	///     <c>discover</c>, <c>watchlist</c> or <c>library</c>.
	/// </summary>
	public string? Source { get; set; }

	/// <summary><c>movies</c>, <c>shows</c> or <c>media</c>.</summary>
	public string? MediaType { get; set; }

	/// <summary>The filters.</summary>
	public TraktSmartListFilters? Filters { get; set; }

	/// <summary>Who can see the list.</summary>
	public TraktPrivacy? Privacy { get; set; }

}

/// <summary>The IDs of a new smart list.</summary>
public sealed class TraktSmartListCreated : TraktObject {

	/// <summary>IDs.</summary>
	public TraktListIds? Ids { get; set; }

}

/// <summary>A user's year-in-review persona. The fields are in <see cref="TraktObject.AdditionalData" />.</summary>
public sealed class TraktYearInReviewPersona : TraktObject { }
