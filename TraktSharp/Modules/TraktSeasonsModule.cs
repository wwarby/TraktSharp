using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>Seasons of a show.</summary>
public sealed class TraktSeasonsModule : TraktModule {

	internal TraktSeasonsModule(TraktClient client) : base(client) { }

	/// <summary>Gets a season's details.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktSeason> GetSeasonAsync(string showId, int season, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktSeason>(TraktRequest.Get(None, "shows/{0}/seasons/{1}/info", showId, season).Extended(extended), cancellationToken);

	/// <summary>Gets the episodes in a season.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktEpisode>> GetEpisodesAsync(string showId, int season, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktEpisode>(TraktRequest.Get(None, "shows/{0}/seasons/{1}", showId, season).Extended(extended), cancellationToken);

	/// <summary>Gets translations for a season.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="language">A two-letter language code, or <c>null</c> for all languages.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktTranslation>> GetTranslationsAsync(string showId, int season, string? language = null, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktTranslation>(TraktRequest.Get(None, "shows/{0}/seasons/{1}/translations", showId, season).Param("language", language), cancellationToken);

	/// <summary>Gets top-level comments on a season.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="sort">How to sort. Defaults to newest.</param>
	/// <param name="language">Only comments in this two-letter language code.</param>
	/// <param name="extended">Extra information about the authors.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktComment>> GetCommentsAsync(string showId, int season, TraktCommentSort sort = TraktCommentSort.Newest, string? language = null, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktComment>(TraktRequest.Get(Optional, "shows/{0}/seasons/{1}/comments/{2}", showId, season, sort).Param("language", language).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets lists that contain a season.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="type">Which lists. Defaults to personal.</param>
	/// <param name="sort">How to sort. Defaults to popular.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktList>> GetListsAsync(string showId, int season, TraktListType type = TraktListType.Personal, TraktListSort sort = TraktListSort.Popular, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktList>(TraktRequest.Get(None, "shows/{0}/seasons/{1}/lists/{2}/{3}", showId, season, type, sort).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets the cast and crew of a season.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="extended">Use <see cref="TraktExtended.Images" /> for headshots.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktCredits> GetPeopleAsync(string showId, int season, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktCredits>(TraktRequest.Get(None, "shows/{0}/seasons/{1}/people", showId, season).Extended(extended), cancellationToken);

	/// <summary>Gets ratings for a season.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="includeExternal">Also include ratings from external sources.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktRatings> GetRatingsAsync(string showId, int season, bool includeExternal = false, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktRatings>(TraktRequest.Get(None, "shows/{0}/seasons/{1}/ratings", showId, season).Extended(includeExternal ? TraktExtended.All : TraktExtended.None), cancellationToken);

	/// <summary>Gets community stats for a season.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktStats> GetStatsAsync(string showId, int season, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktStats>(TraktRequest.Get(None, "shows/{0}/seasons/{1}/stats", showId, season), cancellationToken);

	/// <summary>Gets the users watching a season right now.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="extended">Use <see cref="TraktExtended.Full" /> for full profiles.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktUser>> GetWatchingAsync(string showId, int season, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktUser>(TraktRequest.Get(None, "shows/{0}/seasons/{1}/watching", showId, season).Extended(extended), cancellationToken);

	/// <summary>Gets videos for a season.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktVideo>> GetVideosAsync(string showId, int season, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktVideo>(TraktRequest.Get(None, "shows/{0}/seasons/{1}/videos", showId, season), cancellationToken);

	/// <summary>Gets JustWatch links for a season in a country, keyed by source.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="country">A two-letter country code.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <remarks>Limited Access: Trakt only serves this to Premium or specially approved API apps. Other apps get a <see cref="TraktSharp.Exceptions.TraktForbiddenException" />.</remarks>
	public Task<IReadOnlyDictionary<string, string>> GetJustWatchLinksAsync(string showId, int season, string country, CancellationToken cancellationToken = default) =>
		Http.SendAsync<IReadOnlyDictionary<string, string>>(TraktRequest.Get(None, "shows/{0}/seasons/{1}/watchnow/justwatch_links/{2}", showId, season, country), cancellationToken);

	/// <summary>Reports a problem with a season. Requires OAuth.</summary>
	/// <param name="showId">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="season">The season number (0 for specials).</param>
	/// <param name="reason">The reason.</param>
	/// <param name="message">More detail.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task ReportAsync(string showId, int season, TraktReportReason reason, string? message = null, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Post(Required, "shows/{0}/seasons/{1}/report", showId, season).WithBody(new TraktReport { Reason = reason, Message = message }), cancellationToken);

	/// <summary>Reports a problem with a season, by the season's Trakt ID. Requires OAuth.</summary>
	/// <param name="seasonTraktId">The season's Trakt ID.</param>
	/// <param name="reason">The reason.</param>
	/// <param name="message">More detail.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task ReportAsync(long seasonTraktId, TraktReportReason reason, string? message = null, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Post(Required, "seasons/{0}/report", seasonTraktId).WithBody(new TraktReport { Reason = reason, Message = message }), cancellationToken);

}
