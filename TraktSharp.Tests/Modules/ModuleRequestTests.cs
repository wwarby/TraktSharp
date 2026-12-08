using System;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TraktSharp.Models;
using TraktSharp.Tests.Infrastructure;

namespace TraktSharp.Tests.Modules;

/// <summary>Checks that module methods call the right endpoint with the right method, query and body.</summary>
[TestClass]
public sealed class ModuleRequestTests {

	private FakeTraktHandler _handler = null!;
	private TraktClient _client = null!;

	[TestInitialize]
	public void Setup() {
		_handler = new FakeTraktHandler();
		_client = TestClient.Create(_handler, token: TestClient.Token());
	}

	[TestCleanup]
	public void Cleanup() => _client.Dispose();

	private async Task<RecordedRequest> Call(Func<TraktClient, Task> call, string response = "[]") {
		_handler.RespondJson(response);
		await call(_client);
		return _handler.LastRequest;
	}

	[TestMethod]
	[DataRow("GET", "/movies/boxoffice")]
	public async Task BoxOfficeUsesItsOwnEndpoint(string method, string path) {
		var request = await Call(c => c.Movies.GetBoxOfficeAsync());

		request.Method.Method.Should().Be(method);
		request.Uri.AbsolutePath.Should().Be(path);
	}

	[TestMethod]
	public async Task CalendarsBuildDatePaths() {
		var mine = await Call(c => c.Calendars.GetShowsAsync(TraktCalendarTarget.My, new DateTime(2026, 12, 1), 7, groupByDay: true));
		var all = await Call(c => c.Calendars.GetDvdReleasesAsync(TraktCalendarTarget.All, new DateTime(2026, 12, 1), 30));
		var hot = await Call(c => c.Calendars.GetHotReleasesAsync(new DateTime(2026, 12, 1), 7, type: TraktMediaType.Movie));

		mine.PathAndQuery.Should().Be("/calendars/my/shows/2026-12-01/7?group=day");
		all.PathAndQuery.Should().Be("/calendars/all/dvd/2026-12-01/30");
		hot.PathAndQuery.Should().Be("/calendars/releases/hot/2026-12-01/7?type=movie");
	}

	[TestMethod]
	public async Task SearchJoinsTypes() {
		var text = await Call(c => c.Search.SearchAsync("tron", TraktSearchType.Movie | TraktSearchType.Show));
		var lookup = await Call(c => c.Search.LookupAsync(TraktIdType.Imdb, "tt1104001", TraktSearchType.Movie));

		text.PathAndQuery.Should().Be("/search/movie,show?query=tron");
		lookup.PathAndQuery.Should().Be("/search/imdb/tt1104001?type=movie");
	}

	[TestMethod]
	public async Task ScrobbleSendsProgressAndItem() {
		var request = await Call(c => c.Scrobble.StartEpisodeAsync(TraktEpisode.FromNumber(1, 2), 12.5, TraktShow.FromTvdbId(3)), """{"id":1,"action":"start","progress":12.5}""");

		request.Method.Should().Be(System.Net.Http.HttpMethod.Post);
		request.Uri.AbsolutePath.Should().Be("/scrobble/start");
		request.Body.Should().Be("""{"episode":{"season":1,"number":2},"show":{"ids":{"tvdb":3}},"progress":12.5}""");
	}

	[TestMethod]
	public async Task ScrobbleRejectsOutOfRangeProgress() {
		var act = () => _client.Scrobble.StopMovieAsync(TraktMovie.FromTraktId(1), 101);

		await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
	}

	[TestMethod]
	public async Task CommentsPostWithTarget() {
		var request = await Call(c => c.Comments.PostCommentAsync(TraktTarget.Episode(5), "This is a fine episode indeed.", spoiler: true), """{"id":9}""");

		request.Uri.AbsolutePath.Should().Be("/comments");
		request.Body.Should().Be("""{"comment":"This is a fine episode indeed.","spoiler":true,"episode":{"ids":{"trakt":5}}}""");
	}

	[TestMethod]
	public async Task CommentReactionsUseWireNames() {
		var request = await Call(c => c.Comments.AddReactionAsync(7, TraktReactionType.Laugh), "");

		request.PathAndQuery.Should().Be("/comments/7/reactions/laugh");
	}

	[TestMethod]
	public async Task ListItemsJoinTypesAndSort() {
		var request = await Call(c => c.Lists.GetItemsAsync("123", TraktItemTypes.Media, TraktListSortBy.Added, TraktSortDirection.Desc));

		request.PathAndQuery.Should().Be("/lists/123/items/movie,show?sort_by=added&sort_how=desc");
	}

	[TestMethod]
	public async Task SyncHistoryPathsAndBodies() {
		var all = await Call(c => c.Sync.GetHistoryAsync(startAt: new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)));
		var item = await Call(c => c.Sync.GetHistoryAsync(TraktSyncType.Movies, 1));
		var remove = await Call(c => c.Sync.RemoveFromHistoryAsync(TraktSyncItems.ForHistoryIds(11, 12)), "{}");

		all.PathAndQuery.Should().Be("/sync/history?start_at=2026-01-01T00%3A00%3A00.000Z");
		item.PathAndQuery.Should().Be("/sync/history/movies/1");
		remove.Uri.AbsolutePath.Should().Be("/sync/history/remove");
		remove.Body.Should().Be("""{"ids":[11,12]}""");
	}

	[TestMethod]
	public async Task SyncWatchlistAndRatings() {
		var watchlist = await Call(c => c.Sync.GetWatchlistAsync(TraktSyncType.Shows));
		var ratings = await Call(c => c.Sync.GetRatingsAsync(TraktSyncType.Movies, [9, 10]));

		watchlist.PathAndQuery.Should().Be("/sync/watchlist/shows/rank/asc");
		ratings.PathAndQuery.Should().Be("/sync/ratings/movies/9,10");
	}

	[TestMethod]
	public async Task UsersHiddenAndLists() {
		var hidden = await Call(c => c.Users.GetHiddenItemsAsync(TraktHiddenSection.ProgressWatched, "show"));
		var create = await Call(c => c.Users.CreateListAsync("me", "Favorites 2026", privacy: TraktPrivacy.Private), """{"name":"Favorites 2026"}""");

		hidden.PathAndQuery.Should().Be("/users/hidden/progress_watched?type=show");
		create.Uri.AbsolutePath.Should().Be("/users/me/lists");
		create.Body.Should().Be("""{"name":"Favorites 2026","privacy":"private"}""");
	}

	[TestMethod]
	public async Task UpdateListAcceptsObjectOrArray() {
		var fromObject = await CallUpdate("""{"name":"A"}""");
		var fromArray = await CallUpdate("""[{"name":"B"}]""");

		fromObject!.Name.Should().Be("A");
		fromArray!.Name.Should().Be("B");

		async Task<TraktList?> CallUpdate(string body) {
			_handler.RespondJson(body);
			return await _client.Users.UpdateListAsync("me", "list", name: "x");
		}
	}

	[TestMethod]
	public async Task WatchingReturnsNullWhenNothingPlaying() {
		_handler.RespondNoContent();

		var watching = await _client.Users.GetWatchingAsync("sean");

		watching.Should().BeNull();
	}

	[TestMethod]
	public async Task MediaPopularTellsMoviesFromShows() {
		var page = await CallPaged();

		page[0].Movie!.Title.Should().Be("Film");
		page[0].Show.Should().BeNull();
		page[1].Show!.Title.Should().Be("Series");

		async Task<TraktPagedList<TraktChartItem>> CallPaged() {
			_handler.RespondJson("""[{"title":"Film","year":2020,"ids":{"trakt":1,"tmdb":2}},{"title":"Series","year":2021,"ids":{"trakt":3,"tvdb":4}}]""");
			return await _client.Media.GetPopularAsync();
		}
	}

	[TestMethod]
	public async Task RecommendationsSendLimitOnce() {
		var request = await Call(c => c.Recommendations.GetMoviesAsync(limit: 25, ignoreCollected: true, filters: new TraktMediaFilters { IgnoreCollected = false, Genres = ["action", "drama"] }));

		request.Uri.AbsolutePath.Should().Be("/recommendations/movies");
		request.Uri.Query.TrimStart('?').Split('&').Should().BeEquivalentTo("genres=action,drama", "ignore_collected=true", "limit=25");
	}

	[TestMethod]
	public async Task NotesCannotTargetLists() {
		var act = () => _client.Notes.CreateNoteAsync(TraktTarget.List(1), "note");

		await act.Should().ThrowAsync<ArgumentException>();
		_handler.Requests.Should().BeEmpty();
	}

	[TestMethod]
	public async Task CheckinConflictIsNotRetried() {
		_handler.Respond(HttpStatusCode.Conflict, """{"expires_at":"2026-12-08T20:30:00Z"}""");

		var act = () => _client.Checkin.CheckinMovieAsync(TraktMovie.FromTraktId(1));

		await act.Should().ThrowAsync<TraktSharp.Exceptions.TraktConflictException>();
		_handler.Requests.Should().HaveCount(1);
	}

}
