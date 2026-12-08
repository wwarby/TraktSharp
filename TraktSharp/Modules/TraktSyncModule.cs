using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>
///     Sync the signed-in user's history, progress, playback, collection, ratings, watchlist and favorites. All methods
///     require OAuth. Call <see cref="GetLastActivitiesAsync" /> first and fetch only what changed.
/// </summary>
public sealed class TraktSyncModule : TraktModule {

	internal TraktSyncModule(TraktClient client) : base(client) { }

	/// <summary>Gets when each kind of user data last changed.</summary>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktLastActivities> GetLastActivitiesAsync(CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktLastActivities>(TraktRequest.Get(Required, "sync/last_activities"), cancellationToken);

	#region Playback and progress

	/// <summary>Gets paused playback progress, most recent first. Without paging, every item is returned.</summary>
	/// <param name="type">Movies or episodes. Both when null.</param>
	/// <param name="startAt">Only items paused at or after this time.</param>
	/// <param name="endAt">Only items paused at or before this time.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktPlaybackItem>> GetPlaybackAsync(TraktSyncType? type = null, DateTimeOffset? startAt = null, DateTimeOffset? endAt = null, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) {
		var request = type is null or TraktSyncType.All ? TraktRequest.Get(Required, "sync/playback") : TraktRequest.Get(Required, "sync/playback/{0}", type.Value);
		return Http.SendPagedAsync<TraktPlaybackItem>(request.Param("start_at", Iso(startAt)).Param("end_at", Iso(endAt)).Extended(extended).Page(page, limit), cancellationToken);
	}

	/// <summary>Removes a paused playback item.</summary>
	/// <param name="id">The playback ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task RemovePlaybackAsync(long id, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Delete(Required, "sync/playback/{0}", id), cancellationToken);

	/// <summary>Gets the shows the user is watching, with the next episode to watch.</summary>
	/// <param name="sortBy">Sort field.</param>
	/// <param name="sortHow">Sort direction.</param>
	/// <param name="includeStats">Include play and minute counts.</param>
	/// <param name="lifetimeStats">Count every watch of the show, not just since the last reset.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktShowWithProgress>> GetUpNextAsync(string? sortBy = null, TraktSortDirection? sortHow = null, bool? includeStats = null, bool? lifetimeStats = null, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktShowWithProgress>(TraktRequest.Get(Required, "sync/progress/up_next").Param("sort_by", sortBy).Param("sort_how", sortHow).Param("include_stats", includeStats).Param("lifetime_stats", lifetimeStats).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets up next from Trakt's faster feed, with filters and an intent.</summary>
	/// <param name="intent"><c>all</c>, <c>continue</c>, <c>start</c> or <c>completed</c>.</param>
	/// <param name="sortBy">Sort field.</param>
	/// <param name="sortHow">Sort direction.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktShowWithProgress>> GetUpNextNitroAsync(string? intent = null, string? sortBy = null, TraktSortDirection? sortHow = null, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktShowWithProgress>(TraktRequest.Get(Required, "sync/progress/up_next_nitro").Param("intent", intent).Param("sort_by", sortBy).Param("sort_how", sortHow).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Gets watched progress for the user's shows.</summary>
	/// <param name="hideCompleted">Leave out completed shows.</param>
	/// <param name="hideNotCompleted">Leave out shows that are not completed.</param>
	/// <param name="onlyRewatching">Only shows being rewatched.</param>
	/// <param name="sortBy">Sort field.</param>
	/// <param name="sortHow">Sort direction.</param>
	/// <param name="lifetimeStats">Count every watch of the show, not just since the last reset.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktShowWithProgress>> GetWatchedProgressAsync(bool? hideCompleted = null, bool? hideNotCompleted = null, bool? onlyRewatching = null, string? sortBy = null, TraktSortDirection? sortHow = null, bool? lifetimeStats = null, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktShowWithProgress>(TraktRequest.Get(Required, "sync/progress/watched").Param("hide_completed", hideCompleted).Param("hide_not_completed", hideNotCompleted).Param("only_rewatching", onlyRewatching).Param("sort_by", sortBy).Param("sort_how", sortHow).Param("lifetime_stats", lifetimeStats).Extended(extended).Page(page, limit), cancellationToken);

	#endregion

	#region History and watched

	/// <summary>Gets the user's watch history, most recent first.</summary>
	/// <param name="type">Only this kind of item. Everything when null.</param>
	/// <param name="id">Only plays of this item (Trakt ID), with <paramref name="type" />.</param>
	/// <param name="startAt">Only plays at or after this time.</param>
	/// <param name="endAt">Only plays at or before this time.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktHistoryItem>> GetHistoryAsync(TraktSyncType? type = null, long? id = null, DateTimeOffset? startAt = null, DateTimeOffset? endAt = null, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) {
		if (id.HasValue && type is null or TraktSyncType.All) {
			throw new ArgumentException("Pass a type with an item ID.", nameof(type));
		}

		var request = type is null or TraktSyncType.All ? TraktRequest.Get(Required, "sync/history")
			: id.HasValue ? TraktRequest.Get(Required, "sync/history/{0}/{1}", type.Value, id.Value)
			: TraktRequest.Get(Required, "sync/history/{0}", type.Value);
		return Http.SendPagedAsync<TraktHistoryItem>(request.Param("start_at", Iso(startAt)).Param("end_at", Iso(endAt)).Extended(extended).Page(page, limit), cancellationToken);
	}

	/// <summary>
	///     Adds plays to the user's history. A show with no seasons adds every episode. Set <c>WatchedAt</c> on each item
	///     for past plays. Trakt does not reject duplicate plays, so avoid sending the same play twice.
	/// </summary>
	/// <param name="items">The items.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktSyncResult> AddToHistoryAsync(TraktSyncItems items, CancellationToken cancellationToken = default) =>
		Post("sync/history", items, cancellationToken);

	/// <summary>Removes plays from the user's history, by item (every play) or by history ID (one play).</summary>
	/// <param name="items">The items or history IDs.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktSyncResult> RemoveFromHistoryAsync(TraktSyncItems items, CancellationToken cancellationToken = default) =>
		Post("sync/history/remove", items, cancellationToken);

	/// <summary>Gets every movie or show the user has watched, with play counts.</summary>
	/// <param name="type">Movies or shows.</param>
	/// <param name="extended">Extra information. Add <see cref="TraktExtended.NoSeasons" /> to leave out seasons for shows.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktWatchedItem>> GetWatchedAsync(TraktMediaKind type, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktWatchedItem>(TraktRequest.Get(Required, "sync/watched/{0}", type).Extended(extended), cancellationToken);

	#endregion

	#region Collection

	/// <summary>Gets the user's collection.</summary>
	/// <param name="type">Movies, shows, episodes or media (movies and shows).</param>
	/// <param name="availableOn">Only items available on <c>digital</c> or <c>other</c>.</param>
	/// <param name="extended">Extra information. Add <see cref="TraktExtended.Metadata" /> for media details.</param>
	/// <param name="page">Page number, from 1 (not for shows).</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktCollectionItem>> GetCollectionAsync(TraktCollectionType type, string? availableOn = null, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktCollectionItem>(TraktRequest.Get(Required, "sync/collection/{0}", type).Param("available_on", availableOn).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets a compact map of collected movies or episodes: Trakt ID to collection date.</summary>
	/// <param name="type">Movies or episodes.</param>
	/// <param name="availableOn">Only items available on <c>digital</c> or <c>other</c>.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyDictionary<string, string>> GetCollectionMinimalAsync(TraktCollectionType type, string? availableOn = null, CancellationToken cancellationToken = default) {
		if (type is not (TraktCollectionType.Movies or TraktCollectionType.Episodes)) {
			throw new ArgumentException("Use movies or episodes, or GetCollectionMinimalShowsAsync for shows.", nameof(type));
		}

		return Minimal(TraktRequest.Get(Required, "sync/collection/minimal/{0}", type).Param("available_on", availableOn), cancellationToken);

		async Task<IReadOnlyDictionary<string, string>> Minimal(TraktRequest request, CancellationToken token) =>
			await Http.SendOptionalAsync<Dictionary<string, string>>(request, token).ConfigureAwait(false) ?? new Dictionary<string, string>();
	}

	/// <summary>Gets a compact map of collected shows: show Trakt ID, then season number, then episode number, to collection date.</summary>
	/// <param name="availableOn">Only items available on <c>digital</c> or <c>other</c>.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public async Task<IReadOnlyDictionary<string, IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>>>> GetCollectionMinimalShowsAsync(string? availableOn = null, CancellationToken cancellationToken = default) =>
		await Http.SendOptionalAsync<Dictionary<string, IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>>>>(TraktRequest.Get(Required, "sync/collection/minimal/shows").Param("available_on", availableOn), cancellationToken).ConfigureAwait(false)
		?? new Dictionary<string, IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>>>();

	/// <summary>Adds items to the user's collection, optionally with media details.</summary>
	/// <param name="items">The items.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktSyncResult> AddToCollectionAsync(TraktSyncItems items, CancellationToken cancellationToken = default) =>
		Post("sync/collection", items, cancellationToken);

	/// <summary>Removes items from the user's collection.</summary>
	/// <param name="items">The items.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktSyncResult> RemoveFromCollectionAsync(TraktSyncItems items, CancellationToken cancellationToken = default) =>
		Post("sync/collection/remove", items, cancellationToken);

	#endregion

	#region Ratings

	/// <summary>Gets the user's ratings.</summary>
	/// <param name="type">Which kind of item.</param>
	/// <param name="ratings">Only these ratings (1 to 10). All when empty.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktRatingItem>> GetRatingsAsync(TraktSyncType type = TraktSyncType.All, IEnumerable<int>? ratings = null, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) {
		var filter = ratings == null ? string.Empty : string.Join(",", ratings);
		var request = filter.Length == 0 ? TraktRequest.Get(Required, "sync/ratings/{0}", type) : TraktRequest.Get(Required, "sync/ratings/{0}/{1}", type, filter);
		return Http.SendPagedAsync<TraktRatingItem>(request.Extended(extended).Page(page, limit), cancellationToken);
	}

	/// <summary>Rates items. Set <c>Rating</c> (1 to 10) on each item.</summary>
	/// <param name="items">The items.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktSyncResult> AddRatingsAsync(TraktSyncItems items, CancellationToken cancellationToken = default) =>
		Post("sync/ratings", items, cancellationToken);

	/// <summary>Removes ratings.</summary>
	/// <param name="items">The items.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktSyncResult> RemoveRatingsAsync(TraktSyncItems items, CancellationToken cancellationToken = default) =>
		Post("sync/ratings/remove", items, cancellationToken);

	#endregion

	#region Watchlist

	/// <summary>Gets the user's watchlist.</summary>
	/// <param name="type">Which kind of item.</param>
	/// <param name="sortBy">Sort field, for example <see cref="TraktListSortBy.Rank" />.</param>
	/// <param name="sortHow">Sort direction.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktListItem>> GetWatchlistAsync(TraktSyncType type = TraktSyncType.All, string sortBy = TraktListSortBy.Rank, TraktSortDirection sortHow = TraktSortDirection.Asc, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktListItem>(TraktRequest.Get(Required, "sync/watchlist/{0}/{1}/{2}", type, sortBy, sortHow).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Changes the watchlist's description or default sort.</summary>
	/// <param name="description">The description.</param>
	/// <param name="sortBy">Default sort field.</param>
	/// <param name="sortHow">Default sort direction.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktList> UpdateWatchlistAsync(string? description = null, string? sortBy = null, TraktSortDirection? sortHow = null, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktList>(TraktRequest.Put(Required, "sync/watchlist").WithBody(new Dictionary<string, object?> { ["description"] = description, ["sort_by"] = sortBy, ["sort_how"] = sortHow }), cancellationToken);

	/// <summary>Adds items to the watchlist. Set <c>Notes</c> on items to add a note (VIP).</summary>
	/// <param name="items">The items.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktSyncResult> AddToWatchlistAsync(TraktSyncItems items, CancellationToken cancellationToken = default) =>
		Post("sync/watchlist", items, cancellationToken);

	/// <summary>Removes items from the watchlist.</summary>
	/// <param name="items">The items.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktSyncResult> RemoveFromWatchlistAsync(TraktSyncItems items, CancellationToken cancellationToken = default) =>
		Post("sync/watchlist/remove", items, cancellationToken);

	/// <summary>Reorders the watchlist.</summary>
	/// <param name="listItemIds">Every list item ID, in the new order.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktReorderResult> ReorderWatchlistAsync(IEnumerable<long> listItemIds, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktReorderResult>(TraktRequest.Post(Required, "sync/watchlist/reorder").WithBody(new { rank = listItemIds }), cancellationToken);

	/// <summary>Changes a watchlist item's note or position.</summary>
	/// <param name="listItemId">The list item ID.</param>
	/// <param name="notes">The note (VIP).</param>
	/// <param name="rank">The new position.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task UpdateWatchlistItemAsync(long listItemId, string? notes = null, int? rank = null, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Put(Required, "sync/watchlist/{0}", listItemId).WithBody(new Dictionary<string, object?> { ["notes"] = notes, ["rank"] = rank }), cancellationToken);

	#endregion

	#region Favorites

	/// <summary>Gets the user's favorites.</summary>
	/// <param name="type">Which kind of item.</param>
	/// <param name="sortBy">Sort field.</param>
	/// <param name="sortHow">Sort direction.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktListItem>> GetFavoritesAsync(TraktSyncType type = TraktSyncType.All, string sortBy = TraktListSortBy.Rank, TraktSortDirection sortHow = TraktSortDirection.Asc, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktListItem>(TraktRequest.Get(Required, "sync/favorites/{0}/{1}/{2}", type, sortBy, sortHow).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Adds movies or shows to favorites.</summary>
	/// <param name="items">The movies and shows.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktSyncResult> AddToFavoritesAsync(TraktSyncItems items, CancellationToken cancellationToken = default) =>
		Post("sync/favorites", items, cancellationToken);

	/// <summary>Removes movies or shows from favorites.</summary>
	/// <param name="items">The movies and shows.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktSyncResult> RemoveFromFavoritesAsync(TraktSyncItems items, CancellationToken cancellationToken = default) =>
		Post("sync/favorites/remove", items, cancellationToken);

	/// <summary>Reorders favorites.</summary>
	/// <param name="listItemIds">Every list item ID, in the new order.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktReorderResult> ReorderFavoritesAsync(IEnumerable<long> listItemIds, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktReorderResult>(TraktRequest.Post(Required, "sync/favorites/reorder").WithBody(new { rank = listItemIds }), cancellationToken);

	/// <summary>Changes a favorite's note or position.</summary>
	/// <param name="listItemId">The list item ID.</param>
	/// <param name="notes">The note.</param>
	/// <param name="rank">The new position.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task UpdateFavoriteAsync(long listItemId, string? notes = null, int? rank = null, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Put(Required, "sync/favorites/{0}", listItemId).WithBody(new Dictionary<string, object?> { ["notes"] = notes, ["rank"] = rank }), cancellationToken);

	#endregion

	private Task<TraktSyncResult> Post(string path, TraktSyncItems items, CancellationToken cancellationToken) =>
		Http.SendAsync<TraktSyncResult>(TraktRequest.Post(Required, path).WithBody(items ?? throw new ArgumentNullException(nameof(items))), cancellationToken);

	internal static string? Iso(DateTimeOffset? time) => time?.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", System.Globalization.CultureInfo.InvariantCulture);

}
