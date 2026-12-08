using System.Collections.Generic;

namespace TraktSharp.Models;

/// <summary>A search result.</summary>
public sealed class TraktSearchResult : TraktObject {

	/// <summary>Relevance score.</summary>
	public double? Score { get; set; }

	/// <summary><c>movie</c>, <c>show</c>, <c>episode</c>, <c>person</c> or <c>list</c>.</summary>
	public string? Type { get; set; }

	/// <summary>The movie, when <see cref="Type" /> is <c>movie</c>.</summary>
	public TraktMovie? Movie { get; set; }

	/// <summary>The show, when <see cref="Type" /> is <c>show</c> or <c>episode</c>.</summary>
	public TraktShow? Show { get; set; }

	/// <summary>The episode, when <see cref="Type" /> is <c>episode</c>.</summary>
	public TraktEpisode? Episode { get; set; }

	/// <summary>The person, when <see cref="Type" /> is <c>person</c>.</summary>
	public TraktPerson? Person { get; set; }

	/// <summary>The list, when <see cref="Type" /> is <c>list</c>.</summary>
	public TraktList? List { get; set; }

}

/// <summary>An item that people are searching for right now.</summary>
public sealed class TraktSearchTrend : TraktObject {

	/// <summary>The Trakt ID of the item.</summary>
	public long? Id { get; set; }

	/// <summary>How many recent searches led to the item.</summary>
	public int? Count { get; set; }

	/// <summary><c>movie</c>, <c>show</c> or <c>person</c>.</summary>
	public string? Type { get; set; }

	/// <summary>The movie.</summary>
	public TraktMovie? Movie { get; set; }

	/// <summary>The show.</summary>
	public TraktShow? Show { get; set; }

	/// <summary>The person.</summary>
	public TraktPerson? Person { get; set; }

}

/// <summary>A user who recommended or favorited an item, with their note.</summary>
public sealed class TraktRecommender : TraktUser {

	/// <summary>The user's note about the item.</summary>
	public string? Notes { get; set; }

}

/// <summary>A movie recommended for the signed-in user.</summary>
public sealed class TraktRecommendedMovie : TraktMovie {

	/// <summary>Users the signed-in user follows who favorited the movie.</summary>
	public IReadOnlyList<TraktRecommender>? FavoritedBy { get; set; }

	/// <summary>Users the signed-in user follows who recommended the movie.</summary>
	public IReadOnlyList<TraktRecommender>? RecommendedBy { get; set; }

}

/// <summary>A show recommended for the signed-in user.</summary>
public sealed class TraktRecommendedShow : TraktShow {

	/// <summary>Users the signed-in user follows who favorited the show.</summary>
	public IReadOnlyList<TraktRecommender>? FavoritedBy { get; set; }

	/// <summary>Users the signed-in user follows who recommended the show.</summary>
	public IReadOnlyList<TraktRecommender>? RecommendedBy { get; set; }

}
