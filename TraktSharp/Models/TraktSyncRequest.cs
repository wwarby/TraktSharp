using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TraktSharp.Models;

/// <summary>
///     Items to add to or remove from history, collection, ratings, watchlist, favorites or a list. Identify each item by
///     its IDs; shows can also list seasons and episodes by number.
/// </summary>
public sealed class TraktSyncItems {

	/// <summary>Movies.</summary>
	public List<TraktSyncMovie>? Movies { get; set; }

	/// <summary>Shows, optionally narrowed to seasons and episodes.</summary>
	public List<TraktSyncShow>? Shows { get; set; }

	/// <summary>Seasons, by their own IDs.</summary>
	public List<TraktSyncSeason>? Seasons { get; set; }

	/// <summary>Episodes, by their own IDs.</summary>
	public List<TraktSyncEpisode>? Episodes { get; set; }

	/// <summary>People (lists only).</summary>
	public List<TraktSyncPerson>? People { get; set; }

	/// <summary>Users (hidden comments only).</summary>
	public List<TraktSyncUser>? Users { get; set; }

	/// <summary>History entry IDs (removing history only).</summary>
	public List<long>? Ids { get; set; }

	/// <summary>Creates a request for some movies.</summary>
	public static TraktSyncItems ForMovies(params TraktSyncMovie[] movies) => new() { Movies = [.. movies] };

	/// <summary>Creates a request for some shows.</summary>
	public static TraktSyncItems ForShows(params TraktSyncShow[] shows) => new() { Shows = [.. shows] };

	/// <summary>Creates a request for some episodes.</summary>
	public static TraktSyncItems ForEpisodes(params TraktSyncEpisode[] episodes) => new() { Episodes = [.. episodes] };

	/// <summary>Creates a request to remove history entries by their IDs.</summary>
	public static TraktSyncItems ForHistoryIds(params long[] ids) => new() { Ids = [.. ids] };

}

/// <summary>Per-item values used by some sync requests. Set only what the request needs.</summary>
public abstract class TraktSyncItem {

	/// <summary>When it was watched (history).</summary>
	public TraktActionDate? WatchedAt { get; set; }

	/// <summary>When it was collected (collection).</summary>
	public TraktActionDate? CollectedAt { get; set; }

	/// <summary>The rating, from 1 to 10 (ratings).</summary>
	public int? Rating { get; set; }

	/// <summary>When it was rated (ratings).</summary>
	public DateTimeOffset? RatedAt { get; set; }

	/// <summary>When it was hidden (hidden items).</summary>
	public DateTimeOffset? HiddenAt { get; set; }

	/// <summary>A note (watchlist, favorites and lists).</summary>
	public string? Notes { get; set; }

	/// <summary>
	///     Collection: <c>digital</c>, <c>bluray</c>, <c>hddvd</c>, <c>dvd</c>, <c>vcd</c>, <c>vhs</c>, <c>betamax</c> or
	///     <c>laserdisc</c>.
	/// </summary>
	public string? MediaType { get; set; }

	/// <summary>Collection: for example <c>uhd_4k</c>, <c>hd_1080p</c>, <c>hd_720p</c> or <c>sd_480p</c>.</summary>
	public string? Resolution { get; set; }

	/// <summary>Collection: <c>dolby_vision</c>, <c>hdr10</c>, <c>hdr10_plus</c> or <c>hlg</c>.</summary>
	public string? Hdr { get; set; }

	/// <summary>Collection: for example <c>dolby_atmos</c>, <c>dts_x</c>, <c>aac</c> or <c>flac</c>.</summary>
	public string? Audio { get; set; }

	/// <summary>Collection: for example <c>2.0</c>, <c>5.1</c> or <c>7.1.4</c>.</summary>
	public string? AudioChannels { get; set; }

	/// <summary>Collection: whether it is 3D.</summary>
	[JsonPropertyName("3d")]
	public bool? Is3D { get; set; }

}

/// <summary>A movie in a sync request.</summary>
public sealed class TraktSyncMovie : TraktSyncItem {

	/// <summary>IDs. At least one is required.</summary>
	public TraktMovieIds? Ids { get; set; }

	/// <summary>Title, used only when no IDs match.</summary>
	public string? Title { get; set; }

	/// <summary>Year, used only when no IDs match.</summary>
	public int? Year { get; set; }

	/// <summary>A movie by Trakt ID.</summary>
	public static TraktSyncMovie FromTraktId(long traktId) => new() { Ids = new TraktMovieIds { Trakt = traktId } };

	/// <summary>A movie by IMDb ID.</summary>
	public static TraktSyncMovie FromImdbId(string imdbId) => new() { Ids = new TraktMovieIds { Imdb = imdbId } };

	/// <summary>A movie by TMDB ID.</summary>
	public static TraktSyncMovie FromTmdbId(long tmdbId) => new() { Ids = new TraktMovieIds { Tmdb = tmdbId } };

	/// <summary>A movie by Trakt slug.</summary>
	public static TraktSyncMovie FromSlug(string slug) => new() { Ids = new TraktMovieIds { Slug = slug } };

}

/// <summary>A show in a sync request. With no seasons, the request applies to the whole show.</summary>
public sealed class TraktSyncShow : TraktSyncItem {

	/// <summary>IDs. At least one is required.</summary>
	public TraktShowIds? Ids { get; set; }

	/// <summary>Title, used only when no IDs match.</summary>
	public string? Title { get; set; }

	/// <summary>Year, used only when no IDs match.</summary>
	public int? Year { get; set; }

	/// <summary>Only these seasons.</summary>
	public List<TraktSyncSeason>? Seasons { get; set; }

	/// <summary>A show by Trakt ID.</summary>
	public static TraktSyncShow FromTraktId(long traktId) => new() { Ids = new TraktShowIds { Trakt = traktId } };

	/// <summary>A show by IMDb ID.</summary>
	public static TraktSyncShow FromImdbId(string imdbId) => new() { Ids = new TraktShowIds { Imdb = imdbId } };

	/// <summary>A show by TMDB ID.</summary>
	public static TraktSyncShow FromTmdbId(long tmdbId) => new() { Ids = new TraktShowIds { Tmdb = tmdbId } };

	/// <summary>A show by TVDB ID.</summary>
	public static TraktSyncShow FromTvdbId(long tvdbId) => new() { Ids = new TraktShowIds { Tvdb = tvdbId } };

	/// <summary>A show by Trakt slug.</summary>
	public static TraktSyncShow FromSlug(string slug) => new() { Ids = new TraktShowIds { Slug = slug } };

}

/// <summary>A season in a sync request: by number inside a show, or by its own IDs.</summary>
public sealed class TraktSyncSeason : TraktSyncItem {

	/// <summary>The season number, inside a show.</summary>
	public int? Number { get; set; }

	/// <summary>The season's own IDs, at the top level.</summary>
	public TraktSeasonIds? Ids { get; set; }

	/// <summary>Only these episodes.</summary>
	public List<TraktSyncEpisode>? Episodes { get; set; }

	/// <summary>A season by number, for use inside a show.</summary>
	public static TraktSyncSeason FromNumber(int number, params int[] episodes) => new() {
		Number = number,
		Episodes = episodes.Length == 0 ? null : [.. Array.ConvertAll(episodes, TraktSyncEpisode.FromNumber)]
	};

	/// <summary>A season by Trakt ID.</summary>
	public static TraktSyncSeason FromTraktId(long traktId) => new() { Ids = new TraktSeasonIds { Trakt = traktId } };

}

/// <summary>An episode in a sync request: by number inside a season, or by its own IDs.</summary>
public sealed class TraktSyncEpisode : TraktSyncItem {

	/// <summary>The episode number, inside a season.</summary>
	public int? Number { get; set; }

	/// <summary>The episode's own IDs, at the top level.</summary>
	public TraktEpisodeIds? Ids { get; set; }

	/// <summary>An episode by number, for use inside a season.</summary>
	public static TraktSyncEpisode FromNumber(int number) => new() { Number = number };

	/// <summary>An episode by Trakt ID.</summary>
	public static TraktSyncEpisode FromTraktId(long traktId) => new() { Ids = new TraktEpisodeIds { Trakt = traktId } };

	/// <summary>An episode by TVDB ID.</summary>
	public static TraktSyncEpisode FromTvdbId(long tvdbId) => new() { Ids = new TraktEpisodeIds { Tvdb = tvdbId } };

	/// <summary>An episode by IMDb ID.</summary>
	public static TraktSyncEpisode FromImdbId(string imdbId) => new() { Ids = new TraktEpisodeIds { Imdb = imdbId } };

	/// <summary>An episode by TMDB ID.</summary>
	public static TraktSyncEpisode FromTmdbId(long tmdbId) => new() { Ids = new TraktEpisodeIds { Tmdb = tmdbId } };

}

/// <summary>A person in a list request.</summary>
public sealed class TraktSyncPerson {

	/// <summary>IDs.</summary>
	public TraktPersonIds? Ids { get; set; }

	/// <summary>Name, used only when no IDs match.</summary>
	public string? Name { get; set; }

	/// <summary>A note.</summary>
	public string? Notes { get; set; }

	/// <summary>A person by Trakt ID.</summary>
	public static TraktSyncPerson FromTraktId(long traktId) => new() { Ids = new TraktPersonIds { Trakt = traktId } };

}

/// <summary>A user in a hidden-items request.</summary>
public sealed class TraktSyncUser {

	/// <summary>IDs.</summary>
	public TraktUserIds? Ids { get; set; }

	/// <summary>When the user was hidden.</summary>
	public DateTimeOffset? HiddenAt { get; set; }

	/// <summary>A user by slug.</summary>
	public static TraktSyncUser FromSlug(string slug) => new() { Ids = new TraktUserIds { Slug = slug } };

}
