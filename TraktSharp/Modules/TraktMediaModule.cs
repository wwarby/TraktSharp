using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;
using TraktSharp.Serialization;

namespace TraktSharp.Modules;

/// <summary>Charts that mix movies and shows. Each item has either <c>Movie</c> or <c>Show</c> set.</summary>
public sealed class TraktMediaModule : TraktModule {

	internal TraktMediaModule(TraktClient client) : base(client) { }

	/// <summary>Gets the movies and shows being watched right now, most watchers first.</summary>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktChartItem>> GetTrendingAsync(TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktChartItem>(TraktRequest.Get(Optional, "media/trending").Extended(extended).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Gets the most anticipated upcoming movies and shows, by how many lists they are on.</summary>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktChartItem>> GetAnticipatedAsync(TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktChartItem>(TraktRequest.Get(Optional, "media/anticipated").Extended(extended).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Gets the most popular movies and shows.</summary>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public async Task<TraktPagedList<TraktChartItem>> GetPopularAsync(TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) {
		var items = await Http.SendPagedAsync<JsonElement>(TraktRequest.Get(Optional, "media/popular").Extended(extended).Filters(filters).Page(page, limit), cancellationToken).ConfigureAwait(false);
		return items.Select(ToChartItem);
	}

	/// <summary>Gets upcoming movies and shows recommended for the signed-in user. Requires OAuth.</summary>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktAnticipatedRecommendation>> GetAnticipatedRecommendationsAsync(int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktAnticipatedRecommendation>(TraktRequest.Get(Required, "media/recommendations/anticipated").Page(page, limit), cancellationToken);

	// The popular feed returns bare movie and show objects with no type field, so tell them apart by show-only fields.
	internal static TraktChartItem ToChartItem(JsonElement element) {
		var isShow = element.ValueKind == JsonValueKind.Object
			&& (element.TryGetProperty("aired_episodes", out _)
				|| element.TryGetProperty("first_aired", out _)
				|| element.TryGetProperty("network", out _)
				|| (element.TryGetProperty("ids", out var ids) && ids.ValueKind == JsonValueKind.Object && ids.TryGetProperty("tvdb", out _)));
		return isShow
			? new TraktChartItem { Type = "show", Show = element.Deserialize<TraktShow>(TraktJson.Options) }
			: new TraktChartItem { Type = "movie", Movie = element.Deserialize<TraktMovie>(TraktJson.Options) };
	}

}
