# Images

Trakt returns image URLs for movies, shows, seasons, episodes, people and lists. They come with `TraktExtended.Full` on most endpoints, or `TraktExtended.Images` on a few older ones.

```csharp
var movie = await trakt.Movies.GetMovieAsync("tron-legacy-2010", TraktExtended.Full);

Uri? poster = movie.Images?.FirstPoster;
Uri? backdrop = movie.Images?.FirstFanart;
```

Each `TraktImages` property (`Poster`, `Fanart`, `Logo`, `Clearart`, `Banner`, `Thumb`, `Screenshot`, `Headshot`) is a list of URLs, best first. Trakt sends them without `https://`. The `First...` helpers and `TraktImages.ToUri(url)` turn them into absolute URIs.

Episodes have `Screenshot`, people have `Headshot`, and lists have `Posters`, a collage of the posters of the list's items.

## Using them

Trakt's [API use policy](https://developer.trakt.tv/docs/images) requires apps to cache images, in the app or on your own server. Loading them straight from Trakt's CDN (hotlinking) isn't allowed and gets blocked.

Add `TraktExtended.Colors` to get each poster's dominant colours, which are useful for placeholders while an image loads.
