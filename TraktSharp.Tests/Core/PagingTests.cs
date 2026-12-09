using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TraktSharp.Tests.Core;

[TestClass]
public sealed class PagingTests {

	[TestMethod]
	[DataRow(1, 3, null, 10, true)]
	[DataRow(3, 3, null, 10, false)]
	[DataRow(null, null, 10, 10, true)]
	[DataRow(null, null, 10, 4, false)]
	[DataRow(null, null, null, 10, false)]
	public void HasNextPage(int? page, int? pageCount, int? limit, int items, bool expected) {
		var list = new TraktPagedList<int>(Enumerable.Range(0, items).ToList(), page, limit, pageCount);
		list.HasNextPage.Should().Be(expected);
	}

	[TestMethod]
	public void EmptyPageHasNoNextPage() => new TraktPagedList<int>([], limit: 10).HasNextPage.Should().BeFalse();

	[TestMethod]
	public void BehavesAsAReadOnlyList() {
		var list = new TraktPagedList<string>(["a", "b"], 1, 2, 5, 9);
		list.Count.Should().Be(2);
		list[1].Should().Be("b");
		list.Should().Equal("a", "b");
		((System.Collections.IEnumerable) list).Cast<string>().Should().HaveCount(2);
		list.ItemCount.Should().Be(9);
	}

	[TestMethod]
	public async Task StopsAtMaxPages() {
		var fetched = new List<int>();

		var items = await TraktPaging.ToListAsync(page => {
			fetched.Add(page);
			return Task.FromResult(new TraktPagedList<int>([page], page, 1, 100));
		}, maxPages: 3);

		items.Should().Equal(1, 2, 3);
		fetched.Should().Equal(1, 2, 3);
	}

	[TestMethod]
	public async Task StopsAtAnEmptyPage() {
		var items = await TraktPaging.ToListAsync(page => Task.FromResult(page < 3 ? new TraktPagedList<int>([page], limit: 1) : new TraktPagedList<int>([], limit: 1)));

		items.Should().Equal(1, 2);
	}

	[TestMethod]
	public async Task CanBeCancelledBetweenPages() {
		using var cancel = new CancellationTokenSource();

		var act = async () => {
			await foreach (var _ in TraktPaging.EnumerateAllAsync(page => Task.FromResult(new TraktPagedList<int>([page], page, 1, 100)), cancellationToken: cancel.Token)) {
				cancel.Cancel();
			}
		};

		await act.Should().ThrowAsync<OperationCanceledException>();
	}

}
