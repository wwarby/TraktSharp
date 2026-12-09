using System.Collections.Generic;

namespace TraktSharp.Models;

/// <summary>
///     Cast and crew. For a movie, show, season or episode, each entry has a <see cref="TraktCastMember.Person" />. For a
///     person's credits, each entry has a <see cref="TraktCastMember.Movie" /> or <see cref="TraktCastMember.Show" />.
/// </summary>
public sealed class TraktCredits : TraktObject {

	/// <summary>The cast.</summary>
	public IReadOnlyList<TraktCastMember>? Cast { get; set; }

	/// <summary>Guest stars, requested with <see cref="TraktExtended.GuestStars" /> (episodes and shows).</summary>
	public IReadOnlyList<TraktCastMember>? GuestStars { get; set; }

	/// <summary>The crew, grouped by department (for example <c>directing</c>, <c>writing</c>, <c>production</c>).</summary>
	public IReadOnlyDictionary<string, IReadOnlyList<TraktCrewMember>>? Crew { get; set; }

}

/// <summary>A cast credit.</summary>
public sealed class TraktCastMember : TraktObject {

	/// <summary>The main character name.</summary>
	public string? Character { get; set; }

	/// <summary>All character names.</summary>
	public IReadOnlyList<string>? Characters { get; set; }

	/// <summary>Number of episodes, for shows.</summary>
	public int? EpisodeCount { get; set; }

	/// <summary>Whether the person is a series regular (person show credits).</summary>
	public bool? SeriesRegular { get; set; }

	/// <summary>Billing order, from 0 for the top-billed cast member (show, season and episode credits).</summary>
	public int? Order { get; set; }

	/// <summary>The person (media credits).</summary>
	public TraktPerson? Person { get; set; }

	/// <summary>The movie (person credits).</summary>
	public TraktMovie? Movie { get; set; }

	/// <summary>The show (person credits).</summary>
	public TraktShow? Show { get; set; }

	/// <summary>Headshots.</summary>
	public TraktImages? Images { get; set; }

}

/// <summary>A crew credit.</summary>
public sealed class TraktCrewMember : TraktObject {

	/// <summary>The main job.</summary>
	public string? Job { get; set; }

	/// <summary>All jobs.</summary>
	public IReadOnlyList<string>? Jobs { get; set; }

	/// <summary>Number of episodes, for shows.</summary>
	public int? EpisodeCount { get; set; }

	/// <summary>The person (media credits).</summary>
	public TraktPerson? Person { get; set; }

	/// <summary>The movie (person credits).</summary>
	public TraktMovie? Movie { get; set; }

	/// <summary>The show (person credits).</summary>
	public TraktShow? Show { get; set; }

	/// <summary>Headshots.</summary>
	public TraktImages? Images { get; set; }

}
