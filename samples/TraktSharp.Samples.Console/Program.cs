// TraktSharp console sample.
//
// 1. Create an app at https://app.trakt.tv/settings/apps/api (any redirect URI works for the device flow).
// 2. Set TRAKT_CLIENT_ID and TRAKT_CLIENT_SECRET.
// 3. dotnet run --project samples/TraktSharp.Samples.Console
//
// The first run signs you in with a device code. The token is saved next to the app and refreshed automatically.

using System.Text.Json;
using TraktSharp;
using TraktSharp.Authentication;
using TraktSharp.Exceptions;
using TraktSharp.Models;

var clientId = Environment.GetEnvironmentVariable("TRAKT_CLIENT_ID");
if (string.IsNullOrWhiteSpace(clientId)) {
	Console.Error.WriteLine("Set TRAKT_CLIENT_ID (and TRAKT_CLIENT_SECRET) to your Trakt app's credentials.");
	return 1;
}

var tokenFile = Path.Combine(AppContext.BaseDirectory, "trakt-token.json");
using var trakt = new TraktClient(new TraktClientOptions {
	ClientId = clientId,
	ClientSecret = Environment.GetEnvironmentVariable("TRAKT_CLIENT_SECRET"),
	UserAgent = "TraktSharp.Samples.Console/1.0",
	AccessToken = File.Exists(tokenFile) ? JsonSerializer.Deserialize<TraktAccessToken>(File.ReadAllText(tokenFile)) : null
});

// Save the token whenever it changes, including automatic refreshes. Trakt refresh tokens are single-use.
trakt.Authentication.AccessTokenChanged += (_, e) => {
	if (e.AccessToken == null) {
		File.Delete(tokenFile);
	} else {
		File.WriteAllText(tokenFile, JsonSerializer.Serialize(e.AccessToken));
	}
};

using var cancel = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => {
	e.Cancel = true;
	cancel.Cancel();
};

try {
	// Public data needs only the client ID.
	Console.WriteLine("Trending movies right now:");
	var trending = await trakt.Movies.GetTrendingAsync(limit: 5, cancellationToken: cancel.Token);
	foreach (var item in trending) {
		Console.WriteLine($"  {item.Watchers,4} watching  {item.Movie?.Title} ({item.Movie?.Year})");
	}

	Console.WriteLine($"  ...{trending.ItemCount} trending in total.");
	Console.WriteLine();

	if (!trakt.Authentication.IsAuthenticated) {
		var code = await trakt.Authentication.GetDeviceCodeAsync(cancel.Token);
		Console.WriteLine($"To sign in, open {code.VerificationUrl} and enter {code.UserCode}");
		Console.WriteLine("Waiting for you to approve...");
		await trakt.Authentication.PollDeviceTokenAsync(code, cancel.Token);
		Console.WriteLine();
	}

	var me = await trakt.Users.GetSettingsAsync(cancellationToken: cancel.Token);
	Console.WriteLine($"Signed in as {me.User?.Username}{(me.User?.Vip == true ? " (VIP)" : string.Empty)}.");

	var stats = await trakt.Users.GetStatsAsync("me", cancel.Token);
	Console.WriteLine($"You've watched {stats.Movies?.Watched ?? 0} movies and {stats.Episodes?.Watched ?? 0} episodes.");
	Console.WriteLine();

	Console.WriteLine("Up next:");
	var upNext = await trakt.Sync.GetUpNextAsync(limit: 5, cancellationToken: cancel.Token);
	foreach (var show in upNext) {
		var next = show.Progress?.NextEpisode;
		Console.WriteLine(next == null
			? $"  {show.Show?.Title}"
			: $"  {show.Show?.Title}  S{next.Season:00}E{next.Number:00} {next.Title}");
	}

	if (upNext.Count == 0) {
		Console.WriteLine("  Nothing in progress.");
	}

	Console.WriteLine();
	Console.Write("Search for a movie or show (or press Enter to quit): ");
	var query = Console.ReadLine();
	if (!string.IsNullOrWhiteSpace(query)) {
		var results = await trakt.Search.SearchAsync(query, TraktSearchType.Movie | TraktSearchType.Show, limit: 10, cancellationToken: cancel.Token);
		foreach (var result in results) {
			var title = result.Movie?.Title ?? result.Show?.Title;
			var year = result.Movie?.Year ?? result.Show?.Year;
			Console.WriteLine($"  [{result.Type}] {title} ({year})");
		}
	}

	return 0;
} catch (TraktDeviceAuthorizationException ex) {
	Console.Error.WriteLine($"Sign-in failed: {ex.Message}");
} catch (TraktRateLimitExceededException ex) {
	Console.Error.WriteLine($"Rate limited by Trakt. Try again in {ex.RetryAfter?.TotalSeconds ?? 60:0} seconds.");
} catch (TraktException ex) {
	Console.Error.WriteLine($"Trakt returned {(int) ex.StatusCode}: {ex.Message}");
} catch (OperationCanceledException) {
	Console.Error.WriteLine("Cancelled.");
}

return 1;
