using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TraktSharp.Models;
using TraktSharp.Tests.Infrastructure;

namespace TraktSharp.Tests.Modules;

/// <summary>Arguments that can't make a valid request are rejected before anything is sent.</summary>
[TestClass]
public sealed class ValidationTests {

	private FakeTraktHandler _handler = null!;
	private TraktClient _client = null!;

	[TestInitialize]
	public void Setup() {
		_handler = new FakeTraktHandler();
		_client = TestClient.Create(_handler, token: TestClient.Token());
	}

	[TestCleanup]
	public void Cleanup() {
		_client.Dispose();
		_handler.Requests.Should().BeEmpty("invalid arguments must not reach the API");
	}

	[TestMethod]
	public Task YearInReviewPersonaStartsIn2026() => ShouldThrow<ArgumentOutOfRangeException>(() => _client.Users.GetYearInReviewPersonaAsync("me", 2025));

	[TestMethod]
	public Task SearchNeedsAQuery() => ShouldThrow<ArgumentException>(() => _client.Search.SearchAsync(" "));

	[TestMethod]
	public Task SearchNeedsAType() => ShouldThrow<ArgumentException>(() => _client.Search.SearchAsync("heat", TraktSearchType.None));

	[TestMethod]
	public Task ExactSearchIsMoviesAndShowsOnly() => ShouldThrow<ArgumentException>(() => _client.Search.SearchExactAsync("heat", TraktSearchType.Person));

	[TestMethod]
	public Task LookupNeedsAnId() => ShouldThrow<ArgumentException>(() => _client.Search.LookupAsync(TraktIdType.Imdb, ""));

	[TestMethod]
	public Task TrendingSearchesNeedAType() => ShouldThrow<ArgumentException>(() => _client.Search.GetTrendingSearchesAsync(TraktSearchType.None));

	[TestMethod]
	public Task TrendingSearchesRejectLists() => ShouldThrow<ArgumentException>(() => _client.Search.GetTrendingSearchesAsync(TraktSearchType.Movie | TraktSearchType.List));

	[TestMethod]
	public Task CalendarsNeedAtLeastOneDay() => ShouldThrow<ArgumentOutOfRangeException>(() => _client.Calendars.GetMoviesAsync(TraktCalendarTarget.All, DateTime.Today, 0));

	[TestMethod]
	public Task RecommendationsNeedAPositiveLimit() => ShouldThrow<ArgumentOutOfRangeException>(() => _client.Recommendations.GetMoviesAsync(limit: 0));

	[TestMethod]
	[DataRow(-0.1)]
	[DataRow(100.1)]
	public Task ScrobbleProgressIsAPercentage(double progress) => ShouldThrow<ArgumentOutOfRangeException>(() => _client.Scrobble.StartMovieAsync(TraktMovie.FromTraktId(1), progress));

	[TestMethod]
	public Task ScrobbleNeedsAnItem() => ShouldThrow<ArgumentNullException>(() => _client.Scrobble.StopMovieAsync(null!, 50));

	[TestMethod]
	public Task CheckinNeedsAMovie() => ShouldThrow<ArgumentNullException>(() => _client.Checkin.CheckinMovieAsync(null!));

	[TestMethod]
	public Task CheckinNeedsAnEpisode() => ShouldThrow<ArgumentNullException>(() => _client.Checkin.CheckinEpisodeAsync(null!));

	[TestMethod]
	public Task CommentsNeedATarget() => ShouldThrow<ArgumentNullException>(() => _client.Comments.PostCommentAsync(null!, "five words of comment text"));

	[TestMethod]
	public Task CommentsNeedText() => ShouldThrow<ArgumentException>(() => _client.Comments.PostCommentAsync(TraktTarget.Movie(1), " "));

	[TestMethod]
	public Task RepliesNeedText() => ShouldThrow<ArgumentException>(() => _client.Comments.ReplyAsync(1, ""));

	[TestMethod]
	public Task NotesNeedATarget() => ShouldThrow<ArgumentNullException>(() => _client.Notes.CreateNoteAsync(null!, "note"));

	[TestMethod]
	public Task NotesNeedText() => ShouldThrow<ArgumentException>(() => _client.Notes.CreateNoteAsync(TraktTarget.Movie(1), ""));

	[TestMethod]
	public Task NoteUpdatesNeedText() => ShouldThrow<ArgumentException>(() => _client.Notes.UpdateNoteAsync(1, " "));

	[TestMethod]
	public Task SyncHistoryByItemNeedsAType() => ShouldThrow<ArgumentException>(() => _client.Sync.GetHistoryAsync(TraktSyncType.All, 1));

	[TestMethod]
	public Task UserHistoryByItemNeedsAType() => ShouldThrow<ArgumentException>(() => _client.Users.GetHistoryAsync("me", itemId: 1));

	[TestMethod]
	public Task MinimalCollectionIsMoviesOrEpisodes() => ShouldThrow<ArgumentException>(() => _client.Sync.GetCollectionMinimalAsync(TraktCollectionType.Shows));

	[TestMethod]
	public Task SyncWritesNeedItems() => ShouldThrow<ArgumentNullException>(() => _client.Sync.AddToHistoryAsync(null!));

	[TestMethod]
	public Task ListsNeedAName() => ShouldThrow<ArgumentException>(() => _client.Users.CreateListAsync("me", " "));

	[TestMethod]
	public Task ListItemsNeedItems() => ShouldThrow<ArgumentNullException>(() => _client.Users.AddListItemsAsync("me", "list", null!));

	[TestMethod]
	public Task HiddenItemsNeedItems() => ShouldThrow<ArgumentNullException>(() => _client.Users.AddHiddenItemsAsync(TraktHiddenSection.Calendar, null!));

	[TestMethod]
	public Task SettingsNeedValues() => ShouldThrow<ArgumentNullException>(() => _client.Users.UpdateSettingsAsync(null!));

	[TestMethod]
	public Task SmartListsNeedNameSourceAndType() =>
		ShouldThrow<ArgumentException>(() => _client.Users.CreateSmartListAsync("me", new TraktSmartListDefinition { Name = "Mine", Source = "trending" }));

	[TestMethod]
	public Task SmartListUpdatesNeedADefinition() => ShouldThrow<ArgumentNullException>(() => _client.Users.UpdateSmartListAsync("me", "1", null!));

	[TestMethod]
	public Task PathSegmentsMustHaveValues() => ShouldThrow<ArgumentException>(() => _client.Movies.GetMovieAsync(null!));

	[TestMethod]
	public async Task PagingNeedsAFetcher() {
		var act = async () => await TraktPaging.ToListAsync<TraktMovie>(null!);
		await act.Should().ThrowAsync<ArgumentNullException>();
	}

	[TestMethod]
	public void ClientNeedsOptions() {
		var act = () => new TraktClient((TraktClientOptions) null!);
		act.Should().Throw<ArgumentNullException>();
	}

	[TestMethod]
	public void SignInNeedsAClientId() {
		using var client = new TraktClient(new TraktClientOptions());
		var act = () => client.Authentication.CreateAuthorizationRequest();
		act.Should().Throw<InvalidOperationException>();
	}

	private static async Task ShouldThrow<T>(Func<Task> call) where T : Exception {
		Func<Task> act = async () => await call();
		await act.Should().ThrowAsync<T>();
	}

}
