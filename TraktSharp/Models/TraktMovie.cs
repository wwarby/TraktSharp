using System;
using System.Collections.Generic;

namespace TraktSharp.Models;

/// <summary>
///     A movie. Only <see cref="Title" />, <see cref="Year" /> and <see cref="Ids" /> are returned by default; request
///     <see cref="TraktExtended.Full" /> for the rest.
/// </summary>
public class TraktMovie : TraktObject {

	/// <summary>The title.</summary>
	public string? Title { get; set; }

	/// <summary>The release year.</summary>
	public int? Year { get; set; }

	/// <summary>Identifiers.</summary>
	public TraktMovieIds? Ids { get; set; }

	/// <summary>Images. Requested with <see cref="TraktExtended.Full" /> or <see cref="TraktExtended.Images" />.</summary>
	public TraktImages? Images { get; set; }

	/// <summary>The tagline.</summary>
	public string? Tagline { get; set; }

	/// <summary>A synopsis.</summary>
	public string? Overview { get; set; }

	/// <summary>The release date (UTC midnight).</summary>
	public DateTimeOffset? Released { get; set; }

	/// <summary>Running time in minutes.</summary>
	public int? Runtime { get; set; }

	/// <summary>Two-letter country code.</summary>
	public string? Country { get; set; }

	/// <summary>Status: <c>released</c>, <c>in production</c>, <c>post production</c>, <c>planned</c>, <c>rumored</c> or <c>canceled</c>.</summary>
	public string? Status { get; set; }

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

	/// <summary>When Trakt last updated the movie.</summary>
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

	/// <summary>Certification, for example <c>PG-13</c>.</summary>
	public string? Certification { get; set; }

	/// <summary>The title in the original language.</summary>
	public string? OriginalTitle { get; set; }

	/// <summary>Whether there is a scene after the credits.</summary>
	public bool? AfterCredits { get; set; }

	/// <summary>Whether there is a scene during the credits.</summary>
	public bool? DuringCredits { get; set; }

	/// <summary>Poster colours. Requested with <see cref="TraktExtended.Colors" />.</summary>
	public TraktMediaColors? Colors { get; set; }

	/// <summary>Social media handles.</summary>
	public TraktSocialIds? SocialIds { get; set; }

	/// <summary>Creates a movie reference from its Trakt ID, for use in request bodies.</summary>
	public static TraktMovie FromTraktId(long traktId) => new() { Ids = new TraktMovieIds { Trakt = traktId } };

	/// <summary>Creates a movie reference from its Trakt slug, for use in request bodies.</summary>
	public static TraktMovie FromSlug(string slug) => new() { Ids = new TraktMovieIds { Slug = slug } };

	/// <summary>Creates a movie reference from its IMDb ID, for use in request bodies.</summary>
	public static TraktMovie FromImdbId(string imdbId) => new() { Ids = new TraktMovieIds { Imdb = imdbId } };

	/// <summary>Creates a movie reference from its TMDB ID, for use in request bodies.</summary>
	public static TraktMovie FromTmdbId(long tmdbId) => new() { Ids = new TraktMovieIds { Tmdb = tmdbId } };

	/// <inheritdoc />
	public override string ToString() => Year.HasValue ? $"{Title} ({Year})" : Title ?? base.ToString()!;

}
