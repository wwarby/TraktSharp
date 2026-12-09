using System;
using System.Net.Http;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TraktSharp.Tests.Infrastructure;

namespace TraktSharp.Tests.DependencyInjection;

[TestClass]
public sealed class DependencyInjectionTests {

	private static ServiceProvider Build(FakeTraktHandler handler, ServiceLifetime lifetime = ServiceLifetime.Scoped) {
		var services = new ServiceCollection();
		services.AddSingleton(new Marker("configured"));
		services.AddTraktClient((provider, options) => {
			options.ClientId = provider.GetRequiredService<Marker>().Value;
			options.Timeout = TimeSpan.FromSeconds(42);
		}, lifetime).ConfigurePrimaryHttpMessageHandler(() => handler);
		return services.BuildServiceProvider(validateScopes: true);
	}

	[TestMethod]
	public async Task ResolvesAClientThatUsesTheFactoryHandler() {
		var handler = new FakeTraktHandler().RespondJson("[]");
		using var provider = Build(handler);
		using var scope = provider.CreateScope();

		var client = scope.ServiceProvider.GetRequiredService<TraktClient>();
		await client.Genres.GetGenresAsync(TraktSharp.Models.TraktMediaKind.Movies);

		client.Options.ClientId.Should().Be("configured");
		handler.LastRequest.Header("trakt-api-key").Should().Be("configured");
	}

	[TestMethod]
	public void ScopedClientsAreSharedWithinAScopeOnly() {
		using var provider = Build(new FakeTraktHandler());
		using var first = provider.CreateScope();
		using var second = provider.CreateScope();

		first.ServiceProvider.GetRequiredService<TraktClient>().Should().BeSameAs(first.ServiceProvider.GetRequiredService<TraktClient>());
		first.ServiceProvider.GetRequiredService<TraktClient>().Should().NotBeSameAs(second.ServiceProvider.GetRequiredService<TraktClient>());
	}

	[TestMethod]
	public void SingletonClientsAreShared() {
		using var provider = Build(new FakeTraktHandler(), ServiceLifetime.Singleton);

		provider.GetRequiredService<TraktClient>().Should().BeSameAs(provider.GetRequiredService<TraktClient>());
	}

	[TestMethod]
	public void FactoryGivesEachClientItsOwnOptionsAndToken() {
		using var provider = Build(new FakeTraktHandler());
		var factory = provider.GetRequiredService<ITraktClientFactory>();

		using var anonymous = factory.CreateClient();
		using var signedIn = factory.CreateClient(TestClient.Token("user-token"));

		anonymous.Authentication.IsAuthenticated.Should().BeFalse();
		signedIn.Authentication.AccessToken!.AccessToken.Should().Be("user-token");
		signedIn.Options.Should().NotBeSameAs(anonymous.Options);
	}

	[TestMethod]
	public void HttpClientUsesTheConfiguredTimeout() {
		using var provider = Build(new FakeTraktHandler());
		var factory = provider.GetRequiredService<IHttpClientFactory>();

		using var client = provider.GetRequiredService<ITraktClientFactory>().CreateClient();

		client.Options.Timeout.Should().Be(TimeSpan.FromSeconds(42));
		factory.CreateClient(TraktServiceCollectionExtensions.HttpClientName).Should().NotBeNull();
	}

	[TestMethod]
	public void RegisteringTwiceKeepsTheFirstRegistration() {
		var services = new ServiceCollection();
		services.AddTraktClient(o => o.ClientId = "first");
		services.AddTraktClient(o => o.ClientId = "second");
		using var provider = services.BuildServiceProvider();

		provider.GetRequiredService<ITraktClientFactory>().CreateClient().Options.ClientId.Should().Be("first");
	}

	[TestMethod]
	public void RejectsMissingArguments() {
		var services = new ServiceCollection();
		((Action) (() => services.AddTraktClient((Action<TraktClientOptions>) null!))).Should().Throw<ArgumentNullException>();
		((Action) (() => services.AddTraktClient((Action<IServiceProvider, TraktClientOptions>) null!))).Should().Throw<ArgumentNullException>();
		((Action) (() => ((IServiceCollection) null!).AddTraktClient(o => { }))).Should().Throw<ArgumentNullException>();
	}

	private sealed record Marker(string Value);

}
