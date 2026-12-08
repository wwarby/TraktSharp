using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace TraktSharp;

/// <summary>Helpers for reading every page of a paginated endpoint.</summary>
public static class TraktPaging {

	/// <summary>
	///     Reads every item from a paginated endpoint, one page at a time.
	/// </summary>
	/// <example>
	///     <code>
	/// await foreach (var item in TraktPaging.EnumerateAllAsync(page => client.Movies.GetTrendingAsync(page: page, limit: 100)))
	/// {
	///     Console.WriteLine(item.Movie.Title);
	/// }
	/// </code>
	/// </example>
	/// <param name="fetchPage">Fetches a page, given its 1-based number.</param>
	/// <param name="maxPages">Stop after this many pages. <c>null</c> reads them all.</param>
	/// <param name="cancellationToken">Cancels the enumeration.</param>
	public static async IAsyncEnumerable<T> EnumerateAllAsync<T>(Func<int, Task<TraktPagedList<T>>> fetchPage, int? maxPages = null, [EnumeratorCancellation] CancellationToken cancellationToken = default) {
		if (fetchPage == null) {
			throw new ArgumentNullException(nameof(fetchPage));
		}

		for (var page = 1; maxPages == null || page <= maxPages; page++) {
			cancellationToken.ThrowIfCancellationRequested();
			var result = await fetchPage(page).ConfigureAwait(false);
			foreach (var item in result) {
				yield return item;
			}

			if (result.Count == 0 || !result.HasNextPage) {
				yield break;
			}
		}
	}

	/// <summary>Reads every item from a paginated endpoint into a list.</summary>
	/// <param name="fetchPage">Fetches a page, given its 1-based number.</param>
	/// <param name="maxPages">Stop after this many pages. <c>null</c> reads them all.</param>
	/// <param name="cancellationToken">Cancels the operation.</param>
	public static async Task<List<T>> ToListAsync<T>(Func<int, Task<TraktPagedList<T>>> fetchPage, int? maxPages = null, CancellationToken cancellationToken = default) {
		var list = new List<T>();
		await foreach (var item in EnumerateAllAsync(fetchPage, maxPages, cancellationToken).ConfigureAwait(false)) {
			list.Add(item);
		}

		return list;
	}

}
