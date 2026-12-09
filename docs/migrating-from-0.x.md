# Migrating from TraktSharp 0.x

TraktSharp 1.0 is a rewrite for the current Trakt API. Most apps need a few mechanical changes. This guide lists them, with the old and new names of every method that was in 0.3.

## What changed

| | 0.x | 1.0 |
|---|---|---|
| Targets | .NET Standard 2.0 | .NET Standard 2.0 and .NET 10 |
| JSON | Newtonsoft.Json | System.Text.Json |
| Creating a client | `new TraktClient()`, then `Authentication.ClientId = ...` | `new TraktClient("client-id", "client-secret")` or `new TraktClient(new TraktClientOptions { ... })` |
| Sign-in | `Auth.LoginAsync`, `OAuth.GetOAuthTokenAsync` | `Authentication` (PKCE, device flow, refresh). See [Signing in](authentication.md) |
| Results | `IEnumerable<...ResponseItem>` | Models in `TraktSharp.Models`. Paged results are `TraktPagedList<T>` with page counts |
| Cancellation | None | Every method takes a `CancellationToken` |
| Errors | Mixed | A typed `TraktException` per status code. See [Errors](errors-and-limits.md) |
| Sync and list writes | One method per item kind (`...ByMovieIdAsync`, `...ByShowIdAsync`) | One method that takes a `TraktSyncItems` with any mix of items |

## Setting up the client

```csharp
// 0.x
var client = new TraktClient();
client.Authentication.ClientId = "client-id";
client.Authentication.ClientSecret = "client-secret";
client.Authentication.CurrentOAuthAccessToken = savedToken;

// 1.0
using var client = new TraktClient(new TraktClientOptions {
	ClientId = "client-id",
	ClientSecret = "client-secret",
	AccessToken = savedToken    // a TraktAccessToken, which includes the refresh token
});
client.Authentication.AccessTokenChanged += (_, e) => Save(e.AccessToken);
```

Trakt's old username-and-password login and the "simple auth" flow no longer exist. Use the device flow or the authorization code flow instead.

## Sync writes

```csharp
// 0.x
await client.Sync.MarkWatchedByMovieIdAsync("tt0113277", TraktTextMovieIdType.Imdb);

// 1.0
await client.Sync.AddToHistoryAsync(TraktSyncItems.ForMovies(TraktSyncMovie.FromImdbId("tt0113277")));
```

The same pattern replaces every `AddTo...By...IdAsync`, `RemoveFrom...By...IdAsync`, `AddRatingBy...IdAsync` and `RemoveRatingBy...IdAsync` method.

## Renamed methods

Methods not listed here kept their names.

| 0.x | 1.0 |
|---|---|
| `Auth.LoginAsync`, `Auth.LogoutAsync` | Removed by Trakt. Use `Authentication` |
| `OAuth.GenerateDeviceCodes` | `Authentication.GetDeviceCodeAsync` |
| `OAuth.CheckDeviceCode` | `Authentication.PollDeviceTokenAsync` (polls for you) |
| `OAuth.GetOAuthTokenAsync` | `Authentication.ExchangeRedirectAsync` or `ExchangeCodeAsync` |
| `Calendars.GetPremiereShowsAsync` | `Calendars.GetSeasonPremieresAsync` |
| `Checkin.RemoveActiveCheckinAsync` | `Checkin.DeleteCheckinAsync` |
| `Comments.PostMovieCommentAsync`, `PostShowCommentAsync`, `PostEpisodeCommentAsync`, `PostListCommentAsync` | `Comments.PostCommentAsync(TraktTarget.Movie(id), ...)` and so on |
| `Comments.ReplyToCommentAsync` | `Comments.ReplyAsync` |
| `Comments.LikeCommentAsync`, `UnlikeCommentAsync` | `Comments.LikeAsync`, `UnlikeAsync` |
| `Episodes.GetUsersWatchingEpisodeAsync` | `Episodes.GetWatchingAsync` |
| `Movies.GetTrendingMoviesAsync`, `GetPopularMoviesAsync`, `GetAnticipatedMoviesAsync`, `GetBoxOfficeMoviesAsync` | `Movies.GetTrendingAsync`, `GetPopularAsync`, `GetAnticipatedAsync`, `GetBoxOfficeAsync` |
| `Movies.GetPlayedMoviesAsync`, `GetWatchedMoviesAsync`, `GetCollectedMoviesAsync` | `Movies.GetMostPlayedAsync`, `GetMostWatchedAsync`, `GetMostCollectedAsync` |
| `Movies.GetUpdatedMoviesAsync` | `Movies.GetUpdatesAsync` |
| `Movies.GetCastAndCrewAsync` | `Movies.GetPeopleAsync` |
| `Movies.GetRelatedMoviesAsync` | `Movies.GetRelatedAsync` |
| `Movies.GetUsersWatchingMovieAsync` | `Movies.GetWatchingAsync` |
| `People.GetMoviesForPersonAsync`, `GetShowsForPersonAsync` | `People.GetMovieCreditsAsync`, `GetShowCreditsAsync` |
| `Recommendations.GetRecommendedMoviesAsync`, `GetRecommendedShowsAsync` | `Recommendations.GetMoviesAsync`, `GetShowsAsync` |
| `Recommendations.DismissMovieRecommendationAsync`, `DismissShowRecommendationAsync` | `Recommendations.HideMovieAsync`, `HideShowAsync` |
| `Search.TextQueryAsync` | `Search.SearchAsync` |
| `Search.IdLookupAsync` | `Search.LookupAsync` |
| `Seasons.GetSeasonOverviewAsync` | `Seasons.GetSeasonAsync` |
| `Seasons.GetEpisodesForSeasonAsync` | `Seasons.GetEpisodesAsync` |
| `Seasons.GetUsersWatchingSeasonAsync` | `Seasons.GetWatchingAsync` |
| `Shows.*ShowsAsync` charts (`GetTrendingShowsAsync` and the rest) | The same names without `Shows`, as for movies |
| `Shows.GetCastAndCrewAsync`, `GetRelatedShowsAsync`, `GetUsersWatchingShowAsync` | `Shows.GetPeopleAsync`, `GetRelatedAsync`, `GetWatchingAsync` |
| `Sync.MarkWatchedAsync`, `MarkUnwatchedAsync` and their `By...IdAsync` forms | `Sync.AddToHistoryAsync`, `RemoveFromHistoryAsync` |
| `Sync.AddToCollection*`, `RemoveFromCollection*` | `Sync.AddToCollectionAsync`, `RemoveFromCollectionAsync` |
| `Sync.AddToWatchlist*`, `RemoveFromWatchlist*` | `Sync.AddToWatchlistAsync`, `RemoveFromWatchlistAsync` |
| `Sync.AddRating*`, `RemoveRating*` | `Sync.AddRatingsAsync`, `RemoveRatingsAsync` |
| `Sync.GetPlaybackStateAsync` | `Sync.GetPlaybackAsync` |
| `Sync.GetMoviesCollectionAsync`, `GetShowsCollectionAsync` | `Sync.GetCollectionAsync(TraktCollectionType.Movies)` and so on |
| `Sync.GetWatchedMoviesAsync`, `GetWatchedShowsAsync` | `Sync.GetWatchedAsync(TraktMediaKind.Movies)` and so on |
| `Sync.GetMovieRatingsAsync` and the other `Get...RatingsAsync` | `Sync.GetRatingsAsync(TraktSyncType.Movies)` and so on |
| `Sync.GetWatchlistMoviesAsync` and the other `GetWatchlist...Async` | `Sync.GetWatchlistAsync(TraktSyncType.Movies)` and so on |
| `Users.GetUserAsync` | `Users.GetProfileAsync` |
| `Users.GetCurrentlyWatchingAsync` | `Users.GetWatchingAsync` |
| `Users.GetActivitiesAsync`, `GetFriendActivitiesAsync` | `Users.GetSocialActivityAsync` |
| `Users.GetMoviesHistoryAsync`, `GetEpisodesHistoryAsync` | `Users.GetHistoryAsync(id, TraktSyncType.Movies)` and so on |
| `Users.GetMoviesCollectionAsync`, `GetShowsCollectionAsync` | `Users.GetCollectionAsync(id, TraktMediaKind.Movies)` and so on |
| `Users.Get...RatingsAsync`, `GetWatchlist...Async`, `GetWatched...Async` | `Users.GetRatingsAsync`, `GetWatchlistAsync`, `GetWatchedAsync` with a type |
| `Users.AddToList*`, `RemoveFromList*` | `Users.AddListItemsAsync`, `RemoveListItemsAsync` |

## New in 1.0

Everything Trakt has added since 2019 is covered, including favorites, smart lists, notes, comment reactions, hidden and dropped items, media charts, awards, "where to watch", saved filters, hot release calendars, up next, studios, sentiments and videos. See the [README](../README.md) for the full list of modules.
