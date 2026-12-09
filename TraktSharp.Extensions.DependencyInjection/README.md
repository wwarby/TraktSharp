# TraktSharp.NetStandard2.Extensions.DependencyInjection

Registers [TraktSharp](https://github.com/wwarby/TraktSharp)'s `TraktClient` with `Microsoft.Extensions.DependencyInjection`. Clients get pooled connections from `IHttpClientFactory`.

```csharp
builder.Services.AddTraktClient(options => {
	options.ClientId = builder.Configuration["Trakt:ClientId"]!;
	options.ClientSecret = builder.Configuration["Trakt:ClientSecret"];
});
```

Then inject `TraktClient`, or `ITraktClientFactory` to create a client for a particular user:

```csharp
app.MapGet("/up-next", async (ITraktClientFactory trakt, TokenStore tokens, HttpContext http) => {
	using var client = trakt.CreateClient(await tokens.LoadAsync(http.User));
	client.Authentication.AccessTokenChanged += async (_, e) => await tokens.SaveAsync(http.User, e.AccessToken);
	return await client.Sync.GetUpNextAsync();
});
```

See the [dependency injection guide](https://github.com/wwarby/TraktSharp/blob/master/docs/dependency-injection.md) for more.
