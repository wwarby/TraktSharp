using System;

namespace TraktSharp.Models;

/// <summary>A user's list.</summary>
public sealed class TraktList : TraktObject {

	/// <summary>The list name.</summary>
	public string? Name { get; set; }

	/// <summary>The description.</summary>
	public string? Description { get; set; }

	/// <summary>Who can see the list.</summary>
	public TraktPrivacy? Privacy { get; set; }

	/// <summary>A link for sharing the list.</summary>
	public string? ShareLink { get; set; }

	/// <summary><c>personal</c>, <c>official</c>, <c>watchlist</c> or <c>favorites</c>.</summary>
	public string? Type { get; set; }

	/// <summary>Whether items show their rank numbers.</summary>
	public bool? DisplayNumbers { get; set; }

	/// <summary>Whether comments are allowed.</summary>
	public bool? AllowComments { get; set; }

	/// <summary>The default sort field.</summary>
	public string? SortBy { get; set; }

	/// <summary>The default sort direction.</summary>
	public TraktSortDirection? SortHow { get; set; }

	/// <summary>When the list was created.</summary>
	public DateTimeOffset? CreatedAt { get; set; }

	/// <summary>When the list was last updated.</summary>
	public DateTimeOffset? UpdatedAt { get; set; }

	/// <summary>Number of items.</summary>
	public int? ItemCount { get; set; }

	/// <summary>Total running time of the items in minutes.</summary>
	public int? TotalRuntime { get; set; }

	/// <summary>Number of comments.</summary>
	public int? CommentCount { get; set; }

	/// <summary>Number of likes.</summary>
	public int? Likes { get; set; }

	/// <summary>Identifiers.</summary>
	public TraktListIds? Ids { get; set; }

	/// <summary>The owner.</summary>
	public TraktUser? User { get; set; }

	/// <summary>Poster collage.</summary>
	public TraktImages? Images { get; set; }

	/// <summary>For lists copied from an external source that is no longer updated, where it came from.</summary>
	public TraktListStaleOrigin? StaleOrigin { get; set; }

	/// <summary>If the list was converted to a smart list, the new smart list's IDs.</summary>
	public TraktListReference? ConvertedTo { get; set; }

	/// <inheritdoc />
	public override string ToString() => Name ?? base.ToString()!;

}

/// <summary>Where a stale imported list came from.</summary>
public sealed class TraktListStaleOrigin : TraktObject {

	/// <summary>The source name.</summary>
	public string? Name { get; set; }

	/// <summary>The source URL.</summary>
	public string? Url { get; set; }

}

/// <summary>A reference to a list or smart list by its IDs.</summary>
public sealed class TraktListReference : TraktObject {

	/// <summary>Identifiers.</summary>
	public TraktListIds? Ids { get; set; }

}
