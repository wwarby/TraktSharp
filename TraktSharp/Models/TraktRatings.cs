using System.Collections.Generic;

namespace TraktSharp.Models;

/// <summary>
///     Ratings for a movie, show, season or episode. With <see cref="TraktExtended.All" />, external ratings (IMDb, TMDB,
///     Metascore, Rotten Tomatoes, Letterboxd and MyAnimeList) are included too.
/// </summary>
public sealed class TraktRatings : TraktObject {

	/// <summary>The Trakt rating, from 0 to 10.</summary>
	public double? Rating { get; set; }

	/// <summary>Number of Trakt votes.</summary>
	public int? Votes { get; set; }

	/// <summary>Number of votes for each score from 1 to 10.</summary>
	public IReadOnlyDictionary<string, double>? Distribution { get; set; }

	/// <summary>Trakt ratings, when external ratings are requested.</summary>
	public TraktRatingSource? Trakt { get; set; }

	/// <summary>TMDB rating.</summary>
	public TraktRatingSource? Tmdb { get; set; }

	/// <summary>IMDb rating.</summary>
	public TraktRatingSource? Imdb { get; set; }

	/// <summary>Metascore.</summary>
	public TraktRatingSource? Metascore { get; set; }

	/// <summary>Rotten Tomatoes scores.</summary>
	public TraktRatingSource? RottenTomatoes { get; set; }

	/// <summary>Letterboxd rating (movies).</summary>
	public TraktRatingSource? Letterboxd { get; set; }

	/// <summary>MyAnimeList rating.</summary>
	public TraktRatingSource? Mal { get; set; }

}

/// <summary>A rating from one source.</summary>
public sealed class TraktRatingSource : TraktObject {

	/// <summary>The rating, on the source's own scale.</summary>
	public double? Rating { get; set; }

	/// <summary>Number of votes.</summary>
	public int? Votes { get; set; }

	/// <summary>A link to the item on the source.</summary>
	public string? Link { get; set; }

	/// <summary>Score distribution (Trakt only).</summary>
	public IReadOnlyDictionary<string, double>? Distribution { get; set; }

	/// <summary>Rotten Tomatoes audience score.</summary>
	public int? UserRating { get; set; }

	/// <summary>Rotten Tomatoes critics state, for example <c>fresh</c>.</summary>
	public string? State { get; set; }

	/// <summary>Rotten Tomatoes audience state, for example <c>upright</c>.</summary>
	public string? UserState { get; set; }

}
