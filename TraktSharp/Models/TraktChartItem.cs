using System;

namespace TraktSharp.Models;

/// <summary>
///     A movie or show in a chart (trending, anticipated, most watched, box office, recently updated and so on), with
///     the numbers for that chart. Only the numbers that apply to the chart are set.
/// </summary>
public sealed class TraktChartItem : TraktObject {

	/// <summary><c>movie</c> or <c>show</c>, on endpoints that mix both.</summary>
	public string? Type { get; set; }

	/// <summary>The movie, for movie charts.</summary>
	public TraktMovie? Movie { get; set; }

	/// <summary>The show, for show charts.</summary>
	public TraktShow? Show { get; set; }

	/// <summary>The person, for people update feeds.</summary>
	public TraktPerson? Person { get; set; }

	/// <summary>People watching right now (trending).</summary>
	public int? Watchers { get; set; }

	/// <summary>Number of lists it was added to (anticipated).</summary>
	public int? ListCount { get; set; }

	/// <summary>Number of users who favorited it (favorited).</summary>
	public int? UserCount { get; set; }

	/// <summary>Unique watchers in the period (watched, played, collected).</summary>
	public int? WatcherCount { get; set; }

	/// <summary>Plays in the period (watched, played, collected).</summary>
	public int? PlayCount { get; set; }

	/// <summary>Collections in the period (watched, played, collected).</summary>
	public int? CollectedCount { get; set; }

	/// <summary>Unique collectors in the period (shows).</summary>
	public int? CollectorCount { get; set; }

	/// <summary>Weekend box office revenue in US dollars (box office).</summary>
	public long? Revenue { get; set; }

	/// <summary>When the item was updated (updates).</summary>
	public DateTimeOffset? UpdatedAt { get; set; }

}

/// <summary>An upcoming movie or show recommended for the signed-in user.</summary>
public sealed class TraktAnticipatedRecommendation : TraktObject {

	/// <summary>How strongly it is recommended.</summary>
	public double? Score { get; set; }

	/// <summary>The release date, when known.</summary>
	public DateTimeOffset? Released { get; set; }

	/// <summary>The movie.</summary>
	public TraktMovie? Movie { get; set; }

	/// <summary>The show.</summary>
	public TraktShow? Show { get; set; }

}
