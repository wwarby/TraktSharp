using System;

namespace TraktSharp.Models;

/// <summary>A comment, review or reply.</summary>
public sealed class TraktComment : TraktObject {

	/// <summary>The comment ID.</summary>
	public long Id { get; set; }

	/// <summary>The ID of the comment this replies to, or 0 for a top-level comment.</summary>
	public long? ParentId { get; set; }

	/// <summary>When the comment was posted.</summary>
	public DateTimeOffset? CreatedAt { get; set; }

	/// <summary>When the comment was last edited.</summary>
	public DateTimeOffset? UpdatedAt { get; set; }

	/// <summary>The text.</summary>
	public string? Comment { get; set; }

	/// <summary>An attached GIF.</summary>
	public TraktCommentGif? Gif { get; set; }

	/// <summary>Whether the comment contains spoilers.</summary>
	public bool? Spoiler { get; set; }

	/// <summary>Whether the comment is a review (200 words or more).</summary>
	public bool? Review { get; set; }

	/// <summary>Number of replies.</summary>
	public int? Replies { get; set; }

	/// <summary>Number of likes.</summary>
	public int? Likes { get; set; }

	/// <summary>Two-letter language code.</summary>
	public string? Language { get; set; }

	/// <summary>The author's rating of the item, if any.</summary>
	public int? UserRating { get; set; }

	/// <summary>The author's stats for the item.</summary>
	public TraktCommentUserStats? UserStats { get; set; }

	/// <summary>The author.</summary>
	public TraktUser? User { get; set; }

}

/// <summary>A GIF attached to a comment.</summary>
public sealed class TraktCommentGif : TraktObject {

	/// <summary>The GIF URL.</summary>
	public string? Url { get; set; }

	/// <summary>The GIF slug.</summary>
	public string? Slug { get; set; }

	/// <summary>Width in pixels, or 0 when unknown.</summary>
	public int? Width { get; set; }

	/// <summary>Height in pixels, or 0 when unknown.</summary>
	public int? Height { get; set; }

}

/// <summary>A comment author's stats for the commented item.</summary>
public sealed class TraktCommentUserStats : TraktObject {

	/// <summary>The author's rating.</summary>
	public int? Rating { get; set; }

	/// <summary>How many times the author played the item.</summary>
	public int? PlayCount { get; set; }

	/// <summary>How many times the author completed the item.</summary>
	public int? CompletedCount { get; set; }

}
