# Scrobbling and check-ins

Media players and watch-tracking apps tell Trakt what the user is watching in one of two ways.

- **Scrobbling** reports real playback: start, pause and stop, with how far through the user is. Use it when your app plays the video, or can see what a player is doing.
- **Check-ins** say "I'm watching this now" without tracking playback. Use them for things like a cinema visit or live TV.

Both need a signed-in user.

## Scrobbling

Call `Start...` when playback starts or resumes, `Pause...` when it pauses, and `Stop...` when it stops or ends. Send progress as a percentage from 0 to 100.

```csharp
var movie = TraktMovie.FromImdbId("tt1856101");

await trakt.Scrobble.StartMovieAsync(movie, progress: 0);
// ...the user pauses at 41%
await trakt.Scrobble.PauseMovieAsync(movie, progress: 41.2);
// ...playback resumes
await trakt.Scrobble.StartMovieAsync(movie, progress: 41.2);
// ...the credits roll
var result = await trakt.Scrobble.StopMovieAsync(movie, progress: 96);

// "scrobble" means Trakt added a play to the user's history. "pause" means it saved the position.
Console.WriteLine(result.Action);
```

How Trakt treats `Stop` depends on progress:

| Progress | Trakt |
|---|---|
| 80% or more | Marks it watched and adds it to history |
| 1% to 79% | Saves it as paused, so the user can resume. It appears in `Sync.GetPlaybackAsync` |
| Below 1% | Ignores it |

For episodes, pass the episode and its show. You can identify the episode by its own ID, or by season and number within the show:

```csharp
await trakt.Scrobble.StartEpisodeAsync(
	TraktEpisode.FromNumber(season: 2, number: 5),
	progress: 0,
	show: TraktShow.FromTvdbId(121361));
```

### Resuming playback

To offer "resume from where you left off", read the user's paused items, and remove them once you have used them:

```csharp
foreach (var paused in await trakt.Sync.GetPlaybackAsync(TraktSyncType.Movies)) {
	Console.WriteLine($"{paused.Movie?.Title}: {paused.Progress:0}% at {paused.PausedAt}");
}

await trakt.Sync.RemovePlaybackAsync(playbackId);
```

### Scrobbling from a media player

- Send `Start` again after seeking, so Trakt has the new position.
- Don't send updates every few seconds. Start, pause and stop are enough, and Trakt rate-limits writes.
- A 409 (`TraktConflictException`) on `Stop` means Trakt already scrobbled this item in the last hour. It is safe to ignore.

## Check-ins

```csharp
try {
	await trakt.Checkin.CheckinMovieAsync(TraktMovie.FromSlug("dune-part-two-2024"), message: "Opening night!");
} catch (TraktConflictException ex) {
	// The user is already checked in to something
	Console.WriteLine($"Already checked in until {ex.ExpiresAt}");
}

// Cancel the active check-in
await trakt.Checkin.DeleteCheckinAsync();
```

A check-in lasts for the movie or episode's runtime, then Trakt adds it to the user's history. `TraktSharing` can share the check-in to the user's connected social accounts.
