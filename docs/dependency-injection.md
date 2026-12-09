# Using TraktSharp with dependency injection

The `TraktSharp.NetStandard2.Extensions.DependencyInjection` package registers `TraktClient` with `Microsoft.Extensions.DependencyInjection`, for ASP.NET Core, worker services, MAUI and other apps that use the .NET generic host.

```
dotnet add package TraktSharp.NetStandard2.Extensions.DependencyInjection
```

## Registering

```csharp
builder.Services.AddTraktClient(options => {
	options.ClientId = builder.Configuration["Trakt:ClientId"]!;
	options.ClientSecret = builder.Configuration["Trakt:ClientSecret"];
	options.UserAgent = "MyApp/2.1";
});
```

Apps created since late 2026 have no client secret, so leave it out unless yours has one. If it does, keep it out of source control, for example in user secrets or environment variables.

Every client gets its `HttpClient` from `IHttpClientFactory`, so connections are pooled and DNS changes are picked up. `AddTraktClient` returns the `IHttpClientBuilder`, so you can add your own handlers, such as logging or Polly policies:

```csharp
builder.Services.AddTraktClient(options => { /* ... */ })
	.AddHttpMessageHandler<MyLoggingHandler>();
```

TraktSharp already retries rate limits and server errors, so you don't need a retry policy of your own.

## Choosing a lifetime

| App | Lifetime | Why |
|---|---|---|
| Web app with many users | `Scoped` (the default) | Each request sets the current user's token on its own client |
| Worker, desktop or console app with one user | `Singleton` | One client keeps the token and refreshes it |

```csharp
builder.Services.AddTraktClient(options => { /* ... */ }, ServiceLifetime.Singleton);
```

## A client per user

In a web app, inject `ITraktClientFactory` and create a client with the signed-in user's saved token. Save the token again whenever TraktSharp refreshes it, because Trakt refresh tokens work only once.

```csharp
app.MapGet("/history", async (ITraktClientFactory trakt, ITokenStore tokens, ClaimsPrincipal user) => {
	using var client = trakt.CreateClient(await tokens.LoadAsync(user));
	client.Authentication.AccessTokenChanged += (_, e) => tokens.Save(user, e.AccessToken);

	return await client.Sync.GetHistoryAsync(limit: 20);
});
```

`TraktClient` itself is also registered, with no user signed in. Use it for public data such as trending lists and search.

## Without the package

If you'd rather not take the dependency, pass a factory-created `HttpClient` to the constructor:

```csharp
builder.Services.AddHttpClient("trakt");
builder.Services.AddScoped(provider => new TraktClient(
	new TraktClientOptions { ClientId = "..." },
	provider.GetRequiredService<IHttpClientFactory>().CreateClient("trakt")));
```
