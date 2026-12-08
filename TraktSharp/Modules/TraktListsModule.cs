using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>
///     Lists by their Trakt ID or slug: charts, items, comments and likes. To create or change a user's own lists, use
///     <see cref="TraktUsersModule" />.
/// </summary>
public sealed class TraktListsModule : TraktModule {

	internal TraktListsModule(TraktClient client) : base(client) { }

	/// <summary>Gets the lists with the most likes and comments in the last week.</summary>
	/// <param name="type">Only personal or official lists. All when null.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktListChartItem>> GetTrendingAsync(TraktListType? type = null, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktListChartItem>(Chart("trending", type).Extended(extended).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Gets the most popular lists of all time.</summary>
	/// <param name="type">Only personal or official lists. All when null.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktListChartItem>> GetPopularAsync(TraktListType? type = null, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktListChartItem>(Chart("popular", type).Extended(extended).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Gets a list.</summary>
	/// <param name="id">The list's Trakt ID or slug.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktList> GetListAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktList>(TraktRequest.Get(Optional, "lists/{0}", id), cancellationToken);

	/// <summary>Gets the items on a list.</summary>
	/// <param name="id">The list's Trakt ID or slug.</param>
	/// <param name="types">Which kinds of item to include.</param>
	/// <param name="sortBy">Sort field, for example <see cref="TraktListSortBy.Rank" />. The list's default when null.</param>
	/// <param name="sortHow">Sort direction. The list's default when null.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktListItem>> GetItemsAsync(string id, TraktItemTypes types = TraktItemTypes.All, string? sortBy = null, TraktSortDirection? sortHow = null, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktListItem>(TraktRequest.Get(Optional, "lists/{0}/items/{1}", id, types).Param("sort_by", sortBy).Param("sort_how", sortHow).Extended(extended).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Gets the comments on a list.</summary>
	/// <param name="id">The list's Trakt ID or slug.</param>
	/// <param name="sort">Sort order.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktComment>> GetCommentsAsync(string id, TraktCommentSort sort = TraktCommentSort.Newest, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktComment>(TraktRequest.Get(Optional, "lists/{0}/comments/{1}", id, sort).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets the users who liked a list.</summary>
	/// <param name="id">The list's Trakt ID or slug.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktLike>> GetLikesAsync(string id, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktLike>(TraktRequest.Get(None, "lists/{0}/likes", id).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Likes a list. Requires OAuth.</summary>
	/// <param name="id">The list's Trakt ID or slug.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task LikeAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Post(Required, "lists/{0}/like", id), cancellationToken);

	/// <summary>Removes the signed-in user's like from a list. Requires OAuth.</summary>
	/// <param name="id">The list's Trakt ID or slug.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task UnlikeAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Delete(Required, "lists/{0}/like", id), cancellationToken);

	/// <summary>Reports a list to moderators. Requires OAuth.</summary>
	/// <param name="id">The list's Trakt ID or slug.</param>
	/// <param name="reason">The problem.</param>
	/// <param name="message">More detail.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task ReportAsync(string id, TraktReportReason reason, string? message = null, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Post(Required, "lists/{0}/report", id).WithBody(new TraktReport { Reason = reason, Message = message }), cancellationToken);

	private static TraktRequest Chart(string chart, TraktListType? type) =>
		type.HasValue ? TraktRequest.Get(Optional, "lists/" + chart + "/{0}", type.Value) : TraktRequest.Get(Optional, "lists/" + chart);

}
