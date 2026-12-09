using System;
using System.Collections.Generic;

namespace TraktSharp.Models;

/// <summary>An item on a list, watchlist or favorites.</summary>
public sealed class TraktListItem : TraktObject {

	/// <summary>Position on the list.</summary>
	public int? Rank { get; set; }

	/// <summary>The list item ID.</summary>
	public long? Id { get; set; }

	/// <summary>When the item was added.</summary>
	public DateTimeOffset? ListedAt { get; set; }

	/// <summary>The list owner's note on the item.</summary>
	public string? Notes { get; set; }

	/// <summary>The signed-in user's rating of the item, from 1 to 10, when the request is signed in and they rated it.</summary>
	public int? MyRating { get; set; }

	/// <summary>Why Trakt suggests removing the item, for watchlists.</summary>
	public IReadOnlyList<TraktCleanupReason>? CleanupReasons { get; set; }

	/// <summary><c>movie</c>, <c>show</c>, <c>season</c>, <c>episode</c> or <c>person</c>.</summary>
	public string? Type { get; set; }

	/// <summary>The movie.</summary>
	public TraktMovie? Movie { get; set; }

	/// <summary>The show (also set for seasons and episodes).</summary>
	public TraktShow? Show { get; set; }

	/// <summary>The season.</summary>
	public TraktSeason? Season { get; set; }

	/// <summary>The episode.</summary>
	public TraktEpisode? Episode { get; set; }

	/// <summary>The person.</summary>
	public TraktPerson? Person { get; set; }

}

/// <summary>Why Trakt suggests removing an item from a watchlist.</summary>
public sealed class TraktCleanupReason : TraktObject {

	/// <summary><c>age</c>, <c>rating</c>, <c>ended</c>, <c>runtime</c> or <c>taste</c>.</summary>
	public string? Type { get; set; }

	/// <summary>Years on the watchlist, for <c>age</c>.</summary>
	public int? Years { get; set; }

	/// <summary>Rating source, for <c>rating</c>.</summary>
	public string? Source { get; set; }

	/// <summary>The rating, for <c>rating</c>.</summary>
	public double? Rating { get; set; }

	/// <summary><c>ended</c> or <c>canceled</c>, for <c>ended</c>.</summary>
	public string? Status { get; set; }

	/// <summary>Number of seasons, for <c>ended</c>.</summary>
	public int? Seasons { get; set; }

	/// <summary>Runtime in minutes, for <c>runtime</c>.</summary>
	public int? Minutes { get; set; }

}

/// <summary>A list in a trending or popular chart.</summary>
public sealed class TraktListChartItem : TraktObject {

	/// <summary>Likes.</summary>
	public int? LikeCount { get; set; }

	/// <summary>Comments.</summary>
	public int? CommentCount { get; set; }

	/// <summary>The list.</summary>
	public TraktList? List { get; set; }

}

/// <summary>
///     Common <c>sort_by</c> values for list items. Trakt may add more; any string the API accepts can be passed.
/// </summary>
public static class TraktListSortBy {

	/// <summary>The list's own order.</summary>
	public const string Rank = "rank";

	/// <summary>When the item was added.</summary>
	public const string Added = "added";

	/// <summary>Title.</summary>
	public const string Title = "title";

	/// <summary>Release date.</summary>
	public const string Released = "released";

	/// <summary>Runtime.</summary>
	public const string Runtime = "runtime";

	/// <summary>Popularity.</summary>
	public const string Popularity = "popularity";

	/// <summary>Random order.</summary>
	public const string Random = "random";

	/// <summary>Trakt rating.</summary>
	public const string Percentage = "percentage";

	/// <summary>IMDb rating.</summary>
	public const string ImdbRating = "imdb_rating";

	/// <summary>TMDB rating.</summary>
	public const string TmdbRating = "tmdb_rating";

	/// <summary>Rotten Tomatoes critics score.</summary>
	public const string RtTomatometer = "rt_tomatometer";

	/// <summary>Rotten Tomatoes audience score.</summary>
	public const string RtAudience = "rt_audience";

	/// <summary>Metascore.</summary>
	public const string Metascore = "metascore";

	/// <summary>Trakt votes.</summary>
	public const string Votes = "votes";

	/// <summary>IMDb votes.</summary>
	public const string ImdbVotes = "imdb_votes";

	/// <summary>TMDB votes.</summary>
	public const string TmdbVotes = "tmdb_votes";

	/// <summary>The signed-in user's rating.</summary>
	public const string MyRating = "my_rating";

	/// <summary>Whether the signed-in user has watched it.</summary>
	public const string Watched = "watched";

	/// <summary>Whether the signed-in user has collected it.</summary>
	public const string Collected = "collected";

}

/// <summary>A smart list: a saved set of filters whose items are worked out when requested.</summary>
public sealed class TraktSmartList : TraktObject {

	/// <summary>The name.</summary>
	public string? Name { get; set; }

	/// <summary>The description.</summary>
	public string? Description { get; set; }

	/// <summary>Who can see the list.</summary>
	public TraktPrivacy? Privacy { get; set; }

	/// <summary>When the list was created.</summary>
	public DateTimeOffset? CreatedAt { get; set; }

	/// <summary>When the list was last changed.</summary>
	public DateTimeOffset? UpdatedAt { get; set; }

	/// <summary>IDs.</summary>
	public TraktListIds? Ids { get; set; }

	/// <summary>Poster collage.</summary>
	public TraktImages? Images { get; set; }

	/// <summary>Where items come from, for example <c>trakt</c> or <c>watchlist</c>.</summary>
	public string? Source { get; set; }

	/// <summary><c>movies</c>, <c>shows</c> or <c>media</c>.</summary>
	public string? MediaType { get; set; }

	/// <summary>The saved filters.</summary>
	public TraktSmartListFilters? Filters { get; set; }

	/// <summary>The owner.</summary>
	public TraktUser? User { get; set; }

}

/// <summary>A ready-made smart list Trakt suggests.</summary>
public sealed class TraktSmartListTemplate : TraktObject {

	/// <summary>The template ID.</summary>
	public string? Id { get; set; }

	/// <summary>Where items come from.</summary>
	public string? Source { get; set; }

	/// <summary><c>movies</c>, <c>shows</c> or <c>media</c>.</summary>
	public string? MediaType { get; set; }

	/// <summary>The filters.</summary>
	public TraktSmartListFilters? Filters { get; set; }

	/// <summary>Whether the template uses the signed-in user's data.</summary>
	public bool? Personal { get; set; }

	/// <summary>Total matching items.</summary>
	public int? Total { get; set; }

	/// <summary>A preview of the items.</summary>
	public IReadOnlyList<TraktListItem>? Items { get; set; }

}

/// <summary>
///     Smart list filters. Ranges are <c>[min, max]</c> arrays where either end can be left out by passing one value.
///     List values accept a <c>-</c> prefix to exclude a value.
/// </summary>
public sealed class TraktSmartListFilters : TraktObject {

#pragma warning disable CS1591
	public IReadOnlyList<string>? Genres { get; set; }
	public string? GenresOperator { get; set; }
	public IReadOnlyList<string>? Subgenres { get; set; }
	public IReadOnlyList<string>? Certifications { get; set; }
	public IReadOnlyList<string>? Languages { get; set; }
	public IReadOnlyList<string>? Countries { get; set; }
	public IReadOnlyList<string>? Statuses { get; set; }
	public IReadOnlyList<string>? Networks { get; set; }
	public IReadOnlyList<string>? Keywords { get; set; }
	public string? KeywordsOperator { get; set; }
	public IReadOnlyList<string>? Studios { get; set; }
	public IReadOnlyList<string>? People { get; set; }
	public string? PeopleOperator { get; set; }
	public string? PeopleRole { get; set; }
	public IReadOnlyList<string>? Awards { get; set; }
	public IReadOnlyList<int>? AwardYears { get; set; }
	public bool? AwardWon { get; set; }
	public IReadOnlyList<string>? Watchnow { get; set; }
	public string? WatchnowCountry { get; set; }
	public IReadOnlyList<int>? Years { get; set; }
	public int? ReleasedWithinDays { get; set; }
	public IReadOnlyList<int>? Ratings { get; set; }
	public IReadOnlyList<int>? Runtimes { get; set; }
	public IReadOnlyList<double>? ImdbRatings { get; set; }
	public IReadOnlyList<double>? TmdbRatings { get; set; }
	public IReadOnlyList<int>? Metascores { get; set; }
	public IReadOnlyList<int>? Votes { get; set; }
	public IReadOnlyList<int>? ImdbVotes { get; set; }
	public IReadOnlyList<int>? RtMeters { get; set; }
	public IReadOnlyList<int>? RtUserMeters { get; set; }
	public IReadOnlyList<double>? LetterboxdRatings { get; set; }
	public IReadOnlyList<double>? MalRatings { get; set; }
	public IReadOnlyList<int>? ParentalNudity { get; set; }
	public IReadOnlyList<int>? ParentalViolence { get; set; }
	public IReadOnlyList<int>? ParentalProfanity { get; set; }
	public IReadOnlyList<int>? ParentalAlcohol { get; set; }
	public IReadOnlyList<int>? ParentalFrightening { get; set; }
	public bool? ParentalIncludeUnrated { get; set; }
	public bool? IgnoreWatched { get; set; }
	public bool? IgnoreWatchlisted { get; set; }
	public bool? IgnoreWatching { get; set; }
	public bool? IgnoreUnreleased { get; set; }
	public bool? IgnoreReleased { get; set; }
	public bool? IgnoreEnded { get; set; }
	public bool? IgnoreAiring { get; set; }
	public bool? IgnoreNoReleaseDate { get; set; }
#pragma warning restore CS1591

}
