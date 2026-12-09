# Syncing a user's library

The `Sync` module reads and changes the signed-in user's history, collection, ratings, watchlist, favorites and playback progress. `Users` has read-only versions of most of these for any user whose profile is public.

## Sending items

Methods that add or remove things take a `TraktSyncItems`. Identify each movie, show, season or episode by any ID Trakt knows: Trakt, slug, IMDb, TMDB or TVDB.

```csharp
var result = await trakt.Sync.AddToHistoryAsync(new TraktSyncItems {
	Movies = [
		new TraktSyncMovie { Ids = new TraktMovieIds { Imdb = "tt1856101" }, WatchedAt = DateTimeOffset.UtcNow }
	],
	Shows = [
		// Seasons 1 and 2 of a show, episodes 1-3 of season 3
		new TraktSyncShow {
			Ids = new TraktShowIds { Tvdb = 121361 },
			Seasons = [TraktSyncSeason.FromNumber(1), TraktSyncSeason.FromNumber(2), TraktSyncSeason.FromNumber(3, 1, 2, 3)]
		}
	]
});

Console.WriteLine($"Added {result.Added?.Movies} movies and {result.Added?.Episodes} episodes");
if (result.NotFound?.Movies?.Count > 0) {
	Console.WriteLine("Some movies weren't found on Trakt");
}
```

Shortcuts such as `TraktSyncItems.ForMovies(TraktSyncMovie.FromImdbId("tt1856101"))` cover the common one-type case.

The same shape works for `AddToCollectionAsync` (with optional media details such as `MediaType`, `Resolution` and `Audio`), `AddRatingsAsync` (set `Rating` from 1 to 10), `AddToWatchlistAsync`, `AddToFavoritesAsync` and their `Remove...` counterparts.

To remove specific plays from history, use their history IDs: `RemoveFromHistoryAsync(TraktSyncItems.ForHistoryIds(123, 456))`.

### Watched dates

`WatchedAt`, `CollectedAt` and `RatedAt` take a `TraktActionDate`. A `DateTimeOffset` converts to it automatically. You can also use `TraktActionDate.Now`, `TraktActionDate.Released` (the item's release date) or `TraktActionDate.Unknown` (watched at some point, date unknown).

## Reading

```csharp
// Everything the user has watched, with play counts
var movies = await trakt.Sync.GetWatchedAsync(TraktMediaKind.Movies);

// History is paged: fetch it all
var plays = await TraktPaging.ToListAsync(page => trakt.Sync.GetHistoryAsync(page: page, limit: 100));

// Shows the user is part-way through, with the next episode to watch
var upNext = await trakt.Sync.GetUpNextAsync();
```

## Syncing efficiently

If your app keeps its own copy of a user's library, don't download everything every time. Call `GetLastActivitiesAsync` first. It returns the last time each kind of data changed, and you only need to fetch the parts that changed since your last sync.

```csharp
var activity = await trakt.Sync.GetLastActivitiesAsync();

if (activity.Movies?.WatchedAt > saved.MoviesWatchedAt) {
	var watched = await trakt.Sync.GetWatchedAsync(TraktMediaKind.Movies);
	// update your copy...
}

if (activity.Episodes?.WatchedAt > saved.EpisodesWatchedAt) {
	// Only fetch history since the last sync
	var newPlays = await TraktPaging.ToListAsync(page =>
		trakt.Sync.GetHistoryAsync(TraktSyncType.Episodes, startAt: saved.EpisodesWatchedAt, page: page, limit: 100));
}

saved.Update(activity);
```

Trakt asks apps to sync this way, and it is much faster for users with large libraries.

## Hidden items and dropped shows

`Users.GetHiddenItemsAsync`, `AddHiddenItemsAsync` and `RemoveHiddenItemsAsync` manage the items a user has hidden from progress, recommendations, calendars and so on. `TraktHiddenSection.Dropped` holds shows the user has stopped watching.
