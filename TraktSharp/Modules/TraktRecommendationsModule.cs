using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>Personal recommendations for the signed-in user. All methods require OAuth.</summary>
public sealed class TraktRecommendationsModule : TraktModule {

	internal TraktRecommendationsModule(TraktClient client) : base(client) { }

	/// <summary>Gets movie recommendations for the signed-in user.</summary>
	/// <param name="limit">How many to return, up to 100.</param>
	/// <param name="ignoreCollected">Leave out movies the user has collected.</param>
	/// <param name="ignoreWatchlisted">Leave out movies on the user's watchlist.</param>
	/// <param name="watchWindow">Leave out items watched within this many recent plays.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters, including <c>Theme</c>.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktRecommendedMovie>> GetMoviesAsync(int limit = 10, bool? ignoreCollected = null, bool? ignoreWatchlisted = null, int? watchWindow = null, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktRecommendedMovie>(Build("movies", limit, ignoreCollected, ignoreWatchlisted, watchWindow, extended, filters), cancellationToken);

	/// <summary>Gets show recommendations for the signed-in user.</summary>
	/// <param name="limit">How many to return, up to 100.</param>
	/// <param name="ignoreCollected">Leave out shows the user has collected.</param>
	/// <param name="ignoreWatchlisted">Leave out shows on the user's watchlist.</param>
	/// <param name="watchWindow">Leave out items watched within this many recent plays.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters, including <c>Theme</c>.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktRecommendedShow>> GetShowsAsync(int limit = 10, bool? ignoreCollected = null, bool? ignoreWatchlisted = null, int? watchWindow = null, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktRecommendedShow>(Build("shows", limit, ignoreCollected, ignoreWatchlisted, watchWindow, extended, filters), cancellationToken);

	/// <summary>Hides a movie from future recommendations.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task HideMovieAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Delete(Required, "recommendations/movies/{0}", id), cancellationToken);

	/// <summary>Hides a show from future recommendations.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task HideShowAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Delete(Required, "recommendations/shows/{0}", id), cancellationToken);

	private static TraktRequest Build(string kind, int limit, bool? ignoreCollected, bool? ignoreWatchlisted, int? watchWindow, TraktExtended extended, TraktMediaFilters? filters) {
		if (limit < 1) {
			throw new ArgumentOutOfRangeException(nameof(limit), limit, "Limit must be at least 1.");
		}

		return TraktRequest.Get(Required, "recommendations/" + kind)
			.Extended(extended)
			.Filters(filters)
			.Param("limit", limit)
			.Param("ignore_collected", ignoreCollected)
			.Param("ignore_watchlisted", ignoreWatchlisted)
			.Param("watch_window", watchWindow);
	}

}
