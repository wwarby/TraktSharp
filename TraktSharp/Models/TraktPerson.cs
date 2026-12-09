using System;

namespace TraktSharp.Models;

/// <summary>A person (cast or crew).</summary>
public sealed class TraktPerson : TraktObject {

	/// <summary>The person's name.</summary>
	public string? Name { get; set; }

	/// <summary>Identifiers.</summary>
	public TraktPersonIds? Ids { get; set; }

	/// <summary>Social media handles.</summary>
	public TraktSocialIds? SocialIds { get; set; }

	/// <summary>A biography.</summary>
	public string? Biography { get; set; }

	/// <summary>A short summary of the biography, a sentence or two long.</summary>
	public string? Summary { get; set; }

	/// <summary>Date of birth.</summary>
	public DateTimeOffset? Birthday { get; set; }

	/// <summary>Date of death.</summary>
	public DateTimeOffset? Death { get; set; }

	/// <summary>Place of birth.</summary>
	public string? Birthplace { get; set; }

	/// <summary>Height in centimetres.</summary>
	public double? Height { get; set; }

	/// <summary>Homepage URL.</summary>
	public string? Homepage { get; set; }

	/// <summary><c>male</c>, <c>female</c>, <c>non_binary</c> or <c>unknown</c>.</summary>
	public string? Gender { get; set; }

	/// <summary>The department the person is best known for, for example <c>acting</c>.</summary>
	public string? KnownForDepartment { get; set; }

	/// <summary>When Trakt last updated the person.</summary>
	public DateTimeOffset? UpdatedAt { get; set; }

	/// <summary>Images (headshots and fanart).</summary>
	public TraktImages? Images { get; set; }

	/// <summary>Creates a person reference from its Trakt ID, for use in request bodies.</summary>
	public static TraktPerson FromTraktId(long traktId) => new() { Ids = new TraktPersonIds { Trakt = traktId } };

	/// <summary>Creates a person reference from its Trakt slug, for use in request bodies.</summary>
	public static TraktPerson FromSlug(string slug) => new() { Ids = new TraktPersonIds { Slug = slug } };

	/// <summary>Creates a person reference from its IMDb ID, for use in request bodies.</summary>
	public static TraktPerson FromImdbId(string imdbId) => new() { Ids = new TraktPersonIds { Imdb = imdbId } };

	/// <summary>Creates a person reference from its TMDB ID, for use in request bodies.</summary>
	public static TraktPerson FromTmdbId(long tmdbId) => new() { Ids = new TraktPersonIds { Tmdb = tmdbId } };

	/// <inheritdoc />
	public override string ToString() => Name ?? base.ToString()!;

}
