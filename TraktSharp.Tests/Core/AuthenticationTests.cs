using System;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TraktSharp.Authentication;
using TraktSharp.Models;
using TraktSharp.Tests.Infrastructure;

namespace TraktSharp.Tests.Core;

[TestClass]
public sealed class AuthenticationTests {

	private const string TokenJson = """{"access_token":"access-2","token_type":"bearer","expires_in":7776000,"refresh_token":"refresh-2","scope":"public","created_at":1765224000}""";

	[TestMethod]
	public void AuthorizationRequestUsesPkceOnAuthHost() {
		using var client = TestClient.Create(new FakeTraktHandler(), o => o.RedirectUri = "myapp://callback");

		var request = client.Authentication.CreateAuthorizationRequest(state: "abc");

		request.AuthorizationUri.Host.Should().Be("auth.trakt.tv");
		request.AuthorizationUri.AbsolutePath.Should().Be("/oauth/authorize");
		var query = request.AuthorizationUri.Query;
		query.Should().Contain("response_type=code").And.Contain("client_id=test-client-id").And.Contain("state=abc")
			.And.Contain("redirect_uri=myapp%3A%2F%2Fcallback").And.Contain("code_challenge_method=S256").And.Contain("code_challenge=");
		request.CodeVerifier.Should().NotBeNullOrEmpty().And.HaveLength(86);
		request.State.Should().Be("abc");
	}

	[TestMethod]
	public async Task ExchangeRedirectChecksStateAndSendsVerifier() {
		var handler = new FakeTraktHandler().RespondJson(TokenJson);
		using var client = TestClient.Create(handler);
		var request = client.Authentication.CreateAuthorizationRequest(state: "xyz");
		TraktAccessToken? changed = null;
		client.Authentication.AccessTokenChanged += (_, e) => changed = e.AccessToken;

		var token = await client.Authentication.ExchangeRedirectAsync(new Uri("myapp://callback?code=the-code&state=xyz"), request);

		token.AccessToken.Should().Be("access-2");
		token.RefreshToken.Should().Be("refresh-2");
		client.Authentication.IsAuthenticated.Should().BeTrue();
		changed.Should().BeSameAs(token);
		var sent = handler.LastRequest;
		sent.Uri.ToString().Should().Be("https://auth.trakt.tv/oauth/token");
		sent.Header("trakt-api-key").Should().BeNull();
		sent.Body.Should().Contain("\"code\":\"the-code\"").And.Contain("\"grant_type\":\"authorization_code\"").And.Contain($"\"code_verifier\":\"{request.CodeVerifier}\"").And.NotContain("client_secret");
	}

	[TestMethod]
	public async Task ExchangeRedirectRejectsWrongState() {
		using var client = TestClient.Create(new FakeTraktHandler());
		var request = client.Authentication.CreateAuthorizationRequest(state: "expected");

		var act = () => client.Authentication.ExchangeRedirectAsync(new Uri("myapp://callback?code=c&state=forged"), request);

		await act.Should().ThrowAsync<InvalidOperationException>();
	}

	[TestMethod]
	public async Task RefreshesExpiredTokenBeforeRequest() {
		var handler = new FakeTraktHandler().RespondJson(TokenJson).RespondJson("{}");
		var expired = TestClient.Token(createdAt: DateTimeOffset.UtcNow.AddDays(-100), expiresIn: 3600);
		using var client = TestClient.Create(handler, token: expired);

		await client.Sync.GetLastActivitiesAsync();

		handler.Requests[0].Uri.AbsolutePath.Should().Be("/oauth/token");
		handler.Requests[0].Body.Should().Contain("\"grant_type\":\"refresh_token\"").And.Contain("\"refresh_token\":\"refresh-1\"");
		handler.Requests[1].Header("Authorization").Should().Be("Bearer access-2");
		client.Authentication.AccessToken!.RefreshToken.Should().Be("refresh-2");
	}

	[TestMethod]
	public async Task RefreshesOnceAfterUnauthorized() {
		var handler = new FakeTraktHandler().Respond(HttpStatusCode.Unauthorized).RespondJson(TokenJson).RespondJson("{}");
		using var client = TestClient.Create(handler, token: TestClient.Token());

		await client.Sync.GetLastActivitiesAsync();

		handler.Requests.Should().HaveCount(3);
		handler.Requests[0].Header("Authorization").Should().Be("Bearer access-1");
		handler.Requests[2].Header("Authorization").Should().Be("Bearer access-2");
	}

	[TestMethod]
	public async Task RevokeClearsToken() {
		var handler = new FakeTraktHandler().RespondJson("{}");
		using var client = TestClient.Create(handler, token: TestClient.Token());

		await client.Authentication.RevokeAccessTokenAsync();

		handler.LastRequest.Uri.ToString().Should().Be("https://auth.trakt.tv/oauth/revoke");
		client.Authentication.IsAuthenticated.Should().BeFalse();
	}

	[TestMethod]
	public async Task DeviceFlowPollsUntilApproved() {
		var handler = new FakeTraktHandler()
			.RespondJson("""{"device_code":"dev","user_code":"ABCD1234","verification_url":"https://trakt.tv/activate","expires_in":600,"interval":1}""")
			.Respond(HttpStatusCode.BadRequest)
			.RespondJson(TokenJson);
		using var client = TestClient.Create(handler);

		var code = await client.Authentication.GetDeviceCodeAsync();
		var token = await client.Authentication.PollDeviceTokenAsync(code);

		code.UserCode.Should().Be("ABCD1234");
		token.AccessToken.Should().Be("access-2");
		handler.Requests.Should().HaveCount(3);
		handler.Requests[1].Uri.AbsolutePath.Should().Be("/oauth/device/token");
	}

	[TestMethod]
	[DataRow(404, TraktDeviceAuthorizationFailure.InvalidCode)]
	[DataRow(409, TraktDeviceAuthorizationFailure.AlreadyUsed)]
	[DataRow(410, TraktDeviceAuthorizationFailure.Expired)]
	[DataRow(418, TraktDeviceAuthorizationFailure.Denied)]
	public async Task DeviceFlowReportsFailures(int status, TraktDeviceAuthorizationFailure expected) {
		var handler = new FakeTraktHandler().Respond((HttpStatusCode) status);
		using var client = TestClient.Create(handler);
		var code = new TraktDeviceCode { DeviceCode = "dev", ExpiresIn = 600, Interval = 1 };

		var exception = await Assert.ThrowsAsync<TraktDeviceAuthorizationException>(() => client.Authentication.PollDeviceTokenAsync(code));

		exception.Failure.Should().Be(expected);
	}

	[TestMethod]
	public void TokenExpiryIsComputedFromCreatedAt() {
		var token = TestClient.Token(createdAt: DateTimeOffset.UtcNow.AddSeconds(-3500), expiresIn: 3600);

		token.IsExpired().Should().BeFalse();
		token.IsExpired(TimeSpan.FromMinutes(5)).Should().BeTrue();
		token.CanRefresh.Should().BeTrue();
	}

}
