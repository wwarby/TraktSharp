using System;
using System.Net;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TraktSharp.Exceptions;
using TraktSharp.Tests.Infrastructure;

namespace TraktSharp.Tests.Core;

[TestClass]
public sealed class ErrorTests {

	[TestMethod]
	public async Task ExceptionCarriesRequestAndResponseDetails() {
		var handler = new FakeTraktHandler().Respond(HttpStatusCode.NotFound, """{"error":"not_found","error_description":"No such movie"}""", r => r.Headers.Add("X-Request-Id", "abc"));
		using var client = TestClient.Create(handler);

		var ex = await Assert.ThrowsAsync<TraktNotFoundException>(() => client.Movies.GetMovieAsync("nope"));

		ex.StatusCode.Should().Be(HttpStatusCode.NotFound);
		ex.Error.Should().Be("not_found");
		ex.ErrorDescription.Should().Be("No such movie");
		ex.RequestMethod.Should().Be("GET");
		ex.RequestUri!.AbsolutePath.Should().Be("/movies/nope");
		ex.ResponseBody.Should().Contain("No such movie");
		ex.ResponseHeaders.Should().ContainKey("X-Request-Id");
		ex.Message.Should().Contain("404").And.Contain("movies/nope").And.Contain("No such movie");
	}

	[TestMethod]
	public async Task UsesMessageFieldWhenThereIsNoDescription() {
		var handler = new FakeTraktHandler().Respond(HttpStatusCode.UnprocessableEntity, """{"message":"Comment is too short"}""");
		using var client = TestClient.Create(handler, token: TestClient.Token());

		var ex = await Assert.ThrowsAsync<TraktValidationException>(() => client.Comments.ReplyAsync(1, "Five words in this reply"));

		ex.ErrorDescription.Should().Be("Comment is too short");
		ex.RequestBody.Should().Contain("Five words in this reply");
	}

	[TestMethod]
	public async Task KeepsNonJsonBodies() {
		var handler = new FakeTraktHandler().Respond(HttpStatusCode.ServiceUnavailable, "<html>Cloudflare</html>");
		using var client = TestClient.Create(handler, o => o.MaxRetries = 0);

		var ex = await Assert.ThrowsAsync<TraktServerException>(() => client.Movies.GetMovieAsync("1"));

		ex.Error.Should().BeNull();
		ex.ResponseBody.Should().Be("<html>Cloudflare</html>");
	}

	[TestMethod]
	public async Task UnknownStatusesUseTheBaseException() {
		var handler = new FakeTraktHandler().Respond((HttpStatusCode) 418);
		using var client = TestClient.Create(handler);

		var ex = await Assert.ThrowsAsync<TraktException>(() => client.Movies.GetMovieAsync("1"));

		ex.GetType().Should().Be<TraktException>();
	}

	[TestMethod]
	public async Task RateLimitReadsRetryAfterAndBucket() {
		var handler = new FakeTraktHandler().Respond((HttpStatusCode) 429, "", r => {
			r.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(3));
			r.Headers.Add("X-Ratelimit", """{"name":"UNAUTHED_API_GET_LIMIT","period":300,"limit":1000,"remaining":0,"until":"2026-01-01T00:05:00Z"}""");
		});
		using var client = TestClient.Create(handler, o => o.MaxRetries = 0);

		var ex = await Assert.ThrowsAsync<TraktRateLimitExceededException>(() => client.Movies.GetMovieAsync("1"));

		ex.RetryAfter.Should().Be(TimeSpan.FromSeconds(3));
		ex.RateLimit!.Name.Should().Be("UNAUTHED_API_GET_LIMIT");
		ex.RateLimit.Period.Should().Be(300);
		ex.RateLimit.Limit.Should().Be(1000);
		ex.RateLimit.Remaining.Should().Be(0);
		ex.RateLimit.Until.Should().Be(new DateTimeOffset(2026, 1, 1, 0, 5, 0, TimeSpan.Zero));
	}

	[TestMethod]
	public async Task RateLimitIgnoresBadHeaders() {
		var handler = new FakeTraktHandler().Respond((HttpStatusCode) 429, "", r => r.Headers.Add("X-Ratelimit", "not json"));
		using var client = TestClient.Create(handler, o => o.MaxRetries = 0);

		var ex = await Assert.ThrowsAsync<TraktRateLimitExceededException>(() => client.Movies.GetMovieAsync("1"));

		ex.RateLimit.Should().BeNull();
		ex.RetryAfter.Should().BeNull();
	}

	[TestMethod]
	public async Task RetryAfterDateIsHonoured() {
		var handler = new FakeTraktHandler()
			.Respond((HttpStatusCode) 429, "", r => r.Headers.RetryAfter = new RetryConditionHeaderValue(DateTimeOffset.UtcNow.AddSeconds(-5)))
			.RespondFile("Movies/Summary.json");
		using var client = TestClient.Create(handler);

		var movie = await client.Movies.GetMovieAsync("1");

		movie.Title.Should().NotBeNull();
		handler.Requests.Should().HaveCount(2);
	}

	[TestMethod]
	public async Task LongRetryAfterIsCappedAtMaxRetryDelay() {
		var handler = new FakeTraktHandler()
			.Respond((HttpStatusCode) 429, "", r => r.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromHours(1)))
			.RespondFile("Movies/Summary.json");
		using var client = TestClient.Create(handler, o => o.MaxRetryDelay = TimeSpan.FromMilliseconds(10));

		var started = DateTime.UtcNow;
		await client.Movies.GetMovieAsync("1");

		(DateTime.UtcNow - started).Should().BeLessThan(TimeSpan.FromSeconds(5));
	}

	[TestMethod]
	public async Task RetriesCanBeCancelled() {
		var handler = new FakeTraktHandler().Respond((HttpStatusCode) 429, "", r => r.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(30)));
		using var client = TestClient.Create(handler, o => o.MaxRetryDelay = TimeSpan.FromSeconds(30));
		using var cancel = new CancellationTokenSource(TimeSpan.FromMilliseconds(50));

		var act = () => client.Movies.GetMovieAsync("1", cancellationToken: cancel.Token);

		await act.Should().ThrowAsync<OperationCanceledException>();
	}

	[TestMethod]
	[DataRow("true", "false", true, false)]
	[DataRow("false", "true", false, true)]
	[DataRow("nonsense", null, false, false)]
	public async Task LockedAccountReadsHeaders(string locked, string? deactivated, bool expectLocked, bool expectDeactivated) {
		var handler = new FakeTraktHandler().Respond((HttpStatusCode) 423, "", r => {
			r.Headers.Add("X-Account-Locked", locked);
			if (deactivated != null) {
				r.Headers.Add("X-Account-Deactivated", deactivated);
			}
		});
		using var client = TestClient.Create(handler, token: TestClient.Token());

		var ex = await Assert.ThrowsAsync<TraktLockedUserAccountException>(() => client.Users.GetSettingsAsync());

		ex.AccountLocked.Should().Be(expectLocked);
		ex.AccountDeactivated.Should().Be(expectDeactivated);
	}

	[TestMethod]
	public async Task VipRequiredFallsBackToDefaultUpgradePage() {
		var handler = new FakeTraktHandler().Respond((HttpStatusCode) 426);
		using var client = TestClient.Create(handler, token: TestClient.Token());

		var ex = await Assert.ThrowsAsync<TraktVipRequiredException>(() => client.Users.GetSettingsAsync());

		ex.UpgradeUri.Should().Be(TraktVipRequiredException.DefaultUpgradeUri);
	}

	[TestMethod]
	public async Task UnauthorizedWithoutRefreshTokenIsNotRetried() {
		var handler = new FakeTraktHandler().Respond(HttpStatusCode.Unauthorized);
		using var client = TestClient.Create(handler, token: TestClient.Token(refreshToken: null));

		await Assert.ThrowsAsync<TraktUnauthorizedException>(() => client.Users.GetSettingsAsync());

		handler.Requests.Should().ContainSingle();
	}

	[TestMethod]
	public async Task UnauthorizedIsRefreshedOnlyOnce() {
		var handler = new FakeTraktHandler()
			.Respond(HttpStatusCode.Unauthorized)
			.RespondJson("""{"access_token":"access-2","refresh_token":"refresh-2","expires_in":7776000,"created_at":1765224000}""")
			.Respond(HttpStatusCode.Unauthorized);
		using var client = TestClient.Create(handler, token: TestClient.Token());

		await Assert.ThrowsAsync<TraktUnauthorizedException>(() => client.Users.GetSettingsAsync());

		handler.Requests.Should().HaveCount(3);
	}

}
