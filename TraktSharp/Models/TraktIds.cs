namespace TraktSharp.Models;

/// <summary>Identifiers for a movie.</summary>
public sealed class TraktMovieIds : TraktObject {

	/// <summary>Trakt ID.</summary>
	public long? Trakt { get; set; }

	/// <summary>Trakt slug, for example <c>tron-legacy-2010</c>.</summary>
	public string? Slug { get; set; }

	/// <summary>IMDb ID, for example <c>tt1104001</c>.</summary>
	public string? Imdb { get; set; }

	/// <summary>TMDB ID.</summary>
	public long? Tmdb { get; set; }

	/// <summary>Plex IDs. Requested with <see cref="TraktExtended.StreamingIds" />.</summary>
	public TraktPlexIds? Plex { get; set; }

}

/// <summary>Identifiers for a show.</summary>
public sealed class TraktShowIds : TraktObject {

	/// <summary>Trakt ID.</summary>
	public long? Trakt { get; set; }

	/// <summary>Trakt slug.</summary>
	public string? Slug { get; set; }

	/// <summary>TVDB ID.</summary>
	public long? Tvdb { get; set; }

	/// <summary>IMDb ID.</summary>
	public string? Imdb { get; set; }

	/// <summary>TMDB ID.</summary>
	public long? Tmdb { get; set; }

	/// <summary>Plex IDs. Requested with <see cref="TraktExtended.StreamingIds" />.</summary>
	public TraktPlexIds? Plex { get; set; }

}

/// <summary>Identifiers for a season.</summary>
public sealed class TraktSeasonIds : TraktObject {

	/// <summary>Trakt ID.</summary>
	public long? Trakt { get; set; }

	/// <summary>TVDB ID.</summary>
	public long? Tvdb { get; set; }

	/// <summary>TMDB ID.</summary>
	public long? Tmdb { get; set; }

	/// <summary>Plex IDs.</summary>
	public TraktPlexIds? Plex { get; set; }

}

/// <summary>Identifiers for an episode.</summary>
public sealed class TraktEpisodeIds : TraktObject {

	/// <summary>Trakt ID.</summary>
	public long? Trakt { get; set; }

	/// <summary>TVDB ID.</summary>
	public long? Tvdb { get; set; }

	/// <summary>IMDb ID.</summary>
	public string? Imdb { get; set; }

	/// <summary>TMDB ID.</summary>
	public long? Tmdb { get; set; }

	/// <summary>Plex IDs. Requested with <see cref="TraktExtended.StreamingIds" />.</summary>
	public TraktPlexIds? Plex { get; set; }

}

/// <summary>Identifiers for a person.</summary>
public sealed class TraktPersonIds : TraktObject {

	/// <summary>Trakt ID.</summary>
	public long? Trakt { get; set; }

	/// <summary>Trakt slug.</summary>
	public string? Slug { get; set; }

	/// <summary>TVDB ID.</summary>
	public long? Tvdb { get; set; }

	/// <summary>IMDb ID.</summary>
	public string? Imdb { get; set; }

	/// <summary>TMDB ID.</summary>
	public long? Tmdb { get; set; }

}

/// <summary>Identifiers for a user.</summary>
public sealed class TraktUserIds : TraktObject {

	/// <summary>Trakt ID.</summary>
	public long? Trakt { get; set; }

	/// <summary>The user's slug, used in URLs and as the user ID in API calls.</summary>
	public string? Slug { get; set; }

	/// <summary>The user's UUID, returned by some endpoints.</summary>
	public string? Uuid { get; set; }

}

/// <summary>Identifiers for a list, smart list, studio, network or other object identified by Trakt ID and slug.</summary>
public sealed class TraktListIds : TraktObject {

	/// <summary>Trakt ID.</summary>
	public long? Trakt { get; set; }

	/// <summary>Trakt slug.</summary>
	public string? Slug { get; set; }

	/// <summary>TMDB ID, where the object has one (studios and networks).</summary>
	public long? Tmdb { get; set; }

}

/// <summary>Plex identifiers.</summary>
public sealed class TraktPlexIds : TraktObject {

	/// <summary>Plex GUID.</summary>
	public string? Guid { get; set; }

	/// <summary>Plex slug.</summary>
	public string? Slug { get; set; }

}

/// <summary>Social media handles for a movie, show or person.</summary>
public sealed class TraktSocialIds : TraktObject {

	/// <summary>X (Twitter) handle.</summary>
	public string? Twitter { get; set; }

	/// <summary>Facebook handle.</summary>
	public string? Facebook { get; set; }

	/// <summary>Instagram handle.</summary>
	public string? Instagram { get; set; }

	/// <summary>Wikipedia page.</summary>
	public string? Wikipedia { get; set; }

	/// <summary>TikTok handle (people only).</summary>
	public string? Tiktok { get; set; }

	/// <summary>YouTube channel (people only).</summary>
	public string? Youtube { get; set; }

	/// <summary>Wikidata ID (people only).</summary>
	public string? Wikidata { get; set; }

	/// <summary>The language of the Wikipedia page (people only).</summary>
	public string? WikipediaLanguage { get; set; }

}
