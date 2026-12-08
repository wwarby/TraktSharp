using System;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TraktSharp.Exceptions;
using TraktSharp.Models;
using TraktSharp.Tests.Infrastructure;

namespace TraktSharp.Tests.Core;

[TestClass]
public sealed class HttpPipelineTests {

	[TestMethod]
	public async Task SendsApiHeadersAndBuildsUrl() {
		var handler = new FakeTraktHandler().RespondFile("Movies/Summary.json");
		using var client = TestClient.Create(handler);

		await client.Movies.GetMovieAsync("tron-legacy-2010", TraktExtended.Full | TraktExtended.Images);

		var request = handler.LastRequest;
		request.Uri.ToString().Should().Be("https://api.trakt.tv/movies/tron-legacy-2010?extended=full,images");
		request.Header("trakt-api-key").Should().Be(TestClient.ClientId);
		request.Header("trakt-api-version").Should().Be("2");
		request.Header("User-Agent").Should().StartWith("TraktSharp/");
		request.Header("Authorization").Should().BeNull();
	}

	[TestMethod]
	public async Task EscapesPathSegmentsWithoutLowercasing() {
		var handler = new FakeTraktHandler().RespondJson("{}");
		using var client = TestClient.Create(handler);

		await client.People.GetPersonAsync("Name With/Slash");

		handler.LastRequest.Uri.AbsolutePath.Should().Be("/people/Name%20With%2FSlash");
	}

	[TestMethod]
	public async Task SendsTokenForRequiredAndOptionalEndpoints() {
		var handler = new FakeTraktHandler().RespondJson("[]").RespondJson("[]");
		using var client = TestClient.Create(handler, token: TestClient.Token());

		await client.Movies.GetTrendingAsync();
		await client.Sync.GetWatchedAsync(TraktMediaKind.Movies);

		handler.Requests.Should().AllSatisfy(r => r.Header("Authorization").Should().Be("Bearer access-1"));
	}

	[TestMethod]
	public async Task OmitsTokenForOptionalEndpointsWhenConfigured() {
		var handler = new FakeTraktHandler().RespondJson("[]");
		using var client = TestClient.Create(handler, o => o.SendTokenWhenOptional = false, TestClient.Token());

		await client.Movies.GetTrendingAsync();

		handler.LastRequest.Header("Authorization").Should().BeNull();
	}

	[TestMethod]
	public async Task RequiredEndpointWithoutTokenThrowsBeforeSending() {
		var handler = new FakeTraktHandler();
		using var client = TestClient.Create(handler);

		var act = () => client.Sync.GetLastActivitiesAsync();

		await act.Should().ThrowAsync<InvalidOperationException>();
		handler.Requests.Should().BeEmpty();
	}

	[TestMethod]
	public async Task ReadsPaginationHeaders() {
		var handler = new FakeTraktHandler().RespondFile("Movies/Trending.json", r => {
			r.Headers.Add("X-Pagination-Page", "2");
			r.Headers.Add("X-Pagination-Limit", "10");
			r.Headers.Add("X-Pagination-Page-Count", "5");
			r.Headers.Add("X-Pagination-Item-Count", "48");
		});
		using var client = TestClient.Create(handler);

		var page = await client.Movies.GetTrendingAsync(page: 2, limit: 10);

		handler.LastRequest.Uri.Query.Should().Be("?page=2&limit=10");
		page.Page.Should().Be(2);
		page.Limit.Should().Be(10);
		page.PageCount.Should().Be(5);
		page.ItemCount.Should().Be(48);
		page.HasNextPage.Should().BeTrue();
		page.Should().NotBeEmpty();
		page[0].Watchers.Should().Be(21);
		page[0].Movie!.Title.Should().Be("TRON: Legacy");
	}

	[TestMethod]
	public async Task EnumeratesEveryPage() {
		var handler = new FakeTraktHandler()
			.RespondJson("""[{"title":"A","ids":{"trakt":1}},{"title":"B","ids":{"trakt":2}}]""", r => { r.Headers.Add("X-Pagination-Page", "1"); r.Headers.Add("X-Pagination-Page-Count", "2"); })
			.RespondJson("""[{"title":"C","ids":{"trakt":3}}]""", r => { r.Headers.Add("X-Pagination-Page", "2"); r.Headers.Add("X-Pagination-Page-Count", "2"); });
		using var client = TestClient.Create(handler);

		var titles = await TraktPaging.ToListAsync(page => client.Movies.GetPopularAsync(page: page, limit: 2));

		titles.Select(m => m.Title).Should().Equal("A", "B", "C");
		handler.Requests.Should().HaveCount(2);
	}

	[TestMethod]
	public async Task RetriesRateLimitUsingRetryAfter() {
		var handler = new FakeTraktHandler()
			.Respond((HttpStatusCode) 429, """{"error":"rate_limited"}""", r => r.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromMilliseconds(1)))
			.RespondFile("Movies/Summary.json");
		using var client = TestClient.Create(handler);

		var movie = await client.Movies.GetMovieAsync("1");

		movie.Title.Should().Be("TRON: Legacy");
		handler.Requests.Should().HaveCount(2);
	}

	[TestMethod]
	public async Task RetriesServerErrorsOnGetOnly() {
		var handler = new FakeTraktHandler()
			.Respond(HttpStatusCode.BadGateway)
			.RespondFile("Movies/Summary.json")
			.Respond(HttpStatusCode.BadGateway);
		using var client = TestClient.Create(handler, token: TestClient.Token());

		await client.Movies.GetMovieAsync("1");
		var post = () => client.Comments.LikeAsync(1);

		await post.Should().ThrowAsync<TraktServerException>();
		handler.Requests.Should().HaveCount(3);
	}

	[TestMethod]
	public async Task GivesUpAfterMaxRetries() {
		var handler = new FakeTraktHandler();
		for (var i = 0; i < 3; i++) {
			handler.Respond(HttpStatusCode.ServiceUnavailable);
		}

		using var client = TestClient.Create(handler, o => o.MaxRetries = 2);

		var act = () => client.Movies.GetMovieAsync("1");

		await act.Should().ThrowAsync<TraktServerException>();
		handler.Requests.Should().HaveCount(3);
	}

	[TestMethod]
	[DataRow(400, typeof(TraktBadRequestException))]
	[DataRow(401, typeof(TraktUnauthorizedException))]
	[DataRow(403, typeof(TraktForbiddenException))]
	[DataRow(404, typeof(TraktNotFoundException))]
	[DataRow(405, typeof(TraktMethodNotFoundException))]
	[DataRow(412, typeof(TraktPreconditionFailedException))]
	[DataRow(420, typeof(TraktAccountLimitExceededException))]
	[DataRow(422, typeof(TraktValidationException))]
	[DataRow(423, typeof(TraktLockedUserAccountException))]
	[DataRow(426, typeof(TraktVipRequiredException))]
	public async Task MapsStatusCodesToExceptions(int status, Type expected) {
		var handler = new FakeTraktHandler().Respond((HttpStatusCode) status, """{"error":"oops","error_description":"Something failed"}""");
		using var client = TestClient.Create(handler, o => o.MaxRetries = 0);

		var exception = await Assert.ThrowsAsync<TraktException>(() => client.Movies.GetMovieAsync("1"));

		exception.Should().BeOfType(expected);
		((int) exception.StatusCode).Should().Be(status);
		exception.Error.Should().Be("oops");
		exception.ErrorDescription.Should().Be("Something failed");
		exception.RequestUri!.AbsolutePath.Should().Be("/movies/1");
		exception.ResponseBody.Should().Contain("oops");
	}

	[TestMethod]
	public async Task ConflictCarriesExpiry() {
		var handler = new FakeTraktHandler().Respond(HttpStatusCode.Conflict, """{"expires_at":"2026-12-08T20:30:00.000Z"}""");
		using var client = TestClient.Create(handler, token: TestClient.Token());

		var exception = await Assert.ThrowsAsync<TraktConflictException>(() => client.Checkin.CheckinMovieAsync(TraktMovie.FromTraktId(1)));

		exception.ExpiresAt.Should().Be(new DateTimeOffset(2026, 12, 8, 20, 30, 0, TimeSpan.Zero));
	}

	[TestMethod]
	public async Task VipRequiredCarriesUpgradeUri() {
		var handler = new FakeTraktHandler().Respond((HttpStatusCode) 426, "", r => r.Headers.Add("X-Upgrade-URL", "https://trakt.tv/vip"));
		using var client = TestClient.Create(handler, token: TestClient.Token());

		var exception = await Assert.ThrowsAsync<TraktVipRequiredException>(() => client.Notes.GetNoteAsync(1));

		exception.UpgradeUri.Should().Be(new Uri("https://trakt.tv/vip"));
	}

	[TestMethod]
	public async Task RaisesRequestEvents() {
		var handler = new FakeTraktHandler().RespondFile("Movies/Summary.json");
		using var client = TestClient.Create(handler);
		TraktRequestEventArgs? before = null;
		TraktResponseEventArgs? after = null;
		client.BeforeRequest += (_, e) => before = e;
		client.AfterRequest += (_, e) => after = e;

		await client.Movies.GetMovieAsync("1");

		before.Should().NotBeNull();
		after.Should().NotBeNull();
		after!.ResponseBody.Should().Contain("TRON");
	}

	[TestMethod]
	public async Task OmitsNullValuesFromBodies() {
		var handler = new FakeTraktHandler().RespondJson("""{"id":1}""");
		using var client = TestClient.Create(handler, token: TestClient.Token());

		await client.Checkin.CheckinMovieAsync(TraktMovie.FromTraktId(1));

		handler.LastRequest.Body.Should().Be("""{"movie":{"ids":{"trakt":1}}}""");
		handler.LastRequest.Header("Content-Type").Should().StartWith("application/json");
	}

}
