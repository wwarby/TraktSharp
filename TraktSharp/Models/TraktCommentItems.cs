using System;
using System.Collections.Generic;

namespace TraktSharp.Models;

/// <summary>A comment together with what it is about.</summary>
public sealed class TraktCommentItem : TraktObject {

	/// <summary><c>movie</c>, <c>show</c>, <c>season</c>, <c>episode</c>, <c>person</c> or <c>list</c>.</summary>
	public string? Type { get; set; }

	/// <summary>The comment (comment feeds).</summary>
	public TraktComment? Comment { get; set; }

	/// <summary>The movie.</summary>
	public TraktMovie? Movie { get; set; }

	/// <summary>The show.</summary>
	public TraktShow? Show { get; set; }

	/// <summary>The season.</summary>
	public TraktSeason? Season { get; set; }

	/// <summary>The episode.</summary>
	public TraktEpisode? Episode { get; set; }

	/// <summary>The person.</summary>
	public TraktPerson? Person { get; set; }

	/// <summary>The list.</summary>
	public TraktList? List { get; set; }

	/// <summary>The user, when the item is a user's profile.</summary>
	public TraktUser? User { get; set; }

}

/// <summary>A user's like of a comment or list.</summary>
public sealed class TraktLike : TraktObject {

	/// <summary>When it was liked.</summary>
	public DateTimeOffset? LikedAt { get; set; }

	/// <summary>Who liked it.</summary>
	public TraktUser? User { get; set; }

}

/// <summary>A user's reaction to a comment.</summary>
public sealed class TraktReaction : TraktObject {

	/// <summary>When the user reacted.</summary>
	public DateTimeOffset? ReactedAt { get; set; }

	/// <summary>The reaction.</summary>
	public TraktReactionInfo? Reaction { get; set; }

	/// <summary>Who reacted.</summary>
	public TraktUser? User { get; set; }

}

/// <summary>The kind of a reaction.</summary>
public sealed class TraktReactionInfo : TraktObject {

	/// <summary>The reaction type.</summary>
	public TraktReactionType Type { get; set; }

}

/// <summary>Counts of the reactions to a comment.</summary>
public sealed class TraktReactionSummary : TraktObject {

	/// <summary>Total reactions.</summary>
	public int? ReactionCount { get; set; }

	/// <summary>Users who reacted.</summary>
	public int? UserCount { get; set; }

	/// <summary>Reactions by type, keyed by wire name such as <c>like</c> or <c>laugh</c>.</summary>
	public IReadOnlyDictionary<string, int>? Distribution { get; set; }

}

/// <summary>
///     What a new comment or note is about. Create one with the static methods, from the item's Trakt ID. Comments accept
///     movies, shows, seasons, episodes and lists; notes accept movies, shows, seasons, episodes and people.
/// </summary>
public sealed class TraktTarget {

	private TraktTarget(string key, long traktId) {
		Key = key;
		TraktId = traktId;
	}

	internal string Key { get; }

	internal long TraktId { get; }

	/// <summary>A movie.</summary>
	public static TraktTarget Movie(long traktId) => new("movie", traktId);

	/// <summary>A show.</summary>
	public static TraktTarget Show(long traktId) => new("show", traktId);

	/// <summary>A season.</summary>
	public static TraktTarget Season(long traktId) => new("season", traktId);

	/// <summary>An episode.</summary>
	public static TraktTarget Episode(long traktId) => new("episode", traktId);

	/// <summary>A list.</summary>
	public static TraktTarget List(long traktId) => new("list", traktId);

	/// <summary>A person.</summary>
	public static TraktTarget Person(long traktId) => new("person", traktId);

}
