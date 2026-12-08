namespace TraktSharp.Models;

/// <summary>Community stats for a movie, show, season or episode.</summary>
public sealed class TraktStats : TraktObject {

	/// <summary>Unique users who watched it.</summary>
	public int? Watchers { get; set; }

	/// <summary>Total plays.</summary>
	public int? Plays { get; set; }

	/// <summary>Unique users who collected it.</summary>
	public int? Collectors { get; set; }

	/// <summary>Unique users who collected at least one episode (shows).</summary>
	public int? CollectedEpisodes { get; set; }

	/// <summary>Number of comments.</summary>
	public int? Comments { get; set; }

	/// <summary>Number of lists it appears on.</summary>
	public int? Lists { get; set; }

	/// <summary>Number of votes.</summary>
	public int? Votes { get; set; }

	/// <summary>Number of users who favorited it.</summary>
	public int? Favorited { get; set; }

	/// <summary>Number of users who recommended it.</summary>
	public int? Recommended { get; set; }

}
