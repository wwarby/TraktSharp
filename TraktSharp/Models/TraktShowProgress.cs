using System;
using System.Collections.Generic;

namespace TraktSharp.Models;

/// <summary>The signed-in user's watched or collected progress for a show.</summary>
public sealed class TraktShowProgress : TraktObject {

	/// <summary>Episodes aired.</summary>
	public int? Aired { get; set; }

	/// <summary>Episodes watched or collected.</summary>
	public int? Completed { get; set; }

	/// <summary>When the user last watched an episode (watched progress).</summary>
	public DateTimeOffset? LastWatchedAt { get; set; }

	/// <summary>When the user last collected an episode (collection progress).</summary>
	public DateTimeOffset? LastCollectedAt { get; set; }

	/// <summary>When the user reset their progress, if they did (VIP).</summary>
	public DateTimeOffset? ResetAt { get; set; }

	/// <summary>Per-season progress.</summary>
	public IReadOnlyList<TraktSeasonProgress>? Seasons { get; set; }

	/// <summary>Seasons the user has hidden.</summary>
	public IReadOnlyList<TraktSeason>? HiddenSeasons { get; set; }

	/// <summary>The next episode to watch or collect.</summary>
	public TraktEpisode? NextEpisode { get; set; }

	/// <summary>The last episode watched or collected.</summary>
	public TraktEpisode? LastEpisode { get; set; }

	/// <summary>Play and time stats, requested with <c>includeStats</c>.</summary>
	public TraktProgressStats? Stats { get; set; }

}

/// <summary>Progress for one season.</summary>
public sealed class TraktSeasonProgress : TraktObject {

	/// <summary>The season number.</summary>
	public int? Number { get; set; }

	/// <summary>The season title.</summary>
	public string? Title { get; set; }

	/// <summary>Episodes aired.</summary>
	public int? Aired { get; set; }

	/// <summary>Episodes watched or collected.</summary>
	public int? Completed { get; set; }

	/// <summary>Per-episode progress.</summary>
	public IReadOnlyList<TraktEpisodeProgress>? Episodes { get; set; }

	/// <summary>Play and time stats.</summary>
	public TraktProgressStats? Stats { get; set; }

}

/// <summary>Progress for one episode.</summary>
public sealed class TraktEpisodeProgress : TraktObject {

	/// <summary>The episode number.</summary>
	public int? Number { get; set; }

	/// <summary>Whether it was watched or collected.</summary>
	public bool? Completed { get; set; }

	/// <summary>When it was last watched.</summary>
	public DateTimeOffset? LastWatchedAt { get; set; }

	/// <summary>When it was collected.</summary>
	public DateTimeOffset? CollectedAt { get; set; }

	/// <summary>Play and time stats.</summary>
	public TraktProgressStats? Stats { get; set; }

}

/// <summary>Play and time stats in progress responses.</summary>
public sealed class TraktProgressStats : TraktObject {

	/// <summary>Number of plays.</summary>
	public int? PlayCount { get; set; }

	/// <summary>Minutes watched.</summary>
	public int? MinutesWatched { get; set; }

	/// <summary>Minutes left to watch.</summary>
	public int? MinutesLeft { get; set; }

}
