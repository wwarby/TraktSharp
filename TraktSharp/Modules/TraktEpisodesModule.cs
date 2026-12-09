using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>Episodes of a show.</summary>
public sealed class TraktEpisodesModule : TraktModule {

	internal TraktEpisodesModule(TraktClient client) : base(client) { }

	/// <summary>Gets an episode.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="episode">The episode number.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktEpisode> GetEpisodeAsync(string showId, int season, int episode, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktEpisode>(TraktRequest.Get(None, "shows/{0}/seasons/{1}/episodes/{2}", showId, season, episode).Extended(extended), cancellationToken);

	/// <summary>Gets translations for a episode.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="episode">The episode number.</param>
	/// <param name="language">A two-letter language code, or <c>null</c> for all languages.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktTranslation>> GetTranslationsAsync(string showId, int season, int episode, string? language = null, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktTranslation>(TraktRequest.Get(None, "shows/{0}/seasons/{1}/episodes/{2}/translations", showId, season, episode).Param("language", language), cancellationToken);

	/// <summary>Gets top-level comments on a episode.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="episode">The episode number.</param>
	/// <param name="sort">How to sort. Defaults to newest.</param>
	/// <param name="language">Only comments in this two-letter language code.</param>
	/// <param name="extended">Extra information about the authors.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktComment>> GetCommentsAsync(string showId, int season, int episode, TraktCommentSort sort = TraktCommentSort.Newest, string? language = null, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktComment>(TraktRequest.Get(Optional, "shows/{0}/seasons/{1}/episodes/{2}/comments/{3}", showId, season, episode, sort).Param("language", language).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets lists that contain a episode.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="episode">The episode number.</param>
	/// <param name="type">Which lists. Defaults to personal.</param>
	/// <param name="sort">How to sort. Defaults to popular.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktList>> GetListsAsync(string showId, int season, int episode, TraktListType type = TraktListType.Personal, TraktListSort sort = TraktListSort.Popular, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktList>(TraktRequest.Get(None, "shows/{0}/seasons/{1}/episodes/{2}/lists/{3}/{4}", showId, season, episode, type, sort).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets the cast and crew of a episode.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="episode">The episode number.</param>
	/// <param name="extended">Use <see cref="TraktExtended.Images" /> for headshots and <see cref="TraktExtended.GuestStars" /> for guest stars.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktCredits> GetPeopleAsync(string showId, int season, int episode, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktCredits>(TraktRequest.Get(None, "shows/{0}/seasons/{1}/episodes/{2}/people", showId, season, episode).Extended(extended), cancellationToken);

	/// <summary>Gets ratings for a episode.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="episode">The episode number.</param>
	/// <param name="includeExternal">Also include ratings from external sources.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktRatings> GetRatingsAsync(string showId, int season, int episode, bool includeExternal = false, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktRatings>(TraktRequest.Get(None, "shows/{0}/seasons/{1}/episodes/{2}/ratings", showId, season, episode).Extended(includeExternal ? TraktExtended.All : TraktExtended.None), cancellationToken);

	/// <summary>Gets community stats for a episode.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="episode">The episode number.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktStats> GetStatsAsync(string showId, int season, int episode, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktStats>(TraktRequest.Get(None, "shows/{0}/seasons/{1}/episodes/{2}/stats", showId, season, episode), cancellationToken);

	/// <summary>Gets the users watching a episode right now.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="episode">The episode number.</param>
	/// <param name="extended">Use <see cref="TraktExtended.Full" /> for full profiles.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktUser>> GetWatchingAsync(string showId, int season, int episode, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktUser>(TraktRequest.Get(None, "shows/{0}/seasons/{1}/episodes/{2}/watching", showId, season, episode).Extended(extended), cancellationToken);

	/// <summary>Gets videos for a episode.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="episode">The episode number.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktVideo>> GetVideosAsync(string showId, int season, int episode, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktVideo>(TraktRequest.Get(None, "shows/{0}/seasons/{1}/episodes/{2}/videos", showId, season, episode), cancellationToken);

	/// <summary>Gets where to watch an episode, by country.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="episode">The episode number.</param>
	/// <param name="country">A two-letter country code, or <c>null</c> for all countries.</param>
	/// <param name="links">Extra deep link types to include.</param>
	/// <param name="includeStreamingRanks">Include streaming chart ranks.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <remarks>Limited Access: Trakt only serves this to Premium or specially approved API apps. Other apps get a <see cref="TraktSharp.Exceptions.TraktForbiddenException" />.</remarks>
	public Task<IReadOnlyDictionary<string, TraktWatchNowCountry>> GetWatchNowAsync(string showId, int season, int episode, string? country = null, TraktWatchNowLinks links = TraktWatchNowLinks.None, bool includeStreamingRanks = false, CancellationToken cancellationToken = default) =>
		TraktWatchNowModule.GetWatchNowAsync(Http, "shows/{0}/seasons/{1}/episodes/{2}/watchnow", new object[] { showId, season, episode }, country, links, includeStreamingRanks, cancellationToken);

	/// <summary>Reports a problem with a episode. Requires OAuth.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="episode">The episode number.</param>
	/// <param name="reason">The reason.</param>
	/// <param name="message">More detail.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task ReportAsync(string showId, int season, int episode, TraktReportReason reason, string? message = null, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Post(Required, "shows/{0}/seasons/{1}/episodes/{2}/report", showId, season, episode).WithBody(new TraktReport { Reason = reason, Message = message }), cancellationToken);

	/// <summary>Gets where to watch an episode, by the episode's Trakt ID.</summary>
	/// <param name="episodeTraktId">The episode's Trakt ID.</param>
	/// <param name="country">A two-letter country code, or <c>null</c> for all countries.</param>
	/// <param name="links">Extra deep link types to include.</param>
	/// <param name="includeStreamingRanks">Include streaming chart ranks.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <remarks>Limited Access: Trakt only serves this to Premium or specially approved API apps. Other apps get a <see cref="TraktSharp.Exceptions.TraktForbiddenException" />.</remarks>
	public Task<IReadOnlyDictionary<string, TraktWatchNowCountry>> GetWatchNowAsync(long episodeTraktId, string? country = null, TraktWatchNowLinks links = TraktWatchNowLinks.None, bool includeStreamingRanks = false, CancellationToken cancellationToken = default) =>
		TraktWatchNowModule.GetWatchNowAsync(Http, "episodes/{0}/watchnow", new object[] { episodeTraktId }, country, links, includeStreamingRanks, cancellationToken);

	/// <summary>Reports a problem with an episode, by the episode's Trakt ID. Requires OAuth.</summary>
	/// <param name="episodeTraktId">The episode's Trakt ID.</param>
	/// <param name="reason">The reason.</param>
	/// <param name="message">More detail.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task ReportAsync(long episodeTraktId, TraktReportReason reason, string? message = null, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Post(Required, "episodes/{0}/report", episodeTraktId).WithBody(new TraktReport { Reason = reason, Message = message }), cancellationToken);

}
