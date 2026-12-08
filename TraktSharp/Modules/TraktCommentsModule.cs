using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>
///     Comments, replies, likes and reactions. Comments must be at least five words long. Reviews are comments of 200
///     words or more.
/// </summary>
public sealed class TraktCommentsModule : TraktModule {

	internal TraktCommentsModule(TraktClient client) : base(client) { }

	/// <summary>Posts a comment on a movie, show, season, episode or list. Requires OAuth.</summary>
	/// <param name="target">What the comment is about, for example <c>TraktTarget.Movie(1)</c>.</param>
	/// <param name="comment">The text, at least five words.</param>
	/// <param name="spoiler">Whether the comment contains spoilers.</param>
	/// <param name="gif">An optional GIF.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktComment> PostCommentAsync(TraktTarget target, string comment, bool spoiler = false, TraktCommentGif? gif = null, CancellationToken cancellationToken = default) {
		if (target == null) {
			throw new ArgumentNullException(nameof(target));
		}

		var body = Body(comment, spoiler, gif);
		body[target.Key] = new { ids = new { trakt = target.TraktId } };
		return Http.SendAsync<TraktComment>(TraktRequest.Post(Required, "comments").WithBody(body), cancellationToken);
	}

	/// <summary>Gets a comment.</summary>
	/// <param name="id">The comment ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktComment> GetCommentAsync(long id, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktComment>(TraktRequest.Get(None, "comments/{0}", id), cancellationToken);

	/// <summary>Edits one of the signed-in user's comments. Requires OAuth.</summary>
	/// <param name="id">The comment ID.</param>
	/// <param name="comment">The new text, at least five words.</param>
	/// <param name="spoiler">Whether the comment contains spoilers.</param>
	/// <param name="gif">An optional GIF.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktComment> UpdateCommentAsync(long id, string comment, bool spoiler = false, TraktCommentGif? gif = null, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktComment>(TraktRequest.Put(Required, "comments/{0}", id).WithBody(Body(comment, spoiler, gif)), cancellationToken);

	/// <summary>Deletes one of the signed-in user's comments. Comments with replies cannot be deleted. Requires OAuth.</summary>
	/// <param name="id">The comment ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task DeleteCommentAsync(long id, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Delete(Required, "comments/{0}", id), cancellationToken);

	/// <summary>Gets the replies to a comment.</summary>
	/// <param name="id">The comment ID.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktComment>> GetRepliesAsync(long id, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktComment>(TraktRequest.Get(Optional, "comments/{0}/replies", id).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Replies to a comment. Requires OAuth.</summary>
	/// <param name="id">The comment ID.</param>
	/// <param name="comment">The text, at least five words.</param>
	/// <param name="spoiler">Whether the reply contains spoilers.</param>
	/// <param name="gif">An optional GIF.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktComment> ReplyAsync(long id, string comment, bool spoiler = false, TraktCommentGif? gif = null, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktComment>(TraktRequest.Post(Required, "comments/{0}/replies", id).WithBody(Body(comment, spoiler, gif)), cancellationToken);

	/// <summary>Gets the movie, show, season, episode or list a comment is about.</summary>
	/// <param name="id">The comment ID.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktCommentItem> GetItemAsync(long id, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktCommentItem>(TraktRequest.Get(None, "comments/{0}/item", id).Extended(extended), cancellationToken);

	/// <summary>Gets the users who liked a comment.</summary>
	/// <param name="id">The comment ID.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktLike>> GetLikesAsync(long id, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktLike>(TraktRequest.Get(None, "comments/{0}/likes", id).Page(page, limit), cancellationToken);

	/// <summary>Likes a comment. Requires OAuth.</summary>
	/// <param name="id">The comment ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task LikeAsync(long id, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Post(Required, "comments/{0}/like", id), cancellationToken);

	/// <summary>Removes the signed-in user's like from a comment. Requires OAuth.</summary>
	/// <param name="id">The comment ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task UnlikeAsync(long id, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Delete(Required, "comments/{0}/like", id), cancellationToken);

	/// <summary>Gets counts of the reactions to a comment.</summary>
	/// <param name="id">The comment ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktReactionSummary> GetReactionSummaryAsync(long id, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktReactionSummary>(TraktRequest.Get(None, "comments/{0}/reactions/summary", id), cancellationToken);

	/// <summary>Gets the reactions to a comment.</summary>
	/// <param name="id">The comment ID.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktReaction>> GetReactionsAsync(long id, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktReaction>(TraktRequest.Get(None, "comments/{0}/reactions", id).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Adds the signed-in user's reaction to a comment, replacing any earlier one. Requires OAuth.</summary>
	/// <param name="id">The comment ID.</param>
	/// <param name="reaction">The reaction.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task AddReactionAsync(long id, TraktReactionType reaction, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Post(Required, "comments/{0}/reactions/{1}", id, reaction), cancellationToken);

	/// <summary>Removes the signed-in user's reaction from a comment. Requires OAuth.</summary>
	/// <param name="id">The comment ID.</param>
	/// <param name="reaction">The reaction to remove.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task RemoveReactionAsync(long id, TraktReactionType reaction, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Delete(Required, "comments/{0}/reactions/{1}", id, reaction), cancellationToken);

	/// <summary>Reports a comment to moderators. Requires OAuth.</summary>
	/// <param name="id">The comment ID.</param>
	/// <param name="reason">The problem.</param>
	/// <param name="message">More detail.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task ReportAsync(long id, TraktReportReason reason, string? message = null, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Post(Required, "comments/{0}/report", id).WithBody(new TraktReport { Reason = reason, Message = message }), cancellationToken);

	/// <summary>Gets the comments with the most likes and replies in the last few weeks.</summary>
	/// <param name="commentType">All comments, reviews or shouts.</param>
	/// <param name="type">What the comments are about.</param>
	/// <param name="includeReplies">Include replies.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktCommentItem>> GetTrendingAsync(TraktCommentType commentType = TraktCommentType.All, TraktCommentableType type = TraktCommentableType.All, bool? includeReplies = null, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Feed("trending", commentType, type, includeReplies, extended, page, limit, cancellationToken);

	/// <summary>Gets the most recently written comments.</summary>
	/// <param name="commentType">All comments, reviews or shouts.</param>
	/// <param name="type">What the comments are about.</param>
	/// <param name="includeReplies">Include replies.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktCommentItem>> GetRecentAsync(TraktCommentType commentType = TraktCommentType.All, TraktCommentableType type = TraktCommentableType.All, bool? includeReplies = null, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Feed("recent", commentType, type, includeReplies, extended, page, limit, cancellationToken);

	/// <summary>Gets the most recently updated comments.</summary>
	/// <param name="commentType">All comments, reviews or shouts.</param>
	/// <param name="type">What the comments are about.</param>
	/// <param name="includeReplies">Include replies.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktCommentItem>> GetUpdatesAsync(TraktCommentType commentType = TraktCommentType.All, TraktCommentableType type = TraktCommentableType.All, bool? includeReplies = null, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Feed("updates", commentType, type, includeReplies, extended, page, limit, cancellationToken);

	private Task<TraktPagedList<TraktCommentItem>> Feed(string feed, TraktCommentType commentType, TraktCommentableType type, bool? includeReplies, TraktExtended extended, int? page, int? limit, CancellationToken cancellationToken) =>
		Http.SendPagedAsync<TraktCommentItem>(TraktRequest.Get(None, "comments/" + feed + "/{0}/{1}", commentType, type).Param("include_replies", includeReplies).Extended(extended).Page(page, limit), cancellationToken);

	private static Dictionary<string, object?> Body(string comment, bool spoiler, TraktCommentGif? gif) {
		if (string.IsNullOrWhiteSpace(comment)) {
			throw new ArgumentException("A comment is required.", nameof(comment));
		}

		return new Dictionary<string, object?> { ["comment"] = comment, ["spoiler"] = spoiler, ["gif"] = gif };
	}

}
