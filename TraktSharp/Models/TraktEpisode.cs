using System;
using System.Collections.Generic;

namespace TraktSharp.Models;

/// <summary>An episode of a show.</summary>
public class TraktEpisode : TraktObject {

	/// <summary>The season number.</summary>
	public int? Season { get; set; }

	/// <summary>The episode number within the season.</summary>
	public int? Number { get; set; }

	/// <summary>The title.</summary>
	public string? Title { get; set; }

	/// <summary>Identifiers.</summary>
	public TraktEpisodeIds? Ids { get; set; }

	/// <summary>When the episode first aired.</summary>
	public DateTimeOffset? FirstAired { get; set; }

	/// <summary>When the episode was released (for streaming releases).</summary>
	public DateTimeOffset? Released { get; set; }

	/// <summary>The date Trakt uses for the episode's release.</summary>
	public DateTimeOffset? EffectiveReleaseDate { get; set; }

	/// <summary>The absolute episode number (mostly for anime).</summary>
	public int? NumberAbs { get; set; }

	/// <summary>Trakt rating, from 0 to 10.</summary>
	public double? Rating { get; set; }

	/// <summary>Number of Trakt votes.</summary>
	public int? Votes { get; set; }

	/// <summary>Number of comments.</summary>
	public int? CommentCount { get; set; }

	/// <summary>When Trakt last updated the episode.</summary>
	public DateTimeOffset? UpdatedAt { get; set; }

	/// <summary>Language codes with translations available.</summary>
	public IReadOnlyList<string>? AvailableTranslations { get; set; }

	/// <summary>Running time in minutes.</summary>
	public int? Runtime { get; set; }

	/// <summary>A synopsis.</summary>
	public string? Overview { get; set; }

	/// <summary>
	///     <c>standard</c>, <c>series_premiere</c>, <c>season_premiere</c>, <c>mid_season_finale</c>,
	///     <c>mid_season_premiere</c>, <c>season_finale</c> or <c>series_finale</c>.
	/// </summary>
	public string? EpisodeType { get; set; }

	/// <summary>The title in the original language.</summary>
	public string? OriginalTitle { get; set; }

	/// <summary>Whether there is a scene after the credits.</summary>
	public bool? AfterCredits { get; set; }

	/// <summary>Whether there is a scene during the credits.</summary>
	public bool? DuringCredits { get; set; }

	/// <summary>Images (screenshots).</summary>
	public TraktImages? Images { get; set; }

	/// <summary>
	///     On calendar entries whose <see cref="EpisodeType" /> is <c>full_season</c> or <c>multiple_episodes</c>, the
	///     episodes released together.
	/// </summary>
	public IReadOnlyList<TraktEpisode>? Episodes { get; set; }

	/// <summary>Creates an episode reference from its Trakt ID, for use in request bodies.</summary>
	public static TraktEpisode FromTraktId(long traktId) => new() { Ids = new TraktEpisodeIds { Trakt = traktId } };

	/// <summary>Creates an episode reference from its TVDB ID, for use in request bodies.</summary>
	public static TraktEpisode FromTvdbId(long tvdbId) => new() { Ids = new TraktEpisodeIds { Tvdb = tvdbId } };

	/// <summary>Creates an episode reference from its IMDb ID, for use in request bodies.</summary>
	public static TraktEpisode FromImdbId(string imdbId) => new() { Ids = new TraktEpisodeIds { Imdb = imdbId } };

	/// <summary>Creates an episode reference from its TMDB ID, for use in request bodies.</summary>
	public static TraktEpisode FromTmdbId(long tmdbId) => new() { Ids = new TraktEpisodeIds { Tmdb = tmdbId } };

	/// <summary>Creates an episode reference from its season and episode numbers, for use with a show in request bodies.</summary>
	public static TraktEpisode FromNumber(int season, int number) => new() { Season = season, Number = number };

	/// <inheritdoc />
	public override string ToString() => $"{Season}x{Number:00} {Title}";

}
