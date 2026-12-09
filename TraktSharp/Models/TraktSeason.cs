using System;
using System.Collections.Generic;

namespace TraktSharp.Models;

/// <summary>A season of a show.</summary>
public sealed class TraktSeason : TraktObject {

	/// <summary>The season number. Specials are season 0.</summary>
	public int? Number { get; set; }

	/// <summary>Identifiers.</summary>
	public TraktSeasonIds? Ids { get; set; }

	/// <summary>Number of episodes that have aired.</summary>
	public int? AiredEpisodes { get; set; }

	/// <summary>Trakt rating, from 0 to 10.</summary>
	public double? Rating { get; set; }

	/// <summary>Number of Trakt votes.</summary>
	public int? Votes { get; set; }

	/// <summary>Number of episodes.</summary>
	public int? EpisodeCount { get; set; }

	/// <summary>The title.</summary>
	public string? Title { get; set; }

	/// <summary>The title in the show's original language.</summary>
	public string? OriginalTitle { get; set; }

	/// <summary>A synopsis.</summary>
	public string? Overview { get; set; }

	/// <summary>When the first episode aired.</summary>
	public DateTimeOffset? FirstAired { get; set; }

	/// <summary>When Trakt last updated the season.</summary>
	public DateTimeOffset? UpdatedAt { get; set; }

	/// <summary>Total running time in minutes (may be approximate).</summary>
	public int? TotalRuntime { get; set; }

	/// <summary>The network.</summary>
	public string? Network { get; set; }

	/// <summary>Images.</summary>
	public TraktImages? Images { get; set; }

	/// <summary>The episodes, when requested with <see cref="TraktExtended.Episodes" />.</summary>
	public IReadOnlyList<TraktEpisode>? Episodes { get; set; }

	/// <summary>Creates a season reference from its Trakt ID, for use in request bodies.</summary>
	public static TraktSeason FromTraktId(long traktId) => new() { Ids = new TraktSeasonIds { Trakt = traktId } };

	/// <summary>Creates a season reference from its number, for use with a show in request bodies.</summary>
	public static TraktSeason FromNumber(int number) => new() { Number = number };

}
