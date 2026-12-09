# TraktSharp

A complete, modern .NET client for the [Trakt API](https://developer.trakt.tv). It covers every public endpoint, including movies, shows, sync, scrobbling, lists and sign-in.

[![CI](https://github.com/wwarby/TraktSharp/actions/workflows/ci.yml/badge.svg)](https://github.com/wwarby/TraktSharp/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/TraktSharp.NetStandard2.svg)](https://www.nuget.org/packages/TraktSharp.NetStandard2)

TraktSharp is not affiliated with Trakt. Please don't contact Trakt for support with this library.

## Features

- **The whole API.** Movies, shows, seasons, episodes, people, search, calendars, check-in, scrobble, comments and reactions, lists, smart lists, notes, media charts, recommendations, sync, users, awards, watch now and reference data. The endpoint list comes from [Trakt's official API contracts](https://github.com/trakt/trakt-api), and a test checks every method against them.
- **Sign-in done right.** Authorization code with PKCE and state checks, the device flow for TVs and command-line tools, and tokens that refresh automatically, with an event you can use to save them.
- **Resilient.** It retries rate limits (using `Retry-After`) and transient server errors with backoff. Every error status has a typed exception carrying the details you need.
- **Modern .NET.** Async with cancellation throughout, a single pooled `HttpClient` (or your own), System.Text.Json, nullable annotations and XML docs. Targets .NET Standard 2.0 and .NET 10.
- **Dependency injection.** `TraktSharp.NetStandard2.Extensions.DependencyInjection` registers clients with `IHttpClientFactory` for ASP.NET Core and worker apps.
- **Tested against Trakt's own contracts.** About 1,000 tests check every route, query parameter and model field name against Trakt's official API definitions.
- **Paging that works.** Paged results tell you the page, page count and item count, and `TraktPaging` can walk every page for you.

## Install

```
dotnet add package TraktSharp.NetStandard2
```

The package ID keeps its old name so existing users get the update, but it targets .NET Standard 2.0 and .NET 10. (The plain `TraktSharp` ID on NuGet is a different, unrelated library.)

For ASP.NET Core and other apps that use dependency injection, also add `TraktSharp.NetStandard2.Extensions.DependencyInjection`. See [the guide](docs/dependency-injection.md).

## Guides

- [Signing in](docs/authentication.md)
- [Syncing a user's library](docs/syncing.md)
- [Scrobbling and check-ins](docs/scrobbling.md)
- [Errors, rate limits and retries](docs/errors-and-limits.md)
- [Images](docs/images.md)
- [Dependency injection](docs/dependency-injection.md)
- [Migrating from 0.x](docs/migrating-from-0.x.md)

## Quick start

Create an app at [app.trakt.tv/settings/apps/api](https://app.trakt.tv/settings/apps/api) to get a Client ID and secret.

```csharp
using TraktSharp;
using TraktSharp.Models;

using var trakt = new TraktClient("your-client-id", "your-client-secret");

var trending = await trakt.Movies.GetTrendingAsync(TraktExtended.Full, limit: 10);
foreach (var item in trending) {
	Console.WriteLine($"{item.Watchers} watching {item.Movie!.Title}");
}

Console.WriteLine($"Page {trending.Page} of {trending.PageCount}");
```

## Signing in

### Device flow (TVs, consoles, command-line tools)

```csharp
var code = await trakt.Authentication.GetDeviceCodeAsync();
Console.WriteLine($"Open {code.VerificationUrl} and enter {code.UserCode}");
var token = await trakt.Authentication.PollDeviceTokenAsync(code);
```

### Authorization code with PKCE (desktop, mobile and web apps)

```csharp
var trakt = new TraktClient(new TraktClientOptions {
	ClientId = "your-client-id",
	RedirectUri = "myapp://callback"
});

var request = trakt.Authentication.CreateAuthorizationRequest();
// Open request.AuthorizationUri in a browser. When Trakt redirects back:
var token = await trakt.Authentication.ExchangeRedirectAsync(redirectUri, request);
```

`ExchangeRedirectAsync` checks the `state` value and sends the PKCE verifier for you.

### Keeping users signed in

Access tokens last three months. TraktSharp refreshes them before they expire, and once more if Trakt rejects one. Trakt refresh tokens can only be used once, so save the token every time it changes:

```csharp
trakt.Authentication.AccessTokenChanged += (_, e) => store.Save(e.AccessToken);

// Next time:
trakt.Authentication.AccessToken = store.Load();
```

`TraktAccessToken` serializes with any JSON library.

## Examples

```csharp
// Search, or look up an IMDb ID
var results = await trakt.Search.SearchAsync("blade runner", TraktSearchType.Movie | TraktSearchType.Show);
var byImdb = await trakt.Search.LookupAsync(TraktIdType.Imdb, "tt1856101");

// Mark things watched
await trakt.Sync.AddToHistoryAsync(new TraktSyncItems {
	Movies = [new TraktSyncMovie { Ids = new TraktMovieIds { Imdb = "tt1856101" }, WatchedAt = DateTimeOffset.UtcNow }],
	Shows = [new TraktSyncShow { Ids = new TraktShowIds { Tvdb = 121361 }, Seasons = [TraktSyncSeason.FromNumber(1, 1, 2, 3)] }]
});

// Scrobble from a media player
await trakt.Scrobble.StartEpisodeAsync(TraktEpisode.FromNumber(season: 1, number: 1), progress: 0, show: TraktShow.FromTvdbId(121361));

// Up next for the signed-in user
var upNext = await trakt.Sync.GetUpNextAsync();

// Every page of a user's history
await foreach (var play in TraktPaging.EnumerateAllAsync(page => trakt.Users.GetHistoryAsync("me", page: page, limit: 100))) {
	Console.WriteLine(play.Movie?.Title ?? play.Episode?.Title);
}

// Sync efficiently: check what changed first
var activity = await trakt.Sync.GetLastActivitiesAsync();
```

See [`samples/TraktSharp.Samples.Console`](samples/TraktSharp.Samples.Console/Program.cs) for a complete runnable app.

## Errors

Every failed call throws a `TraktException` subclass with the status code, Trakt's error message, and the request and response.

| Status | Exception | Extra details |
|---|---|---|
| 400 | `TraktBadRequestException` | |
| 401 | `TraktUnauthorizedException` | |
| 403 | `TraktForbiddenException` | |
| 404 | `TraktNotFoundException` | |
| 409 | `TraktConflictException` | `ExpiresAt` for an active check-in |
| 420 | `TraktAccountLimitExceededException` | |
| 423 | `TraktLockedUserAccountException` | |
| 426 | `TraktVipRequiredException` | `UpgradeUri` |
| 429 | `TraktRateLimitExceededException` | `RetryAfter`, `RateLimit` |
| 5xx | `TraktServerException` | |

Rate limits and GET server errors are retried first. To change that, set `MaxRetries`, `RetryBaseDelay` and `MaxRetryDelay` on `TraktClientOptions`.

## Configuration

| Option | Default | |
|---|---|---|
| `ApiBaseUri` | `TraktEnvironment.Production` | Use `Staging` for testing, or `Premium` for apps Trakt has approved for the premium host |
| `UserAgent` | `TraktSharp/{version}` | Trakt asks apps to identify themselves |
| `AutoRefreshToken` | `true` | |
| `SendTokenWhenOptional` | `true` | Personalizes public endpoints, such as hiding watched items |
| `MaxRetries` | `3` | |
| `Timeout` | 100 seconds | Applies to the client's own `HttpClient` |

To use `IHttpClientFactory`, a proxy or your own handlers, pass an `HttpClient` to the constructor: `new TraktClient(options, httpClient)`. The `BeforeRequest` and `AfterRequest` events let you log every call.

## Upgrading from 0.x

1.0 is a rewrite, and most code needs small changes. [Migrating from 0.x](docs/migrating-from-0.x.md) lists every renamed method. In short:

- Every method is async, ends in `Async`, and takes a `CancellationToken`.
- Results are plain models in `TraktSharp.Models`. Paged results are `TraktPagedList<T>`.
- Sign-in uses `trakt.Authentication` with PKCE or the device flow. The old login and "simple auth" endpoints no longer exist on Trakt.
- Newtonsoft.Json is gone. Models use System.Text.Json, and any fields Trakt adds later appear in `AdditionalData`.
- The WPF example has been replaced by a cross-platform console sample.

## What's not included

A few endpoints in Trakt's API definitions exist only for Trakt's own apps and website, so TraktSharp leaves them out: Younify streaming connections, the Trakt team page, media-server sync jobs (`users/syncs`), smart list drafts, recording recent searches, and the month and year in review pages (the year in review persona is included). Everything else is covered. If you need one of these, open an issue.

## Building

```
dotnet build TraktSharp.slnx
dotnet test TraktSharp.Tests
```

The tests check TraktSharp against `TraktSharp.Tests/Contracts/routes.txt` and `fields.txt`, which come from [Trakt's API definitions](https://github.com/trakt/trakt-api). When Trakt changes its API, refresh them with `tools/contracts/update.sh <path to a trakt-api clone>` and fix whatever the tests report. See [CONTRIBUTING.md](CONTRIBUTING.md).

### Live smoke test

The unit tests run offline. To check TraktSharp against the real API, run the live smoke test with your API app's Client ID. It calls every read-only method, refuses to send anything that could change your account, and writes `live-smoke-report.md` listing failures and any fields Trakt returns that TraktSharp doesn't model yet.

```
export TRAKT_CLIENT_ID=...   # and TRAKT_CLIENT_SECRET, only if your app has one
dotnet run --project tools/TraktSharp.LiveSmoke -- --sign-in
```

Leave out `--sign-in` to test only the public methods. The token is saved to `~/.traktsharp/smoke-token.json`.

## License

[MIT](LICENSE)
