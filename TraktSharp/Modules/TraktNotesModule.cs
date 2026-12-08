using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>Notes on movies, shows, seasons, episodes and people, and on history, collection and rating entries. Requires OAuth and VIP.</summary>
public sealed class TraktNotesModule : TraktModule {

	internal TraktNotesModule(TraktClient client) : base(client) { }

	/// <summary>Adds a note to an item.</summary>
	/// <param name="target">What the note is about, for example <c>TraktTarget.Movie(1)</c>.</param>
	/// <param name="notes">The text, up to 500 characters.</param>
	/// <param name="privacy">Who can see the note. Defaults to private.</param>
	/// <param name="spoiler">Whether the note contains spoilers.</param>
	/// <param name="attachedTo">Attach the note to the item's history, collection or rating entry instead of the item itself.</param>
	/// <param name="historyId">The history entry ID, when attaching to history.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktNote> CreateNoteAsync(TraktTarget target, string notes, TraktPrivacy? privacy = null, bool? spoiler = null, TraktNoteAttachmentType? attachedTo = null, long? historyId = null, CancellationToken cancellationToken = default) {
		if (target == null) {
			throw new ArgumentNullException(nameof(target));
		}

		if (target.Key == "list") {
			throw new ArgumentException("Notes cannot be added to lists.", nameof(target));
		}

		var body = Body(notes, privacy, spoiler);
		body[target.Key] = new { ids = new { trakt = target.TraktId } };
		if (attachedTo.HasValue) {
			body["attached_to"] = new Dictionary<string, object?> { ["type"] = attachedTo.Value, ["id"] = historyId };
		}

		return Http.SendAsync<TraktNote>(TraktRequest.Post(Required, "notes").WithBody(body), cancellationToken);
	}

	/// <summary>Gets a note.</summary>
	/// <param name="id">The note ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktNote> GetNoteAsync(long id, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktNote>(TraktRequest.Get(Required, "notes/{0}", id), cancellationToken);

	/// <summary>Changes a note.</summary>
	/// <param name="id">The note ID.</param>
	/// <param name="notes">The new text.</param>
	/// <param name="privacy">Who can see the note.</param>
	/// <param name="spoiler">Whether the note contains spoilers.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktNote> UpdateNoteAsync(long id, string notes, TraktPrivacy? privacy = null, bool? spoiler = null, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktNote>(TraktRequest.Put(Required, "notes/{0}", id).WithBody(Body(notes, privacy, spoiler)), cancellationToken);

	/// <summary>Deletes a note.</summary>
	/// <param name="id">The note ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task DeleteNoteAsync(long id, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Delete(Required, "notes/{0}", id), cancellationToken);

	/// <summary>Gets what a note is about.</summary>
	/// <param name="id">The note ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktNoteItem> GetItemAsync(long id, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktNoteItem>(TraktRequest.Get(Required, "notes/{0}/item", id), cancellationToken);

	private static Dictionary<string, object?> Body(string notes, TraktPrivacy? privacy, bool? spoiler) {
		if (string.IsNullOrWhiteSpace(notes)) {
			throw new ArgumentException("Note text is required.", nameof(notes));
		}

		return new Dictionary<string, object?> { ["notes"] = notes, ["privacy"] = privacy, ["spoiler"] = spoiler };
	}

}
