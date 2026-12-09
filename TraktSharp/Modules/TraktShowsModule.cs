using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>Shows: summaries, charts, progress, people, ratings, comments, where to watch and more. Season and episode methods are on <see cref="TraktSeasonsModule" /> and <see cref="TraktEpisodesModule" />.</summary>
public sealed class TraktShowsModule : TraktModule {

	internal TraktShowsModule(TraktClient client) : base(client) { }

	/// <summary>Gets a show.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="extended">Use <see cref="TraktExtended.Full" /> for complete details and images.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktShow> GetShowAsync(string id, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktShow>(TraktRequest.Get(None, "shows/{0}", id).Extended(extended), cancellationToken);

	/// <summary>Gets the shows being watched right now, most watchers first.</summary>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktChartItem>> GetTrendingAsync(TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktChartItem>(TraktRequest.Get(Optional, "shows/trending").Extended(extended).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Gets the most popular shows, based on rating and number of votes.</summary>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktShow>> GetPopularAsync(TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktShow>(TraktRequest.Get(Optional, "shows/popular").Extended(extended).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Gets the most anticipated shows, based on how many lists they are on.</summary>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktChartItem>> GetAnticipatedAsync(TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktChartItem>(TraktRequest.Get(Optional, "shows/anticipated").Extended(extended).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Gets the most favorited shows in a period.</summary>
	/// <param name="period">The period. Defaults to weekly.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktChartItem>> GetMostFavoritedAsync(TraktPeriod period = TraktPeriod.Weekly, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktChartItem>(TraktRequest.Get(Optional, "shows/favorited/{0}", period).Extended(extended).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Gets the most watched shows (unique users) in a period.</summary>
	/// <param name="period">The period. Defaults to weekly.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktChartItem>> GetMostWatchedAsync(TraktPeriod period = TraktPeriod.Weekly, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktChartItem>(TraktRequest.Get(Optional, "shows/watched/{0}", period).Extended(extended).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Gets the most played shows (including rewatches) in a period.</summary>
	/// <param name="period">The period. Defaults to weekly.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktChartItem>> GetMostPlayedAsync(TraktPeriod period = TraktPeriod.Weekly, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktChartItem>(TraktRequest.Get(Optional, "shows/played/{0}", period).Extended(extended).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Gets the most collected shows in a period.</summary>
	/// <param name="period">The period. Defaults to weekly.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktChartItem>> GetMostCollectedAsync(TraktPeriod period = TraktPeriod.Weekly, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktChartItem>(TraktRequest.Get(Optional, "shows/collected/{0}", period).Extended(extended).Filters(filters).Page(page, limit), cancellationToken);


	/// <summary>Gets shows updated since a date. Store the time of your last call and use it next time.</summary>
	/// <param name="startDate">Return shows updated after this date (UTC). Must be within the last 30 days.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktChartItem>> GetUpdatesAsync(DateTimeOffset startDate, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktChartItem>(TraktRequest.Get(None, "shows/updates/{0}", startDate).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets the Trakt IDs of shows updated since a date. Lighter than <see cref="GetUpdatesAsync" />.</summary>
	/// <param name="startDate">Return shows updated after this date (UTC). Must be within the last 30 days.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<long>> GetUpdatedIdsAsync(DateTimeOffset startDate, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<long>(TraktRequest.Get(None, "shows/updates/id/{0}", startDate).Page(page, limit), cancellationToken);

	/// <summary>Gets upcoming shows recommended for the signed-in user. Requires OAuth.</summary>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktAnticipatedRecommendation>> GetAnticipatedRecommendationsAsync(int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktAnticipatedRecommendation>(TraktRequest.Get(Required, "shows/recommendations/anticipated").Page(page, limit), cancellationToken);

	/// <summary>Gets all title aliases for a show.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktAlias>> GetAliasesAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktAlias>(TraktRequest.Get(None, "shows/{0}/aliases", id), cancellationToken);


	/// <summary>Gets translations for a show.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="language">A two-letter language code, or <c>null</c> for all languages.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktTranslation>> GetTranslationsAsync(string id, string? language = null, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktTranslation>(TraktRequest.Get(None, "shows/{0}/translations", id).Param("language", language), cancellationToken);

	/// <summary>Gets top-level comments on a show.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="sort">How to sort. Defaults to newest.</param>
	/// <param name="language">Only comments in this two-letter language code.</param>
	/// <param name="extended">Extra information about the authors.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktComment>> GetCommentsAsync(string id, TraktCommentSort sort = TraktCommentSort.Newest, string? language = null, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktComment>(TraktRequest.Get(Optional, "shows/{0}/comments/{1}", id, sort).Param("language", language).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets lists that contain a show.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="type">Which lists. Defaults to personal.</param>
	/// <param name="sort">How to sort. Defaults to popular.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktList>> GetListsAsync(string id, TraktListType type = TraktListType.Personal, TraktListSort sort = TraktListSort.Popular, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktList>(TraktRequest.Get(None, "shows/{0}/lists/{1}/{2}", id, type, sort).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets the cast and crew of a show.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="extended">Use <see cref="TraktExtended.Images" /> for headshots.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktCredits> GetPeopleAsync(string id, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktCredits>(TraktRequest.Get(None, "shows/{0}/people", id).Extended(extended), cancellationToken);

	/// <summary>Gets ratings for a show.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="includeExternal">Also include IMDb, TMDB, Metascore, Rotten Tomatoes, Letterboxd and MyAnimeList ratings.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktRatings> GetRatingsAsync(string id, bool includeExternal = false, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktRatings>(TraktRequest.Get(None, "shows/{0}/ratings", id).Extended(includeExternal ? TraktExtended.All : TraktExtended.None), cancellationToken);

	/// <summary>Gets related shows.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="personalized">VIP only: reorder the results to suit the signed-in user.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktShow>> GetRelatedAsync(string id, TraktExtended extended = TraktExtended.None, bool? personalized = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktShow>(TraktRequest.Get(Optional, "shows/{0}/related", id).Extended(extended).Param("personalized", personalized).Page(page, limit), cancellationToken);

	/// <summary>Gets community stats for a show.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktStats> GetStatsAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktStats>(TraktRequest.Get(None, "shows/{0}/stats", id), cancellationToken);

	/// <summary>Gets the studios that made a show.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktStudio>> GetStudiosAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktStudio>(TraktRequest.Get(None, "shows/{0}/studios", id), cancellationToken);

	/// <summary>Gets the users watching a show right now.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="extended">Use <see cref="TraktExtended.Full" /> for full profiles.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktUser>> GetWatchingAsync(string id, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktUser>(TraktRequest.Get(None, "shows/{0}/watching", id).Extended(extended), cancellationToken);

	/// <summary>Gets trailers, clips and other videos for a show.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktVideo>> GetVideosAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktVideo>(TraktRequest.Get(None, "shows/{0}/videos", id), cancellationToken);

	/// <summary>Gets where to watch a show, by country.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="country">A two-letter country code, or <c>null</c> for all countries.</param>
	/// <param name="links">Extra deep link types to include.</param>
	/// <param name="includeStreamingRanks">Include streaming chart ranks.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <remarks>Limited Access: Trakt only serves this to Premium or specially approved API apps. Other apps get a <see cref="TraktSharp.Exceptions.TraktForbiddenException" />.</remarks>
	public Task<IReadOnlyDictionary<string, TraktWatchNowCountry>> GetWatchNowAsync(string id, string? country = null, TraktWatchNowLinks links = TraktWatchNowLinks.None, bool includeStreamingRanks = false, CancellationToken cancellationToken = default) =>
		TraktWatchNowModule.GetWatchNowAsync(Http, "shows/{0}/watchnow", new object[] { id }, country, links, includeStreamingRanks, cancellationToken);

	/// <summary>Gets JustWatch links for a show in a country, keyed by source.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="country">A two-letter country code.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <remarks>Limited Access: Trakt only serves this to Premium or specially approved API apps. Other apps get a <see cref="TraktSharp.Exceptions.TraktForbiddenException" />.</remarks>
	public Task<IReadOnlyDictionary<string, string>> GetJustWatchLinksAsync(string id, string country, CancellationToken cancellationToken = default) =>
		Http.SendAsync<IReadOnlyDictionary<string, string>>(TraktRequest.Get(None, "shows/{0}/watchnow/justwatch_links/{1}", id, country), cancellationToken);

	/// <summary>Asks Trakt to refresh a show's JustWatch data. Requires OAuth and VIP.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <remarks>Limited Access: Trakt only serves this to Premium or specially approved API apps. Other apps get a <see cref="TraktSharp.Exceptions.TraktForbiddenException" />.</remarks>
	public Task RefreshJustWatchAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Post(Required, "shows/{0}/refresh/justwatch", id), cancellationToken);

	/// <summary>Gets award nominations and wins for a show.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <remarks>Limited Access: Trakt only serves this to Premium or specially approved API apps. Other apps get a <see cref="TraktSharp.Exceptions.TraktForbiddenException" />.</remarks>
	public Task<IReadOnlyList<TraktAward>> GetAwardsAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktAward>(TraktRequest.Get(None, "shows/{0}/awards", id), cancellationToken);

	/// <summary>Gets an AI summary of what commenters liked and disliked about a show.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktSentiments> GetSentimentsAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktSentiments>(TraktRequest.Get(None, "shows/{0}/sentiments", id), cancellationToken);

	/// <summary>Reports a problem with a show. Requires OAuth.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="reason">The reason.</param>
	/// <param name="message">More detail.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task ReportAsync(string id, TraktReportReason reason, string? message = null, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Post(Required, "shows/{0}/report", id).WithBody(new TraktReport { Reason = reason, Message = message }), cancellationToken);

	/// <summary>Gets a show's certifications in each country.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktCertificationEntry>> GetCertificationsAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktCertificationEntry>(TraktRequest.Get(None, "shows/{0}/certifications", id), cancellationToken);

	/// <summary>Gets all seasons of a show.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="extended">Use <see cref="TraktExtended.Full" /> for details, and add <see cref="TraktExtended.Episodes" /> to include episodes.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktSeason>> GetSeasonsAsync(string id, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktSeason>(TraktRequest.Get(None, "shows/{0}/seasons", id).Extended(extended), cancellationToken);

	/// <summary>Gets the next episode to air, or <c>null</c> if none is scheduled.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktEpisode?> GetNextEpisodeAsync(string id, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendOptionalAsync<TraktEpisode>(TraktRequest.Get(None, "shows/{0}/next_episode", id).Extended(extended), cancellationToken);

	/// <summary>Gets the most recently aired episode, or <c>null</c> if none has aired.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktEpisode?> GetLastEpisodeAsync(string id, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendOptionalAsync<TraktEpisode>(TraktRequest.Get(None, "shows/{0}/last_episode", id).Extended(extended), cancellationToken);

	/// <summary>Gets the signed-in user's collection progress for a show. Requires OAuth.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="includeHidden">Include seasons the user has hidden.</param>
	/// <param name="includeSpecials">Include specials (season 0).</param>
	/// <param name="countSpecials">Count specials in the totals.</param>
	/// <param name="lastActivity">Base "last episode" on <c>aired</c> or <c>collected</c> order.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktShowProgress> GetCollectionProgressAsync(string id, bool? includeHidden = null, bool? includeSpecials = null, bool? countSpecials = null, string? lastActivity = null, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktShowProgress>(TraktRequest.Get(Required, "shows/{0}/progress/collection", id).Param("hidden", includeHidden).Param("specials", includeSpecials).Param("count_specials", countSpecials).Param("last_activity", lastActivity).Extended(extended), cancellationToken);

	/// <summary>Gets the signed-in user's watched progress for a show. Requires OAuth.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="includeHidden">Include seasons the user has hidden.</param>
	/// <param name="includeSpecials">Include specials (season 0).</param>
	/// <param name="countSpecials">Count specials in the totals.</param>
	/// <param name="includeStats">Include play and time stats.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktShowProgress> GetWatchedProgressAsync(string id, bool? includeHidden = null, bool? includeSpecials = null, bool? countSpecials = null, bool? includeStats = null, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktShowProgress>(TraktRequest.Get(Required, "shows/{0}/progress/watched", id).Param("hidden", includeHidden).Param("specials", includeSpecials).Param("count_specials", countSpecials).Param("include_stats", includeStats).Extended(extended), cancellationToken);

	/// <summary>Resets the signed-in user's watched progress for a show, so they can rewatch it from the start. Requires OAuth and VIP.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="resetAt">When to reset from. Defaults to now.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <returns>When progress was reset.</returns>
	public async Task<DateTimeOffset?> ResetWatchedProgressAsync(string id, DateTimeOffset? resetAt = null, CancellationToken cancellationToken = default) {
		var result = await Http.SendAsync<TraktShowProgress?>(TraktRequest.Post(Required, "shows/{0}/progress/watched/reset", id).WithBody(new Dictionary<string, DateTimeOffset?> { ["reset_at"] = resetAt }), cancellationToken).ConfigureAwait(false);
		return result?.ResetAt;
	}

	/// <summary>Undoes a reset of the signed-in user's watched progress for a show. Requires OAuth and VIP.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID of the show.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task UndoResetWatchedProgressAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Delete(Required, "shows/{0}/progress/watched/reset", id), cancellationToken);

}
