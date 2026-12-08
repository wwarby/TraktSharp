using System.Collections;
using System.Collections.Generic;

namespace TraktSharp;

/// <summary>
///     One page of results from a paginated endpoint, with the pagination details from the response headers. Use
///     <see cref="TraktPaging.EnumerateAllAsync{T}" /> to read every page.
/// </summary>
/// <typeparam name="T">The item type.</typeparam>
public sealed class TraktPagedList<T> : IReadOnlyList<T> {

	private readonly IReadOnlyList<T> _items;

	/// <summary>Creates a page.</summary>
	public TraktPagedList(IReadOnlyList<T> items, int? page = null, int? limit = null, int? pageCount = null, int? itemCount = null) {
		_items = items;
		Page = page;
		Limit = limit;
		PageCount = pageCount;
		ItemCount = itemCount;
	}

	/// <summary>The current page (<c>X-Pagination-Page</c>).</summary>
	public int? Page { get; }

	/// <summary>The number of items per page the API actually applied (<c>X-Pagination-Limit</c>).</summary>
	public int? Limit { get; }

	/// <summary>
	///     The total number of pages (<c>X-Pagination-Page-Count</c>). Some endpoints send placeholder counts; keep
	///     reading until an empty page when using those.
	/// </summary>
	public int? PageCount { get; }

	/// <summary>The total number of items (<c>X-Pagination-Item-Count</c>).</summary>
	public int? ItemCount { get; }

	/// <summary>Whether the headers say there are more pages after this one.</summary>
	public bool HasNextPage => Page.HasValue && PageCount.HasValue ? Page < PageCount : _items.Count > 0 && Limit.HasValue && _items.Count >= Limit;

	/// <inheritdoc />
	public T this[int index] => _items[index];

	internal TraktPagedList<TOut> Select<TOut>(System.Func<T, TOut> selector) => new(System.Linq.Enumerable.ToList(System.Linq.Enumerable.Select(_items, selector)), Page, Limit, PageCount, ItemCount);

	/// <inheritdoc />
	public int Count => _items.Count;

	/// <inheritdoc />
	public IEnumerator<T> GetEnumerator() => _items.GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

}
