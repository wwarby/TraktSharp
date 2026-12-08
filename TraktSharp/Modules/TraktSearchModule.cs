using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>Search by text or look items up by IMDb, TMDB, TVDB or Trakt ID.</summary>
public sealed class TraktSearchModule : TraktModule {

	internal TraktSearchModule(TraktClient client) : base(client) { }

	/// <summary>Searches titles, names, descriptions and more. Results are sorted by relevance.</summary>
	/// <param name="query">The text to search for.</param>
	/// <param name="types">What to search. Combine flags, for example <c>TraktSearchType.Movie | TraktSearchType.Show</c>.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktSearchResult>> SearchAsync(string query, TraktSearchType types = TraktSearchType.Movie | TraktSearchType.Show, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktSearchResult>(TraktRequest.Get(Optional, "search/{0}", RequireTypes(types)).Param("query", RequireQuery(query)).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Finds movies or shows whose title exactly matches the query.</summary>
	/// <param name="query">The exact title.</param>
	/// <param name="types">Movies, shows or both.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktSearchResult>> SearchExactAsync(string query, TraktSearchType types = TraktSearchType.Movie | TraktSearchType.Show, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) {
		if ((types & ~(TraktSearchType.Movie | TraktSearchType.Show)) != 0) {
			throw new ArgumentException("Exact search supports only movies and shows.", nameof(types));
		}

		return Http.SendPagedAsync<TraktSearchResult>(TraktRequest.Get(Optional, "search/{0}/exact", RequireTypes(types)).Param("query", RequireQuery(query)).Extended(extended).Page(page, limit), cancellationToken);
	}

	/// <summary>Looks up items by an ID. One ID can match several kinds of item, so narrow it with <paramref name="types" />.</summary>
	/// <param name="idType">The kind of ID.</param>
	/// <param name="id">The ID.</param>
	/// <param name="types">Only return these kinds of item. All kinds when <see cref="TraktSearchType.None" />.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktSearchResult>> LookupAsync(TraktIdType idType, string id, TraktSearchType types = TraktSearchType.None, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) {
		if (string.IsNullOrWhiteSpace(id)) {
			throw new ArgumentException("An ID is required.", nameof(id));
		}

		var request = TraktRequest.Get(Optional, "search/{0}/{1}", idType, id).Extended(extended).Page(page, limit);
		if (types != TraktSearchType.None) {
			request.Param("type", (TraktSearchType?)types);
		}

		return Http.SendPagedAsync<TraktSearchResult>(request, cancellationToken);
	}

	/// <summary>Gets the movies, shows or people that people on Trakt are searching for right now.</summary>
	/// <param name="types">Any combination of movies, shows and people.</param>
	/// <param name="query">Only items matching this text.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktSearchTrend>> GetTrendingSearchesAsync(TraktSearchType types = TraktSearchType.Movie | TraktSearchType.Show | TraktSearchType.Person, string? query = null, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) {
		var parts = new List<string>();
		if (types.HasFlag(TraktSearchType.Movie)) {
			parts.Add("movies");
		}

		if (types.HasFlag(TraktSearchType.Show)) {
			parts.Add("shows");
		}

		if (types.HasFlag(TraktSearchType.Person)) {
			parts.Add("people");
		}

		if (parts.Count == 0 || (types & ~(TraktSearchType.Movie | TraktSearchType.Show | TraktSearchType.Person)) != 0) {
			throw new ArgumentException("Trending searches support movies, shows and people.", nameof(types));
		}

		return Http.SendPagedAsync<TraktSearchTrend>(TraktRequest.Get(Optional, "search/recent_by_id/global/{0}", string.Join(",", parts)).Param("query", query).Extended(extended).Page(page, limit), cancellationToken);
	}

	private static TraktSearchType RequireTypes(TraktSearchType types) =>
		types == TraktSearchType.None ? throw new ArgumentException("Choose at least one type to search.", nameof(types)) : types;

	private static string RequireQuery(string query) =>
		string.IsNullOrWhiteSpace(query) ? throw new ArgumentException("A search query is required.", nameof(query)) : query;

}
