using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;
using TraktSharp.Serialization;

namespace TraktSharp.Modules;

/// <summary>
///     Users: profiles, settings, social connections, history, ratings, watchlists, favorites, lists, smart lists and
///     hidden items. Methods that take a user <c>id</c> accept <c>me</c> for the signed-in user. Private profiles need
///     OAuth as a user who is allowed to see them.
/// </summary>
public sealed class TraktUsersModule : TraktModule {

	internal TraktUsersModule(TraktClient client) : base(client) { }

	#region Signed-in user

	/// <summary>Gets the signed-in user's settings. Requires OAuth.</summary>
	/// <param name="includeBrowsing">Include browsing preferences.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktUserSettings> GetSettingsAsync(bool includeBrowsing = false, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktUserSettings>(TraktRequest.Get(Required, "users/settings").Param("extended", includeBrowsing ? "browsing" : null), cancellationToken);

	/// <summary>Changes the signed-in user's settings. Requires OAuth.</summary>
	/// <param name="settings">The values to change.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task UpdateSettingsAsync(TraktUserSettingsUpdate settings, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Put(Required, "users/settings").WithBody(settings ?? throw new ArgumentNullException(nameof(settings))), cancellationToken);

	/// <summary>Sets the signed-in user's avatar (VIP). Requires OAuth.</summary>
	/// <param name="avatar">The image, as a base64 data URI.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task SetAvatarAsync(string avatar, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Put(Required, "users/avatar").WithBody(new { user = new { avatar } }), cancellationToken);

	/// <summary>Removes the signed-in user's avatar. Requires OAuth.</summary>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task RemoveAvatarAsync(CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Delete(Required, "users/avatar"), cancellationToken);

	/// <summary>Sets the signed-in user's profile cover image from a movie, show or episode (VIP). Requires OAuth.</summary>
	/// <param name="type">The kind of item.</param>
	/// <param name="traktId">The item's Trakt ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task SetCoverAsync(TraktCoverType type, long traktId, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Put(Required, "users/set_cover").WithBody(new Dictionary<string, object?> { ["cover_type"] = type, ["cover_id"] = traktId }), cancellationToken);

	/// <summary>Gets the comments the signed-in user reacted to. Requires OAuth.</summary>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktLikedItem>> GetReactedCommentsAsync(TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktLikedItem>(TraktRequest.Get(Required, "users/reactions/comments").Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets the comments the signed-in user liked. Requires OAuth.</summary>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktLikedItem>> GetLikedCommentsAsync(TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktLikedItem>(TraktRequest.Get(Required, "users/likes/comments").Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets the lists the signed-in user liked. Requires OAuth.</summary>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktLikedItem>> GetLikedListsAsync(TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktLikedItem>(TraktRequest.Get(Required, "users/likes/lists").Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets the users the signed-in user has blocked. Requires OAuth.</summary>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktUserRelation>> GetBlockedUsersAsync(CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktUserRelation>(TraktRequest.Get(Required, "users/blocked"), cancellationToken);

	/// <summary>Gets requests from users who want to follow the signed-in user. Requires OAuth.</summary>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktFollowRequest>> GetFollowRequestsAsync(TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktFollowRequest>(TraktRequest.Get(Required, "users/requests").Extended(extended), cancellationToken);

	/// <summary>Gets the signed-in user's own pending requests to follow private users. Requires OAuth.</summary>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktFollowRequest>> GetPendingFollowingAsync(TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktFollowRequest>(TraktRequest.Get(Required, "users/requests/following").Extended(extended), cancellationToken);

	/// <summary>Approves a follow request. Requires OAuth.</summary>
	/// <param name="requestId">The request ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktUserRelation> ApproveFollowRequestAsync(long requestId, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktUserRelation>(TraktRequest.Post(Required, "users/requests/{0}", requestId), cancellationToken);

	/// <summary>Denies a follow request. Requires OAuth.</summary>
	/// <param name="requestId">The request ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task DenyFollowRequestAsync(long requestId, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Delete(Required, "users/requests/{0}", requestId), cancellationToken);

	/// <summary>Gets items the signed-in user has hidden from a section. Requires OAuth.</summary>
	/// <param name="section">The section.</param>
	/// <param name="type">Only <c>movie</c>, <c>show</c>, <c>season</c> or <c>user</c> items. All when null.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktHiddenItem>> GetHiddenItemsAsync(TraktHiddenSection section, string? type = null, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktHiddenItem>(TraktRequest.Get(Required, "users/hidden/{0}", section).Param("type", type).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Hides items from a section. Requires OAuth.</summary>
	/// <param name="section">The section.</param>
	/// <param name="items">Movies, shows and seasons, or users for <see cref="TraktHiddenSection.Comments" />.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktSyncResult> AddHiddenItemsAsync(TraktHiddenSection section, TraktSyncItems items, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktSyncResult>(TraktRequest.Post(Required, "users/hidden/{0}", section).WithBody(items ?? throw new ArgumentNullException(nameof(items))), cancellationToken);

	/// <summary>Unhides items in a section. Requires OAuth.</summary>
	/// <param name="section">The section.</param>
	/// <param name="items">The items.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktSyncResult> RemoveHiddenItemsAsync(TraktHiddenSection section, TraktSyncItems items, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktSyncResult>(TraktRequest.Post(Required, "users/hidden/{0}/remove", section).WithBody(items ?? throw new ArgumentNullException(nameof(items))), cancellationToken);

	/// <summary>Gets the signed-in user's saved filters (VIP). Requires OAuth.</summary>
	/// <param name="section">The section.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <remarks>Trakt has retired saved filters: the API now answers <c>410 Gone</c> with the error <c>saved_filters_retired</c>.</remarks>
	[Obsolete("Trakt has retired saved filters; the API answers 410 Gone (saved_filters_retired). Use smart lists instead.")]
	public Task<TraktPagedList<TraktSavedFilter>> GetSavedFiltersAsync(TraktFilterSection section, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktSavedFilter>(TraktRequest.Get(Required, "users/saved_filters/{0}", section).Page(page, limit), cancellationToken);

	#endregion

	#region Profile and social

	/// <summary>Gets a user's profile.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="extended">Use <see cref="TraktExtended.Full" /> for more details, or <see cref="TraktExtended.Vip" /> for VIP details.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktUser> GetProfileAsync(string id, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktUser>(TraktRequest.Get(Optional, "users/{0}", id).Extended(extended), cancellationToken);

	/// <summary>Gets a user's statistics.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktUserStats> GetStatsAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktUserStats>(TraktRequest.Get(Optional, "users/{0}/stats", id), cancellationToken);

	/// <summary>Gets what a user is watching right now, or null when nothing.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktWatching?> GetWatchingAsync(string id, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendOptionalAsync<TraktWatching>(TraktRequest.Get(Optional, "users/{0}/watching", id).Extended(extended), cancellationToken);

	/// <summary>Gets recent plays by the people a user is connected to.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="type">Friends, followers or people the user follows.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <remarks>Limited Access: Trakt only serves this to Premium or specially approved API apps. Other apps get a <see cref="TraktSharp.Exceptions.TraktForbiddenException" />.</remarks>
	public Task<TraktPagedList<TraktSocialActivity>> GetSocialActivityAsync(string id, TraktSocialType type = TraktSocialType.Following, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktSocialActivity>(TraktRequest.Get(Optional, "users/{0}/{1}/activities", id, type).Extended(extended).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Gets a user's followers.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktUserRelation>> GetFollowersAsync(string id, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktUserRelation>(TraktRequest.Get(Optional, "users/{0}/followers", id).Extended(extended), cancellationToken);

	/// <summary>Gets the users a user follows.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktUserRelation>> GetFollowingAsync(string id, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktUserRelation>(TraktRequest.Get(Optional, "users/{0}/following", id).Extended(extended), cancellationToken);

	/// <summary>Gets a user's friends (people who follow each other).</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktUserRelation>> GetFriendsAsync(string id, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktUserRelation>(TraktRequest.Get(Optional, "users/{0}/friends", id).Extended(extended), cancellationToken);

	/// <summary>Follows a user. For a private user this sends a request; <c>ApprovedAt</c> stays null until they approve. Requires OAuth.</summary>
	/// <param name="id">The user's slug.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktUserRelation> FollowAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktUserRelation>(TraktRequest.Post(Required, "users/{0}/follow", id), cancellationToken);

	/// <summary>Unfollows a user. Requires OAuth.</summary>
	/// <param name="id">The user's slug.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task UnfollowAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Delete(Required, "users/{0}/follow", id), cancellationToken);

	/// <summary>Blocks a user. Requires OAuth.</summary>
	/// <param name="id">The user's slug.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task BlockAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Post(Required, "users/{0}/block", id), cancellationToken);

	/// <summary>Unblocks a user. Requires OAuth.</summary>
	/// <param name="id">The user's slug.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task UnblockAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Delete(Required, "users/{0}/block", id), cancellationToken);

	/// <summary>Reports a user to moderators. Requires OAuth.</summary>
	/// <param name="id">The user's slug.</param>
	/// <param name="reason"><see cref="TraktReportReason.Spam" />, <see cref="TraktReportReason.Adult" />, <see cref="TraktReportReason.Language" /> or <see cref="TraktReportReason.Other" />.</param>
	/// <param name="message">More detail.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task ReportAsync(string id, TraktReportReason reason, string? message = null, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Post(Required, "users/{0}/report", id).WithBody(new TraktReport { Reason = reason, Message = message }), cancellationToken);

	/// <summary>Gets a user's comments.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="commentType">All comments, reviews or shouts.</param>
	/// <param name="type">What the comments are about.</param>
	/// <param name="includeReplies"><c>true</c>, <c>false</c> or <c>only</c>.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktCommentItem>> GetCommentsAsync(string id, TraktCommentType commentType = TraktCommentType.All, TraktCommentableType type = TraktCommentableType.All, string? includeReplies = null, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktCommentItem>(TraktRequest.Get(Optional, "users/{0}/comments/{1}/{2}", id, commentType, type).Param("include_replies", includeReplies).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets the comments or lists a user liked.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="lists">Lists when true, comments when false.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktLikedItem>> GetLikesAsync(string id, bool lists = false, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktLikedItem>(TraktRequest.Get(Optional, "users/{0}/likes/{1}", id, lists ? "lists" : "comments").Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets a user's notes (VIP).</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="type"><c>all</c>, <c>movies</c>, <c>shows</c>, <c>seasons</c>, <c>episodes</c>, <c>people</c>, <c>history</c>, <c>collection</c> or <c>ratings</c>.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktUserNote>> GetNotesAsync(string id, string type = "all", TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktUserNote>(TraktRequest.Get(Optional, "users/{0}/notes/{1}", id, type).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets a user's year-in-review persona.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="year">The year, 2026 or later. Personas are not available for earlier years.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <exception cref="ArgumentOutOfRangeException"><paramref name="year" /> is before 2026.</exception>
	public Task<TraktYearInReviewPersona> GetYearInReviewPersonaAsync(string id, int year, CancellationToken cancellationToken = default) =>
		year < 2026 ? throw new ArgumentOutOfRangeException(nameof(year), year, "Year-in-review personas start in 2026.") : Http.SendAsync<TraktYearInReviewPersona>(TraktRequest.Get(Optional, "users/{0}/yir/{1}/persona", id, year), cancellationToken);

	#endregion

	#region Library

	/// <summary>Gets a user's collection.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="type">Movies or shows.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktCollectionItem>> GetCollectionAsync(string id, TraktMediaKind type, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktCollectionItem>(TraktRequest.Get(Optional, "users/{0}/collection/{1}", id, type).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets every movie or show a user has watched, with play counts.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="type">Movies or shows.</param>
	/// <param name="extended">Extra information. Add <see cref="TraktExtended.NoSeasons" /> to leave out seasons.</param>
	/// <param name="includeHidden">Include shows hidden from progress.</param>
	/// <param name="includeSpecials">Include specials.</param>
	/// <param name="countSpecials">Count specials in totals.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktWatchedItem>> GetWatchedAsync(string id, TraktMediaKind type, TraktExtended extended = TraktExtended.None, bool? includeHidden = null, bool? includeSpecials = null, bool? countSpecials = null, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktWatchedItem>(TraktRequest.Get(Optional, "users/{0}/watched/{1}", id, type).Extended(extended).Param("hidden", includeHidden).Param("specials", includeSpecials).Param("count_specials", countSpecials), cancellationToken);

	/// <summary>Gets a compact map of watched movies: Trakt ID to the times it was watched.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public async Task<IReadOnlyDictionary<string, IReadOnlyList<DateTimeOffset>>> GetWatchedMoviesMinimalAsync(string id, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		await Http.SendOptionalAsync<Dictionary<string, IReadOnlyList<DateTimeOffset>>>(TraktRequest.Get(Optional, "users/{0}/watched/movies", id).Param("extended", "min").Page(page, limit), cancellationToken).ConfigureAwait(false)
		?? new Dictionary<string, IReadOnlyList<DateTimeOffset>>();

	/// <summary>Gets a compact map of watched episodes: show Trakt ID, then season, then episode, to the times it was watched.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="includeSpecials">Include specials.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public async Task<IReadOnlyDictionary<string, IReadOnlyDictionary<string, IReadOnlyDictionary<string, IReadOnlyList<DateTimeOffset>>>>> GetWatchedShowsMinimalAsync(string id, bool? includeSpecials = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		await Http.SendOptionalAsync<Dictionary<string, IReadOnlyDictionary<string, IReadOnlyDictionary<string, IReadOnlyList<DateTimeOffset>>>>>(TraktRequest.Get(Optional, "users/{0}/watched/shows", id).Param("extended", "min").Param("specials", includeSpecials).Page(page, limit), cancellationToken).ConfigureAwait(false)
		?? new Dictionary<string, IReadOnlyDictionary<string, IReadOnlyDictionary<string, IReadOnlyList<DateTimeOffset>>>>();

	/// <summary>Gets a user's watch history, most recent first.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="type">Only this kind of item. Everything when null.</param>
	/// <param name="itemId">Only plays of this item (Trakt ID), with <paramref name="type" />.</param>
	/// <param name="startAt">Only plays at or after this time.</param>
	/// <param name="endAt">Only plays at or before this time.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktHistoryItem>> GetHistoryAsync(string id, TraktSyncType? type = null, long? itemId = null, DateTimeOffset? startAt = null, DateTimeOffset? endAt = null, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) {
		if (itemId.HasValue && type is null or TraktSyncType.All) {
			throw new ArgumentException("Pass a type with an item ID.", nameof(type));
		}

		var request = type is null or TraktSyncType.All ? TraktRequest.Get(Optional, "users/{0}/history", id)
			: itemId.HasValue ? TraktRequest.Get(Optional, "users/{0}/history/{1}/{2}", id, type.Value, itemId.Value)
			: TraktRequest.Get(Optional, "users/{0}/history/{1}", id, type.Value);
		return Http.SendPagedAsync<TraktHistoryItem>(request.Param("start_at", TraktSyncModule.Iso(startAt)).Param("end_at", TraktSyncModule.Iso(endAt)).Extended(extended).Filters(filters).Page(page, limit), cancellationToken);
	}

	/// <summary>Gets a user's ratings.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="type">Which kind of item.</param>
	/// <param name="ratings">Only these ratings (1 to 10). All when empty.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktRatingItem>> GetRatingsAsync(string id, TraktSyncType type = TraktSyncType.All, IEnumerable<int>? ratings = null, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) {
		var filter = ratings == null ? string.Empty : string.Join(",", ratings);
		var request = filter.Length == 0 ? TraktRequest.Get(Optional, "users/{0}/ratings/{1}", id, type) : TraktRequest.Get(Optional, "users/{0}/ratings/{1}/{2}", id, type, filter);
		return Http.SendPagedAsync<TraktRatingItem>(request.Extended(extended).Page(page, limit), cancellationToken);
	}

	/// <summary>Gets a user's watchlist.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="type">Which kind of item.</param>
	/// <param name="sortBy">Sort field, for example <see cref="TraktListSortBy.Rank" />.</param>
	/// <param name="sortHow">Sort direction.</param>
	/// <param name="hide">Leave out items, for example <c>unreleased</c>, <c>collected</c> or <c>rated</c>.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktListItem>> GetWatchlistAsync(string id, TraktSyncType type = TraktSyncType.All, string sortBy = TraktListSortBy.Rank, TraktSortDirection sortHow = TraktSortDirection.Asc, string? hide = null, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktListItem>(TraktRequest.Get(Optional, "users/{0}/watchlist/{1}/{2}/{3}", id, type, sortBy, sortHow).Param("hide", hide).Extended(extended).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Gets comments on a user's watchlist.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="sort">Sort order.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktComment>> GetWatchlistCommentsAsync(string id, TraktCommentSort sort = TraktCommentSort.Newest, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktComment>(TraktRequest.Get(Optional, "users/{0}/watchlist/comments/{1}", id, sort).Page(page, limit), cancellationToken);

	/// <summary>Gets a user's favorites.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="type">Which kind of item.</param>
	/// <param name="sortBy">Sort field.</param>
	/// <param name="sortHow">Sort direction.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktListItem>> GetFavoritesAsync(string id, TraktSyncType type = TraktSyncType.All, string sortBy = TraktListSortBy.Rank, TraktSortDirection sortHow = TraktSortDirection.Asc, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktListItem>(TraktRequest.Get(Optional, "users/{0}/favorites/{1}/{2}/{3}", id, type, sortBy, sortHow).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets comments on a user's favorites.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="sort">Sort order.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktComment>> GetFavoritesCommentsAsync(string id, TraktCommentSort sort = TraktCommentSort.Newest, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktComment>(TraktRequest.Get(Optional, "users/{0}/favorites/comments/{1}", id, sort).Page(page, limit), cancellationToken);

	#endregion

	#region Lists

	/// <summary>Gets a user's personal lists.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="sortBy">Sort field.</param>
	/// <param name="sortHow">Sort direction.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktList>> GetListsAsync(string id, string? sortBy = null, TraktSortDirection? sortHow = null, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktList>(TraktRequest.Get(Optional, "users/{0}/lists", id).Param("sort_by", sortBy).Param("sort_how", sortHow).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets lists the user collaborates on.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktList>> GetCollaborationsAsync(string id, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktList>(TraktRequest.Get(Optional, "users/{0}/lists/collaborations", id).Extended(extended), cancellationToken);

	/// <summary>Creates a personal list. Requires OAuth.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="name">The name.</param>
	/// <param name="description">The description.</param>
	/// <param name="privacy">Who can see the list.</param>
	/// <param name="displayNumbers">Show item numbers.</param>
	/// <param name="allowComments">Allow comments.</param>
	/// <param name="sortBy">Default sort field.</param>
	/// <param name="sortHow">Default sort direction.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktList> CreateListAsync(string id, string name, string? description = null, TraktPrivacy? privacy = null, bool? displayNumbers = null, bool? allowComments = null, string? sortBy = null, TraktSortDirection? sortHow = null, CancellationToken cancellationToken = default) {
		if (string.IsNullOrWhiteSpace(name)) {
			throw new ArgumentException("A list name is required.", nameof(name));
		}

		return Http.SendAsync<TraktList>(TraktRequest.Post(Required, "users/{0}/lists", id).WithBody(ListBody(name, description, privacy, displayNumbers, allowComments, sortBy, sortHow)), cancellationToken);
	}

	/// <summary>Reorders a user's lists. Requires OAuth.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="listIds">Every list's Trakt ID, in the new order.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktReorderResult> ReorderListsAsync(string id, IEnumerable<long> listIds, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktReorderResult>(TraktRequest.Post(Required, "users/{0}/lists/reorder", id).WithBody(new { rank = listIds }), cancellationToken);

	/// <summary>Gets one of a user's lists.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="listId">The list's Trakt ID or slug.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktList> GetListAsync(string id, string listId, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktList>(TraktRequest.Get(Optional, "users/{0}/lists/{1}", id, listId), cancellationToken);

	/// <summary>Changes a list. Leave a value null to keep it. Requires OAuth.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="listId">The list's Trakt ID or slug.</param>
	/// <param name="name">The name.</param>
	/// <param name="description">The description.</param>
	/// <param name="privacy">Who can see the list.</param>
	/// <param name="displayNumbers">Show item numbers.</param>
	/// <param name="allowComments">Allow comments.</param>
	/// <param name="sortBy">Default sort field.</param>
	/// <param name="sortHow">Default sort direction.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public async Task<TraktList?> UpdateListAsync(string id, string listId, string? name = null, string? description = null, TraktPrivacy? privacy = null, bool? displayNumbers = null, bool? allowComments = null, string? sortBy = null, TraktSortDirection? sortHow = null, CancellationToken cancellationToken = default) {
		var result = await Http.SendAsync<JsonElement?>(TraktRequest.Put(Required, "users/{0}/lists/{1}", id, listId).WithBody(ListBody(name, description, privacy, displayNumbers, allowComments, sortBy, sortHow)), cancellationToken).ConfigureAwait(false);
		if (result is not { } element) {
			return null;
		}

		// The API has returned both a list and an array holding the list.
		if (element.ValueKind == JsonValueKind.Array) {
			return element.GetArrayLength() == 0 ? null : element[0].Deserialize<TraktList>(TraktJson.Options);
		}

		return element.ValueKind == JsonValueKind.Object ? element.Deserialize<TraktList>(TraktJson.Options) : null;
	}

	/// <summary>Deletes a list. Requires OAuth.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="listId">The list's Trakt ID or slug.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task DeleteListAsync(string id, string listId, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Delete(Required, "users/{0}/lists/{1}", id, listId), cancellationToken);

	/// <summary>Gets the items on a user's list.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="listId">The list's Trakt ID or slug.</param>
	/// <param name="types">Which kinds of item to include.</param>
	/// <param name="sortBy">Sort field. The list's default when null.</param>
	/// <param name="sortHow">Sort direction. The list's default when null.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktListItem>> GetListItemsAsync(string id, string listId, TraktItemTypes types = TraktItemTypes.All, string? sortBy = null, TraktSortDirection? sortHow = null, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktListItem>(TraktRequest.Get(Optional, "users/{0}/lists/{1}/items/{2}", id, listId, types).Param("sort_by", sortBy).Param("sort_how", sortHow).Extended(extended).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Adds items to a list. Requires OAuth.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="listId">The list's Trakt ID or slug.</param>
	/// <param name="items">Movies, shows, seasons, episodes and people.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktSyncResult> AddListItemsAsync(string id, string listId, TraktSyncItems items, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktSyncResult>(TraktRequest.Post(Required, "users/{0}/lists/{1}/items", id, listId).WithBody(items ?? throw new ArgumentNullException(nameof(items))), cancellationToken);

	/// <summary>Removes items from a list. Requires OAuth.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="listId">The list's Trakt ID or slug.</param>
	/// <param name="items">The items.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktSyncResult> RemoveListItemsAsync(string id, string listId, TraktSyncItems items, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktSyncResult>(TraktRequest.Post(Required, "users/{0}/lists/{1}/items/remove", id, listId).WithBody(items ?? throw new ArgumentNullException(nameof(items))), cancellationToken);

	/// <summary>Reorders a list's items. Requires OAuth.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="listId">The list's Trakt ID or slug.</param>
	/// <param name="listItemIds">Every list item ID, in the new order.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktReorderResult> ReorderListItemsAsync(string id, string listId, IEnumerable<long> listItemIds, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktReorderResult>(TraktRequest.Post(Required, "users/{0}/lists/{1}/items/reorder", id, listId).WithBody(new { rank = listItemIds }), cancellationToken);

	/// <summary>Changes a list item's note or position. Requires OAuth.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="listId">The list's Trakt ID or slug.</param>
	/// <param name="listItemId">The list item ID.</param>
	/// <param name="notes">The note (VIP).</param>
	/// <param name="rank">The new position.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task UpdateListItemAsync(string id, string listId, long listItemId, string? notes = null, int? rank = null, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Put(Required, "users/{0}/lists/{1}/items/{2}", id, listId, listItemId).WithBody(new Dictionary<string, object?> { ["notes"] = notes, ["rank"] = rank }), cancellationToken);

	/// <summary>Gets comments on a user's list.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="listId">The list's Trakt ID or slug.</param>
	/// <param name="sort">Sort order.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktComment>> GetListCommentsAsync(string id, string listId, TraktCommentSort sort = TraktCommentSort.Newest, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktComment>(TraktRequest.Get(Optional, "users/{0}/lists/{1}/comments/{2}", id, listId, sort).Page(page, limit), cancellationToken);

	/// <summary>Gets the users who liked a list.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="listId">The list's Trakt ID or slug.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktLike>> GetListLikesAsync(string id, string listId, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktLike>(TraktRequest.Get(Optional, "users/{0}/lists/{1}/likes", id, listId).Page(page, limit), cancellationToken);

	/// <summary>Likes a list. Requires OAuth.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="listId">The list's Trakt ID or slug.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task LikeListAsync(string id, string listId, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Post(Required, "users/{0}/lists/{1}/like", id, listId), cancellationToken);

	/// <summary>Removes the signed-in user's like from a list. Requires OAuth.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="listId">The list's Trakt ID or slug.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task UnlikeListAsync(string id, string listId, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Delete(Required, "users/{0}/lists/{1}/like", id, listId), cancellationToken);

	/// <summary>Reports a list to moderators. Requires OAuth.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="listId">The list's Trakt ID or slug.</param>
	/// <param name="reason">The problem.</param>
	/// <param name="message">More detail.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task ReportListAsync(string id, string listId, TraktReportReason reason, string? message = null, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Post(Required, "users/{0}/lists/{1}/report", id, listId).WithBody(new TraktReport { Reason = reason, Message = message }), cancellationToken);

	#endregion

	#region Smart lists

	/// <summary>Gets a user's smart lists.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktSmartList>> GetSmartListsAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktSmartList>(TraktRequest.Get(Optional, "users/{0}/smart-lists", id), cancellationToken);

	/// <summary>Creates a smart list (VIP). Requires OAuth.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="definition">The name, source, media type, filters and privacy. Name, source and media type are required.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktSmartListCreated> CreateSmartListAsync(string id, TraktSmartListDefinition definition, CancellationToken cancellationToken = default) {
		if (definition == null || string.IsNullOrWhiteSpace(definition.Name) || string.IsNullOrWhiteSpace(definition.Source) || string.IsNullOrWhiteSpace(definition.MediaType)) {
			throw new ArgumentException("A smart list needs a name, source and media type.", nameof(definition));
		}

		return Http.SendAsync<TraktSmartListCreated>(TraktRequest.Post(Required, "users/{0}/smart-lists", id).WithBody(definition), cancellationToken);
	}

	/// <summary>Gets one of a user's smart lists.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="listId">The smart list's Trakt ID or slug.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktSmartList> GetSmartListAsync(string id, string listId, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktSmartList>(TraktRequest.Get(Optional, "users/{0}/smart-lists/{1}", id, listId), cancellationToken);

	/// <summary>Changes a smart list. Leave a value null to keep it. Requires OAuth.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="listId">The smart list's Trakt ID or slug.</param>
	/// <param name="definition">The values to change.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktSmartList> UpdateSmartListAsync(string id, string listId, TraktSmartListDefinition definition, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktSmartList>(TraktRequest.Put(Required, "users/{0}/smart-lists/{1}", id, listId).WithBody(definition ?? throw new ArgumentNullException(nameof(definition))), cancellationToken);

	/// <summary>Deletes a smart list. Requires OAuth.</summary>
	/// <param name="id">The user's slug, or <c>me</c> for the signed-in user.</param>
	/// <param name="listId">The smart list's Trakt ID or slug.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task DeleteSmartListAsync(string id, string listId, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Delete(Required, "users/{0}/smart-lists/{1}", id, listId), cancellationToken);

	#endregion

	private static Dictionary<string, object?> ListBody(string? name, string? description, TraktPrivacy? privacy, bool? displayNumbers, bool? allowComments, string? sortBy, TraktSortDirection? sortHow) => new() {
		["name"] = name,
		["description"] = description,
		["privacy"] = privacy,
		["display_numbers"] = displayNumbers,
		["allow_comments"] = allowComments,
		["sort_by"] = sortBy,
		["sort_how"] = sortHow
	};

}
