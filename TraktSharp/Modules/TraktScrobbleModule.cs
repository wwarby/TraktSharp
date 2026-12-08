using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>
///     Scrobbling: tell Trakt what a media player is playing. Call start when playback starts or resumes, pause when it
///     pauses, and stop when it stops. Stopping at 80% or more marks the item as watched; below that, progress is saved
///     as paused playback. All methods require OAuth.
/// </summary>
public sealed class TraktScrobbleModule : TraktModule {

	internal TraktScrobbleModule(TraktClient client) : base(client) { }

	/// <summary>Starts or resumes watching a movie.</summary>
	/// <param name="movie">The movie.</param>
	/// <param name="progress">Progress, from 0 to 100.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktScrobbleResult> StartMovieAsync(TraktMovie movie, double progress, CancellationToken cancellationToken = default) => Send("start", "movie", movie, null, progress, cancellationToken);

	/// <summary>Pauses a movie.</summary>
	/// <param name="movie">The movie.</param>
	/// <param name="progress">Progress, from 0 to 100.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktScrobbleResult> PauseMovieAsync(TraktMovie movie, double progress, CancellationToken cancellationToken = default) => Send("pause", "movie", movie, null, progress, cancellationToken);

	/// <summary>Stops a movie. At 80% or more it is marked as watched.</summary>
	/// <param name="movie">The movie.</param>
	/// <param name="progress">Progress, from 0 to 100.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktScrobbleResult> StopMovieAsync(TraktMovie movie, double progress, CancellationToken cancellationToken = default) => Send("stop", "movie", movie, null, progress, cancellationToken);

	/// <summary>Starts or resumes watching an episode.</summary>
	/// <param name="episode">The episode, by IDs, or by numbers together with <paramref name="show" />.</param>
	/// <param name="progress">Progress, from 0 to 100.</param>
	/// <param name="show">The show, when the episode is identified by its numbers.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktScrobbleResult> StartEpisodeAsync(TraktEpisode episode, double progress, TraktShow? show = null, CancellationToken cancellationToken = default) => Send("start", "episode", episode, show, progress, cancellationToken);

	/// <summary>Pauses an episode.</summary>
	/// <param name="episode">The episode.</param>
	/// <param name="progress">Progress, from 0 to 100.</param>
	/// <param name="show">The show, when the episode is identified by its numbers.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktScrobbleResult> PauseEpisodeAsync(TraktEpisode episode, double progress, TraktShow? show = null, CancellationToken cancellationToken = default) => Send("pause", "episode", episode, show, progress, cancellationToken);

	/// <summary>Stops an episode. At 80% or more it is marked as watched.</summary>
	/// <param name="episode">The episode.</param>
	/// <param name="progress">Progress, from 0 to 100.</param>
	/// <param name="show">The show, when the episode is identified by its numbers.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktScrobbleResult> StopEpisodeAsync(TraktEpisode episode, double progress, TraktShow? show = null, CancellationToken cancellationToken = default) => Send("stop", "episode", episode, show, progress, cancellationToken);

	private Task<TraktScrobbleResult> Send(string action, string key, object item, TraktShow? show, double progress, CancellationToken cancellationToken) {
		if (item == null) {
			throw new ArgumentNullException(key);
		}

		if (progress < 0 || progress > 100) {
			throw new ArgumentOutOfRangeException(nameof(progress), progress, "Progress must be between 0 and 100.");
		}

		var body = new Dictionary<string, object?> { [key] = item, ["show"] = show, ["progress"] = progress };
		return Http.SendAsync<TraktScrobbleResult>(TraktRequest.Post(Required, "scrobble/{0}", action).WithBody(body), cancellationToken);
	}

}
