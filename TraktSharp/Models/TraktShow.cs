using System;
using System.Collections.Generic;

namespace TraktSharp.Models;

/// <summary>
///     A show. Only <see cref="Title" />, <see cref="Year" /> and <see cref="Ids" /> are returned by default; request
///     <see cref="TraktExtended.Full" /> for the rest.
/// </summary>
public class TraktShow : TraktObject {

	/// <summary>The title.</summary>
	public string? Title { get; set; }

	/// <summary>The year the show premiered.</summary>
	public int? Year { get; set; }

	/// <summary>Identifiers.</summary>
	public TraktShowIds? Ids { get; set; }

	/// <summary>Images.</summary>
	public TraktImages? Images { get; set; }

	/// <summary>Number of episodes that have aired.</summary>
	public int? AiredEpisodes { get; set; }

	/// <summary>The tagline.</summary>
	public string? Tagline { get; set; }

	/// <summary>A synopsis.</summary>
	public string? Overview { get; set; }

	/// <summary>When the first episode aired.</summary>
	public DateTimeOffset? FirstAired { get; set; }

	/// <summary>When the latest episode aired.</summary>
	public DateTimeOffset? LastAired { get; set; }

	/// <summary>When the show usually airs.</summary>
	public TraktShowAirs? Airs { get; set; }

	/// <summary>Typical episode running time in minutes.</summary>
	public int? Runtime { get; set; }

	/// <summary>Total running time of all episodes in minutes (may be approximate).</summary>
	public int? TotalRuntime { get; set; }

	/// <summary>Certification, for example <c>TV-MA</c>.</summary>
	public string? Certification { get; set; }

	/// <summary>The network.</summary>
	public string? Network { get; set; }

	/// <summary>Two-letter country code.</summary>
	public string? Country { get; set; }

	/// <summary>Status: <c>returning series</c>, <c>continuing</c>, <c>in production</c>, <c>planned</c>, <c>upcoming</c>, <c>pilot</c>, <c>canceled</c> or <c>ended</c>.</summary>
	public string? Status { get; set; }

	/// <summary>For ended shows, whether the story <c>concluded</c> or was left <c>open</c>.</summary>
	public string? Ending { get; set; }

	/// <summary>Trakt rating, from 0 to 10.</summary>
	public double? Rating { get; set; }

	/// <summary>Number of Trakt votes.</summary>
	public int? Votes { get; set; }

	/// <summary>Number of comments.</summary>
	public int? CommentCount { get; set; }

	/// <summary>Trailer URL.</summary>
	public string? Trailer { get; set; }

	/// <summary>Homepage URL.</summary>
	public string? Homepage { get; set; }

	/// <summary>When Trakt last updated the show.</summary>
	public DateTimeOffset? UpdatedAt { get; set; }

	/// <summary>Primary language code.</summary>
	public string? Language { get; set; }

	/// <summary>All spoken language codes.</summary>
	public IReadOnlyList<string>? Languages { get; set; }

	/// <summary>Language codes with translations available.</summary>
	public IReadOnlyList<string>? AvailableTranslations { get; set; }

	/// <summary>Genre slugs.</summary>
	public IReadOnlyList<string>? Genres { get; set; }

	/// <summary>Subgenre slugs.</summary>
	public IReadOnlyList<string>? Subgenres { get; set; }

	/// <summary>The title in the original language.</summary>
	public string? OriginalTitle { get; set; }

	/// <summary>Poster colours.</summary>
	public TraktMediaColors? Colors { get; set; }

	/// <summary>Social media handles.</summary>
	public TraktSocialIds? SocialIds { get; set; }

	/// <summary>Creates a show reference from its Trakt ID, for use in request bodies.</summary>
	public static TraktShow FromTraktId(long traktId) => new() { Ids = new TraktShowIds { Trakt = traktId } };

	/// <summary>Creates a show reference from its Trakt slug, for use in request bodies.</summary>
	public static TraktShow FromSlug(string slug) => new() { Ids = new TraktShowIds { Slug = slug } };

	/// <summary>Creates a show reference from its IMDb ID, for use in request bodies.</summary>
	public static TraktShow FromImdbId(string imdbId) => new() { Ids = new TraktShowIds { Imdb = imdbId } };

	/// <summary>Creates a show reference from its TMDB ID, for use in request bodies.</summary>
	public static TraktShow FromTmdbId(long tmdbId) => new() { Ids = new TraktShowIds { Tmdb = tmdbId } };

	/// <summary>Creates a show reference from its TVDB ID, for use in request bodies.</summary>
	public static TraktShow FromTvdbId(long tvdbId) => new() { Ids = new TraktShowIds { Tvdb = tvdbId } };

	/// <inheritdoc />
	public override string ToString() => Year.HasValue ? $"{Title} ({Year})" : Title ?? base.ToString()!;

}

/// <summary>When a show usually airs.</summary>
public sealed class TraktShowAirs : TraktObject {

	/// <summary>Day of the week, for example <c>Sunday</c>.</summary>
	public string? Day { get; set; }

	/// <summary>Local time, for example <c>21:00</c>.</summary>
	public string? Time { get; set; }

	/// <summary>IANA time zone, for example <c>America/New_York</c>.</summary>
	public string? Timezone { get; set; }

}
