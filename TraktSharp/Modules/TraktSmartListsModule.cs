using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>
///     Smart lists: saved filters whose items Trakt works out when you ask for them. Only public smart lists return data
///     unless the signed-in user owns the list. To create or change smart lists, use <see cref="TraktUsersModule" />.
/// </summary>
public sealed class TraktSmartListsModule : TraktModule {

	internal TraktSmartListsModule(TraktClient client) : base(client) { }

	/// <summary>Gets a smart list's definition.</summary>
	/// <param name="id">The smart list's Trakt ID or slug.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktSmartList> GetSmartListAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktSmartList>(TraktRequest.Get(Optional, "smart-lists/{0}", id), cancellationToken);

	/// <summary>Gets the items a smart list resolves to.</summary>
	/// <param name="id">The smart list's Trakt ID or slug.</param>
	/// <param name="types">Movies, shows or both. Used when <paramref name="sortBy" /> or <paramref name="sortHow" /> is set.</param>
	/// <param name="sortBy">Sort field, for example <see cref="TraktListSortBy.Popularity" />.</param>
	/// <param name="sortHow">Sort direction.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Filters that narrow the list's own filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktListItem>> GetItemsAsync(string id, TraktItemTypes types = TraktItemTypes.Media, string? sortBy = null, TraktSortDirection? sortHow = null, TraktExtended extended = TraktExtended.None, TraktSmartListQuery? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) {
		var request = sortBy != null || sortHow.HasValue
			? TraktRequest.Get(Optional, "smart-lists/{0}/items/{1}/{2}/{3}", id, types, sortBy ?? TraktListSortBy.Rank, sortHow ?? TraktSortDirection.Asc)
			: TraktRequest.Get(Optional, "smart-lists/{0}/items", id);
		return Http.SendPagedAsync<TraktListItem>(request.Extended(extended).Filters(filters).Page(page, limit), cancellationToken);
	}

	/// <summary>Gets ready-made smart list templates, with a preview of their items.</summary>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktSmartListTemplate>> GetTemplatesAsync(TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktSmartListTemplate>(TraktRequest.Get(Optional, "smart-lists/templates").Extended(extended), cancellationToken);

}
