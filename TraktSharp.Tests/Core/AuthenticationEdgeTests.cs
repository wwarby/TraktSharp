using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TraktSharp.Authentication;
using TraktSharp.Tests.Infrastructure;

namespace TraktSharp.Tests.Core;

[TestClass]
public sealed class AuthenticationEdgeTests {

	private const string TokenJson = """{"access_token":"access-2","token_type":"bearer","expires_in":7776000,"refresh_token":"refresh-2","scope":"public","created_at":1765224000}""";

	[TestMethod]
	public void AuthorizationRequestCanSkipPkceAndAskForSignupOrLogin() {
		using var client = TestClient.Create(new FakeTraktHandler());

		var request = client.Authentication.CreateAuthorizationRequest(usePkce: false, signup: true, forceLogin: true);

		request.CodeVerifier.Should().BeNull();
		request.State.Should().HaveLength(22, "a random 16-byte state is generated");
		request.RedirectUri.Should().Be(TraktClientOptions.OutOfBandRedirectUri);
		request.AuthorizationUri.Query.Should().Contain("signup=true").And.Contain("prompt=login").And.NotContain("code_challenge");
	}

	[TestMethod]
	public void EachAuthorizationRequestIsUnique() {
		using var client = TestClient.Create(new FakeTraktHandler());

		var requests = Enumerable.Range(0, 20).Select(_ => client.Authentication.CreateAuthorizationRequest()).ToList();

		requests.Select(r => r.State).Should().OnlyHaveUniqueItems();
		requests.Select(r => r.CodeVerifier).Should().OnlyHaveUniqueItems();
	}

	[TestMethod]
	public async Task ExchangeRedirectReportsTraktErrors() {
		using var client = TestClient.Create(new FakeTraktHandler());
		var request = client.Authentication.CreateAuthorizationRequest(state: "s");

		var act = () => client.Authentication.ExchangeRedirectAsync(new Uri("myapp://callback?error=access_denied&state=s"), request);

		(await act.Should().ThrowAsync<InvalidOperationException>()).WithMessage("*access_denied*");
	}

	[TestMethod]
	public async Task ExchangeRedirectNeedsACode() {
		using var client = TestClient.Create(new FakeTraktHandler());
		var request = client.Authentication.CreateAuthorizationRequest(state: "s");

		var act = () => client.Authentication.ExchangeRedirectAsync(new Uri("myapp://callback?state=s"), request);

		await act.Should().ThrowAsync<InvalidOperationException>();
	}

	[TestMethod]
	public async Task ExchangeRedirectDecodesQueryValues() {
		var handler = new FakeTraktHandler().RespondJson(TokenJson);
		using var client = TestClient.Create(handler);
		var request = client.Authentication.CreateAuthorizationRequest(state: "a b/c");

		await client.Authentication.ExchangeRedirectAsync(new Uri("myapp://callback?code=x%2By&state=a%20b%2Fc"), request);

		System.Text.Json.JsonDocument.Parse(handler.LastRequest.Body!).RootElement.GetProperty("code").GetString().Should().Be("x+y");
	}

	[TestMethod]
	public async Task CodeExchangeWithoutPkceSendsTheSecret() {
		var handler = new FakeTraktHandler().RespondJson(TokenJson);
		using var client = TestClient.Create(handler);

		await client.Authentication.ExchangeCodeAsync("code");

		handler.LastRequest.Body.Should().Contain("\"client_secret\":\"test-secret\"").And.NotContain("code_verifier");
	}

	[TestMethod]
	public async Task RefreshNeedsARefreshToken() {
		using var client = TestClient.Create(new FakeTraktHandler(), token: TestClient.Token(refreshToken: null));

		var act = () => client.Authentication.RefreshAccessTokenAsync();

		await act.Should().ThrowAsync<InvalidOperationException>();
	}

	[TestMethod]
	public async Task RefreshRaisesTokenChanged() {
		var handler = new FakeTraktHandler().RespondJson(TokenJson);
		using var client = TestClient.Create(handler, token: TestClient.Token());
		TraktAccessToken? saved = null;
		client.Authentication.AccessTokenChanged += (_, e) => saved = e.AccessToken;

		await client.Authentication.RefreshAccessTokenAsync();

		saved!.RefreshToken.Should().Be("refresh-2");
		handler.LastRequest.Body.Should().Contain("\"grant_type\":\"refresh_token\"").And.Contain("\"refresh_token\":\"refresh-1\"");
	}

	[TestMethod]
	public async Task ConcurrentRequestsRefreshAnExpiredTokenOnce() {
		var fresh = TokenJson.Replace("1765224000", DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(System.Globalization.CultureInfo.InvariantCulture));
		var handler = new FakeTraktHandler().RespondJson(fresh);
		for (var i = 0; i < 5; i++) {
			handler.RespondJson("""{"username":"sean"}""");
		}

		using var client = TestClient.Create(handler, token: TestClient.Token(expiresIn: 60, createdAt: DateTimeOffset.UtcNow.AddDays(-1)));

		await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => client.Users.GetSettingsAsync()));

		handler.Requests.Count(r => r.Uri.AbsolutePath == "/oauth/token").Should().Be(1, "Trakt refresh tokens work only once");
	}

	[TestMethod]
	public async Task AutoRefreshCanBeTurnedOff() {
		var handler = new FakeTraktHandler().RespondJson("""{"username":"sean"}""");
		using var client = TestClient.Create(handler, o => o.AutoRefreshToken = false, TestClient.Token(expiresIn: 60, createdAt: DateTimeOffset.UtcNow.AddDays(-1)));

		await client.Users.GetSettingsAsync();

		handler.Requests.Should().ContainSingle().Which.Uri.AbsolutePath.Should().Be("/users/settings");
	}

	[TestMethod]
	public async Task RevokeWithoutATokenSendsNothing() {
		var handler = new FakeTraktHandler();
		using var client = TestClient.Create(handler);

		await client.Authentication.RevokeAccessTokenAsync();

		handler.Requests.Should().BeEmpty();
		client.Authentication.IsAuthenticated.Should().BeFalse();
	}

	[TestMethod]
	public void SettingTheSameTokenDoesNotRaiseChanged() {
		var token = TestClient.Token();
		using var client = TestClient.Create(new FakeTraktHandler(), token: token);
		var raised = 0;
		client.Authentication.AccessTokenChanged += (_, _) => raised++;

		client.Authentication.AccessToken = token;
		client.Authentication.AccessToken = null;

		raised.Should().Be(1);
	}

	[TestMethod]
	public async Task PollingNeedsADeviceCode() {
		using var client = TestClient.Create(new FakeTraktHandler());

		var act = () => client.Authentication.PollDeviceTokenAsync(null!);

		await act.Should().ThrowAsync<ArgumentNullException>();
	}

	[TestMethod]
	public async Task PollingStopsWhenTheCodeHasExpired() {
		var handler = new FakeTraktHandler();
		using var client = TestClient.Create(handler);

		var act = () => client.Authentication.PollDeviceTokenAsync(new TraktDeviceCode { DeviceCode = "dev", ExpiresIn = 0, Interval = 1 });

		(await act.Should().ThrowAsync<TraktDeviceAuthorizationException>()).Which.Failure.Should().Be(TraktDeviceAuthorizationFailure.Expired);
		handler.Requests.Should().BeEmpty();
	}

	[TestMethod]
	public async Task PollingSurfacesUnexpectedErrors() {
		var handler = new FakeTraktHandler().Respond(HttpStatusCode.InternalServerError);
		using var client = TestClient.Create(handler);

		var act = () => client.Authentication.PollDeviceTokenAsync(new TraktDeviceCode { DeviceCode = "dev", ExpiresIn = 600, Interval = 1 });

		await act.Should().ThrowAsync<TraktSharp.Exceptions.TraktServerException>();
		handler.Requests.Should().ContainSingle("polling is not retried");
	}

	[TestMethod]
	public async Task NoClientSecretIsSentWhenTheAppHasNone() {
		// Trakt no longer issues client secrets to new apps, so every OAuth call must work with only a Client ID.
		var handler = new FakeTraktHandler().RespondJson(TokenJson).RespondJson(TokenJson).RespondJson(TokenJson);
		using var client = TestClient.Create(handler, o => o.ClientSecret = null);

		await client.Authentication.PollDeviceTokenAsync(new TraktDeviceCode { DeviceCode = "dev", ExpiresIn = 600, Interval = 1 });
		handler.LastRequest.Body.Should().Contain("\"code\":\"dev\"").And.NotContain("client_secret");

		await client.Authentication.RefreshAccessTokenAsync();
		handler.LastRequest.Body.Should().Contain("\"grant_type\":\"refresh_token\"").And.NotContain("client_secret");

		await client.Authentication.RevokeAccessTokenAsync();
		handler.LastRequest.Body.Should().NotContain("client_secret");
	}

	[TestMethod]
	public void TokenExpiryHelpers() {
		var token = TestClient.Token(expiresIn: 3600, createdAt: DateTimeOffset.UtcNow.AddMinutes(-50));

		token.IsExpired().Should().BeFalse();
		token.IsExpired(TimeSpan.FromMinutes(15)).Should().BeTrue();
		token.CanRefresh.Should().BeTrue();
		new TraktAccessToken().ExpiresAtUtc.Should().BeNull();
		new TraktAccessToken().IsExpired().Should().BeFalse("a token with no expiry never expires");
	}

	[TestMethod]
	public void DeviceCodeExpiryIsFromWhenItWasIssued() {
		var code = new TraktDeviceCode { ExpiresIn = 600 };
		code.ExpiresAt.Should().BeCloseTo(DateTimeOffset.UtcNow.AddMinutes(10), TimeSpan.FromSeconds(5));
	}

}
