using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>
///     Check in to a movie or episode when the user says they are watching it. For automatic tracking from a media
///     player, use <see cref="TraktScrobbleModule" /> instead.
/// </summary>
public sealed class TraktCheckinModule : TraktModule {

	internal TraktCheckinModule(TraktClient client) : base(client) { }

	/// <summary>
	///     Checks the signed-in user in to a movie. Requires OAuth. If a check-in is already in progress this throws
	///     <see cref="Exceptions.TraktConflictException" />, whose <c>ExpiresAt</c> says when it ends.
	/// </summary>
	/// <param name="movie">The movie, for example <c>TraktMovie.FromTraktId(1)</c>.</param>
	/// <param name="message">A message for sharing. Defaults to the user's setting.</param>
	/// <param name="sharing">Where to share. Defaults to the user's settings.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktCheckinResult> CheckinMovieAsync(TraktMovie movie, string? message = null, TraktSharing? sharing = null, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktCheckinResult>(TraktRequest.Post(Required, "checkin").WithBody(new Dictionary<string, object?> { ["movie"] = movie ?? throw new ArgumentNullException(nameof(movie)), ["message"] = message, ["sharing"] = sharing }), cancellationToken);

	/// <summary>
	///     Checks the signed-in user in to an episode. Requires OAuth. Identify the episode by its IDs, or by
	///     <c>TraktEpisode.FromNumber(season, number)</c> together with the show.
	/// </summary>
	/// <param name="episode">The episode.</param>
	/// <param name="show">The show, when the episode is identified by its numbers.</param>
	/// <param name="message">A message for sharing. Defaults to the user's setting.</param>
	/// <param name="sharing">Where to share. Defaults to the user's settings.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktCheckinResult> CheckinEpisodeAsync(TraktEpisode episode, TraktShow? show = null, string? message = null, TraktSharing? sharing = null, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktCheckinResult>(TraktRequest.Post(Required, "checkin").WithBody(new Dictionary<string, object?> { ["episode"] = episode ?? throw new ArgumentNullException(nameof(episode)), ["show"] = show, ["message"] = message, ["sharing"] = sharing }), cancellationToken);

	/// <summary>Removes any active check-in. The elapsed time is saved as paused playback. Requires OAuth.</summary>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task DeleteCheckinAsync(CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Delete(Required, "checkin"), cancellationToken);

}
