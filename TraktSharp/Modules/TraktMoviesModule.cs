using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>Movies: summaries, charts, people, ratings, comments, where to watch and more.</summary>
public sealed class TraktMoviesModule : TraktModule {

	internal TraktMoviesModule(TraktClient client) : base(client) { }

	/// <summary>Gets a movie.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="extended">Use <see cref="TraktExtended.Full" /> for complete details and images.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktMovie> GetMovieAsync(string id, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktMovie>(TraktRequest.Get(None, "movies/{0}", id).Extended(extended), cancellationToken);

	/// <summary>Gets the movies being watched right now, most watchers first.</summary>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktChartItem>> GetTrendingAsync(TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktChartItem>(TraktRequest.Get(Optional, "movies/trending").Extended(extended).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Gets the most popular movies, based on rating and number of votes.</summary>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktMovie>> GetPopularAsync(TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktMovie>(TraktRequest.Get(Optional, "movies/popular").Extended(extended).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Gets the most anticipated movies, based on how many lists they are on.</summary>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktChartItem>> GetAnticipatedAsync(TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktChartItem>(TraktRequest.Get(Optional, "movies/anticipated").Extended(extended).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Gets the most favorited movies in a period.</summary>
	/// <param name="period">The period. Defaults to weekly.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktChartItem>> GetMostFavoritedAsync(TraktPeriod period = TraktPeriod.Weekly, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktChartItem>(TraktRequest.Get(Optional, "movies/favorited/{0}", period).Extended(extended).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Gets the most watched movies (unique users) in a period.</summary>
	/// <param name="period">The period. Defaults to weekly.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktChartItem>> GetMostWatchedAsync(TraktPeriod period = TraktPeriod.Weekly, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktChartItem>(TraktRequest.Get(Optional, "movies/watched/{0}", period).Extended(extended).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Gets the most played movies (including rewatches) in a period.</summary>
	/// <param name="period">The period. Defaults to weekly.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktChartItem>> GetMostPlayedAsync(TraktPeriod period = TraktPeriod.Weekly, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktChartItem>(TraktRequest.Get(Optional, "movies/played/{0}", period).Extended(extended).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Gets the most collected movies in a period.</summary>
	/// <param name="period">The period. Defaults to weekly.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktChartItem>> GetMostCollectedAsync(TraktPeriod period = TraktPeriod.Weekly, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktChartItem>(TraktRequest.Get(Optional, "movies/collected/{0}", period).Extended(extended).Filters(filters).Page(page, limit), cancellationToken);

	/// <summary>Gets last weekend's top 10 US box office movies. Updated every Monday.</summary>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktChartItem>> GetBoxOfficeAsync(TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktChartItem>(TraktRequest.Get(None, "movies/boxoffice").Extended(extended), cancellationToken);

	/// <summary>Gets movies updated since a date. Store the time of your last call and use it next time.</summary>
	/// <param name="startDate">Return movies updated after this date (UTC). Must be within the last 30 days.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktChartItem>> GetUpdatesAsync(DateTimeOffset startDate, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktChartItem>(TraktRequest.Get(None, "movies/updates/{0}", startDate).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets the Trakt IDs of movies updated since a date. Lighter than <see cref="GetUpdatesAsync" />.</summary>
	/// <param name="startDate">Return movies updated after this date (UTC). Must be within the last 30 days.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<long>> GetUpdatedIdsAsync(DateTimeOffset startDate, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<long>(TraktRequest.Get(None, "movies/updates/id/{0}", startDate).Page(page, limit), cancellationToken);

	/// <summary>Gets upcoming movies recommended for the signed-in user. Requires OAuth.</summary>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktAnticipatedRecommendation>> GetAnticipatedRecommendationsAsync(int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktAnticipatedRecommendation>(TraktRequest.Get(Required, "movies/recommendations/anticipated").Page(page, limit), cancellationToken);

	/// <summary>Gets all title aliases for a movie.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktAlias>> GetAliasesAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktAlias>(TraktRequest.Get(None, "movies/{0}/aliases", id), cancellationToken);

	/// <summary>Gets release dates and certifications for a movie.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="country">A two-letter country code, or <c>null</c> for all countries.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktRelease>> GetReleasesAsync(string id, string? country = null, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktRelease>(country == null ? TraktRequest.Get(None, "movies/{0}/releases", id) : TraktRequest.Get(None, "movies/{0}/releases/{1}", id, country), cancellationToken);

	/// <summary>Gets translations for a movie.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="language">A two-letter language code, or <c>null</c> for all languages.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktTranslation>> GetTranslationsAsync(string id, string? language = null, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktTranslation>(TraktRequest.Get(None, "movies/{0}/translations", id).Param("language", language), cancellationToken);

	/// <summary>Gets top-level comments on a movie.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="sort">How to sort. Defaults to newest.</param>
	/// <param name="language">Only comments in this two-letter language code.</param>
	/// <param name="extended">Extra information about the authors.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktComment>> GetCommentsAsync(string id, TraktCommentSort sort = TraktCommentSort.Newest, string? language = null, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktComment>(TraktRequest.Get(Optional, "movies/{0}/comments/{1}", id, sort).Param("language", language).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets lists that contain a movie.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="type">Which lists. Defaults to personal.</param>
	/// <param name="sort">How to sort. Defaults to popular.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktList>> GetListsAsync(string id, TraktListType type = TraktListType.Personal, TraktListSort sort = TraktListSort.Popular, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktList>(TraktRequest.Get(None, "movies/{0}/lists/{1}/{2}", id, type, sort).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets the cast and crew of a movie.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="extended">Use <see cref="TraktExtended.Images" /> for headshots.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktCredits> GetPeopleAsync(string id, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktCredits>(TraktRequest.Get(None, "movies/{0}/people", id).Extended(extended), cancellationToken);

	/// <summary>Gets ratings for a movie.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="includeExternal">Also include IMDb, TMDB, Metascore, Rotten Tomatoes, Letterboxd and MyAnimeList ratings.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktRatings> GetRatingsAsync(string id, bool includeExternal = false, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktRatings>(TraktRequest.Get(None, "movies/{0}/ratings", id).Extended(includeExternal ? TraktExtended.All : TraktExtended.None), cancellationToken);

	/// <summary>Gets related movies.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="personalized">VIP only: reorder the results to suit the signed-in user.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktMovie>> GetRelatedAsync(string id, TraktExtended extended = TraktExtended.None, bool? personalized = null, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktMovie>(TraktRequest.Get(Optional, "movies/{0}/related", id).Extended(extended).Param("personalized", personalized).Page(page, limit), cancellationToken);

	/// <summary>Gets community stats for a movie.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktStats> GetStatsAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktStats>(TraktRequest.Get(None, "movies/{0}/stats", id), cancellationToken);

	/// <summary>Gets the studios that made a movie.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktStudio>> GetStudiosAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktStudio>(TraktRequest.Get(None, "movies/{0}/studios", id), cancellationToken);

	/// <summary>Gets the users watching a movie right now.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="extended">Use <see cref="TraktExtended.Full" /> for full profiles.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktUser>> GetWatchingAsync(string id, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktUser>(TraktRequest.Get(None, "movies/{0}/watching", id).Extended(extended), cancellationToken);

	/// <summary>Gets trailers, clips and other videos for a movie.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktVideo>> GetVideosAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktVideo>(TraktRequest.Get(None, "movies/{0}/videos", id), cancellationToken);

	/// <summary>Gets where to watch a movie, by country.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="country">A two-letter country code, or <c>null</c> for all countries.</param>
	/// <param name="links">Extra deep link types to include.</param>
	/// <param name="includeStreamingRanks">Include streaming chart ranks.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <remarks>Limited Access: Trakt only serves this to Premium or specially approved API apps. Other apps get a <see cref="TraktSharp.Exceptions.TraktForbiddenException" />.</remarks>
	public Task<IReadOnlyDictionary<string, TraktWatchNowCountry>> GetWatchNowAsync(string id, string? country = null, TraktWatchNowLinks links = TraktWatchNowLinks.None, bool includeStreamingRanks = false, CancellationToken cancellationToken = default) =>
		TraktWatchNowModule.GetWatchNowAsync(Http, "movies/{0}/watchnow", new object[] { id }, country, links, includeStreamingRanks, cancellationToken);

	/// <summary>Gets JustWatch links for a movie in a country, keyed by source.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="country">A two-letter country code.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <remarks>Limited Access: Trakt only serves this to Premium or specially approved API apps. Other apps get a <see cref="TraktSharp.Exceptions.TraktForbiddenException" />.</remarks>
	public Task<IReadOnlyDictionary<string, string>> GetJustWatchLinksAsync(string id, string country, CancellationToken cancellationToken = default) =>
		Http.SendAsync<IReadOnlyDictionary<string, string>>(TraktRequest.Get(None, "movies/{0}/watchnow/justwatch_links/{1}", id, country), cancellationToken);

	/// <summary>Asks Trakt to refresh a movie's JustWatch data. Requires OAuth and VIP.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <remarks>Limited Access: Trakt only serves this to Premium or specially approved API apps. Other apps get a <see cref="TraktSharp.Exceptions.TraktForbiddenException" />.</remarks>
	public Task RefreshJustWatchAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Post(Required, "movies/{0}/refresh/justwatch", id), cancellationToken);

	/// <summary>Gets award nominations and wins for a movie.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <remarks>Limited Access: Trakt only serves this to Premium or specially approved API apps. Other apps get a <see cref="TraktSharp.Exceptions.TraktForbiddenException" />.</remarks>
	public Task<IReadOnlyList<TraktAward>> GetAwardsAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktAward>(TraktRequest.Get(None, "movies/{0}/awards", id), cancellationToken);

	/// <summary>Gets an AI summary of what commenters liked and disliked about a movie.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktSentiments> GetSentimentsAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktSentiments>(TraktRequest.Get(None, "movies/{0}/sentiments", id), cancellationToken);

	/// <summary>Reports a problem with a movie. Requires OAuth.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="reason">The reason.</param>
	/// <param name="message">More detail.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task ReportAsync(string id, TraktReportReason reason, string? message = null, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Post(Required, "movies/{0}/report", id).WithBody(new TraktReport { Reason = reason, Message = message }), cancellationToken);

}
