using System;
using System.Net;
using System.Net.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace TraktSharp;

/// <summary>Registers <see cref="TraktClient" /> with dependency injection.</summary>
public static class TraktServiceCollectionExtensions {

	/// <summary>The name of the <see cref="HttpClient" /> TraktSharp uses from <see cref="IHttpClientFactory" />.</summary>
	public const string HttpClientName = "TraktSharp";

	/// <summary>
	///     Registers <see cref="TraktClient" /> and <see cref="ITraktClientFactory" />. Each client gets a pooled
	///     <see cref="HttpClient" /> from <see cref="IHttpClientFactory" /> and its own copy of the options.
	/// </summary>
	/// <param name="services">The service collection.</param>
	/// <param name="configure">Sets the client ID, secret and other options.</param>
	/// <param name="lifetime">
	///     How long a resolved <see cref="TraktClient" /> lives. Use <see cref="ServiceLifetime.Singleton" /> for an app
	///     that signs in one user (a worker or desktop app), and the default <see cref="ServiceLifetime.Scoped" /> for a
	///     web app, where each request sets its own user's token.
	/// </param>
	/// <returns>The <see cref="IHttpClientBuilder" />, to add handlers or change the primary handler.</returns>
	/// <example>
	///     <code>
	/// builder.Services.AddTraktClient(options => {
	///     options.ClientId = builder.Configuration["Trakt:ClientId"]!;
	///     options.ClientSecret = builder.Configuration["Trakt:ClientSecret"];
	/// });
	/// </code>
	/// </example>
	public static IHttpClientBuilder AddTraktClient(this IServiceCollection services, Action<TraktClientOptions> configure, ServiceLifetime lifetime = ServiceLifetime.Scoped) {
		if (configure == null) {
			throw new ArgumentNullException(nameof(configure));
		}

		return services.AddTraktClient((_, options) => configure(options), lifetime);
	}

	/// <summary>
	///     Registers <see cref="TraktClient" /> and <see cref="ITraktClientFactory" />, with options that can read other
	///     services such as configuration.
	/// </summary>
	/// <param name="services">The service collection.</param>
	/// <param name="configure">Sets the client ID, secret and other options.</param>
	/// <param name="lifetime">How long a resolved <see cref="TraktClient" /> lives. See the other overload.</param>
	/// <returns>The <see cref="IHttpClientBuilder" />, to add handlers or change the primary handler.</returns>
	public static IHttpClientBuilder AddTraktClient(this IServiceCollection services, Action<IServiceProvider, TraktClientOptions> configure, ServiceLifetime lifetime = ServiceLifetime.Scoped) {
		if (services == null) {
			throw new ArgumentNullException(nameof(services));
		}

		if (configure == null) {
			throw new ArgumentNullException(nameof(configure));
		}

		services.TryAddSingleton<ITraktClientFactory>(provider => new TraktClientFactory(provider, configure));
		services.TryAdd(new ServiceDescriptor(typeof(TraktClient), provider => provider.GetRequiredService<ITraktClientFactory>().CreateClient(), lifetime));

		return services.AddHttpClient(HttpClientName)
			.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate });
	}

}

/// <summary>Creates <see cref="TraktClient" /> instances that share pooled HTTP connections.</summary>
public interface ITraktClientFactory {

	/// <summary>Creates a client with the registered options and no signed-in user.</summary>
	TraktClient CreateClient();

	/// <summary>Creates a client signed in as the user who owns <paramref name="accessToken" />.</summary>
	/// <param name="accessToken">The user's saved token. Handle <see cref="Authentication.TraktAuthentication.AccessTokenChanged" /> to save it again when it is refreshed.</param>
	TraktClient CreateClient(Authentication.TraktAccessToken? accessToken);

}

internal sealed class TraktClientFactory(IServiceProvider provider, Action<IServiceProvider, TraktClientOptions> configure) : ITraktClientFactory {

	public TraktClient CreateClient() => CreateClient(null);

	public TraktClient CreateClient(Authentication.TraktAccessToken? accessToken) {
		var options = new TraktClientOptions();
		configure(provider, options);
		if (accessToken != null) {
			options.AccessToken = accessToken;
		}

		var httpClient = provider.GetRequiredService<IHttpClientFactory>().CreateClient(TraktServiceCollectionExtensions.HttpClientName);
		httpClient.Timeout = options.Timeout;
		return new TraktClient(options, httpClient);
	}

}
