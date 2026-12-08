using System;

namespace TraktSharp.Models;

/// <summary>A user's private or shared note about an item.</summary>
public sealed class TraktNote : TraktObject {

	/// <summary>The note ID.</summary>
	public long Id { get; set; }

	/// <summary>The text.</summary>
	public string? Notes { get; set; }

	/// <summary>Who can see the note.</summary>
	public TraktPrivacy? Privacy { get; set; }

	/// <summary>Whether the note contains spoilers.</summary>
	public bool? Spoiler { get; set; }

	/// <summary>When the note was created.</summary>
	public DateTimeOffset? CreatedAt { get; set; }

	/// <summary>When the note was last changed.</summary>
	public DateTimeOffset? UpdatedAt { get; set; }

	/// <summary>What the note is about.</summary>
	public TraktNoteItem? Item { get; set; }

}

/// <summary>What a note is about.</summary>
public sealed class TraktNoteItem : TraktObject {

	/// <summary><c>movie</c>, <c>show</c>, <c>season</c>, <c>episode</c>, <c>person</c>, <c>history</c>, <c>collection</c> or <c>rating</c>.</summary>
	public string? Type { get; set; }

	/// <summary>The history, collection or rating entry the note is attached to, if any.</summary>
	public TraktNoteAttachment? AttachedTo { get; set; }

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

}

/// <summary>A history, collection or rating entry that a note is attached to.</summary>
public sealed class TraktNoteAttachment : TraktObject {

	/// <summary><c>history</c>, <c>collection</c> or <c>rating</c>.</summary>
	public string? Type { get; set; }

	/// <summary>The entry ID, for history entries.</summary>
	public long? Id { get; set; }

}
