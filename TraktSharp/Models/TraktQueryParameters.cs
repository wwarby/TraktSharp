using System.Collections.Generic;
using TraktSharp.Http;

namespace TraktSharp.Models;

/// <summary>Base class for groups of optional query parameters.</summary>
public abstract class TraktQueryParameters {

	internal abstract void AppendTo(TraktRequest request);

}

/// <summary>
///     Filters for movie and show lists such as trending, popular, anticipated, search and recommendations. Ranges use
///     the <c>min-max</c> form, for example <c>Years = "2010-2020"</c>. List values (genres, countries and so on) are
///     slugs or codes.
/// </summary>
public class TraktMediaFilters : TraktQueryParameters {

	/// <summary>Text to match in titles and descriptions (search).</summary>
	public string? Query { get; set; }

	/// <summary>A year or range, for example <c>2016</c> or <c>2010-2020</c>.</summary>
	public string? Years { get; set; }

	/// <summary>Genre slugs, for example <c>action</c>. Prefix with <c>-</c> to exclude.</summary>
	public IEnumerable<string>? Genres { get; set; }

	/// <summary>Subgenre slugs.</summary>
	public IEnumerable<string>? Subgenres { get; set; }

	/// <summary>Two-letter language codes.</summary>
	public IEnumerable<string>? Languages { get; set; }

	/// <summary>Two-letter country codes.</summary>
	public IEnumerable<string>? Countries { get; set; }

	/// <summary>A runtime range in minutes, for example <c>30-90</c>.</summary>
	public string? Runtimes { get; set; }

	/// <summary>A Trakt rating range from 0 to 100, for example <c>70-100</c>.</summary>
	public string? Ratings { get; set; }

	/// <summary>A Trakt vote count range, for example <c>5000-10000</c>.</summary>
	public string? Votes { get; set; }

	/// <summary>A TMDB rating range from 0 to 10.</summary>
	public string? TmdbRatings { get; set; }

	/// <summary>A TMDB vote count range.</summary>
	public string? TmdbVotes { get; set; }

	/// <summary>An IMDb rating range from 0 to 10.</summary>
	public string? ImdbRatings { get; set; }

	/// <summary>An IMDb vote count range.</summary>
	public string? ImdbVotes { get; set; }

	/// <summary>A Rotten Tomatoes critics score range from 0 to 100.</summary>
	public string? RtMeters { get; set; }

	/// <summary>A Rotten Tomatoes audience score range from 0 to 100.</summary>
	public string? RtUserMeters { get; set; }

	/// <summary>A Metascore range from 0 to 100.</summary>
	public string? Metascores { get; set; }

	/// <summary>Certifications, for example <c>pg-13</c>.</summary>
	public IEnumerable<string>? Certifications { get; set; }

	/// <summary>Network names (shows).</summary>
	public IEnumerable<string>? Networks { get; set; }

	/// <summary>Statuses, for example <c>returning series</c> (shows).</summary>
	public IEnumerable<string>? Statuses { get; set; }

	/// <summary>Only titles released on or after this date (<c>yyyy-MM-dd</c>).</summary>
	public string? StartDate { get; set; }

	/// <summary>Only titles released on or before this date (<c>yyyy-MM-dd</c>).</summary>
	public string? EndDate { get; set; }

	/// <summary>
	///     Streaming availability: <c>favorites</c>, <c>any</c>, <c>any_all</c>, <c>free</c>, <c>free_all</c>,
	///     <c>subscriptions</c> or <c>subscriptions_all</c>.
	/// </summary>
	public string? WatchNow { get; set; }

	/// <summary>A seasonal theme such as <c>halloween</c> or <c>christmas</c>.</summary>
	public string? Theme { get; set; }

	/// <summary>Leave out titles the signed-in user has watched.</summary>
	public bool? IgnoreWatched { get; set; }

	/// <summary>Leave out titles the signed-in user has collected.</summary>
	public bool? IgnoreCollected { get; set; }

	/// <summary>Leave out titles on the signed-in user's watchlist.</summary>
	public bool? IgnoreWatchlisted { get; set; }

	/// <summary>Parental guide nudity severity range, from 0 (none) to 3 (severe), for example <c>0-1</c>.</summary>
	public string? ParentalNudity { get; set; }

	/// <summary>Parental guide violence severity range.</summary>
	public string? ParentalViolence { get; set; }

	/// <summary>Parental guide profanity severity range.</summary>
	public string? ParentalProfanity { get; set; }

	/// <summary>Parental guide alcohol and drugs severity range.</summary>
	public string? ParentalAlcohol { get; set; }

	/// <summary>Parental guide frightening scenes severity range.</summary>
	public string? ParentalFrightening { get; set; }

	/// <summary>Also include titles without parental guide ratings.</summary>
	public bool? ParentalIncludeUnrated { get; set; }

	internal override void AppendTo(TraktRequest request) => request
		.Param("query", Query)
		.Param("years", Years)
		.Param("genres", Genres)
		.Param("subgenres", Subgenres)
		.Param("languages", Languages)
		.Param("countries", Countries)
		.Param("runtimes", Runtimes)
		.Param("ratings", Ratings)
		.Param("votes", Votes)
		.Param("tmdb_ratings", TmdbRatings)
		.Param("tmdb_votes", TmdbVotes)
		.Param("imdb_ratings", ImdbRatings)
		.Param("imdb_votes", ImdbVotes)
		.Param("rt_meters", RtMeters)
		.Param("rt_user_meters", RtUserMeters)
		.Param("metascores", Metascores)
		.Param("certifications", Certifications)
		.Param("networks", Networks)
		.Param("statuses", Statuses)
		.Param("start_date", StartDate)
		.Param("end_date", EndDate)
		.Param("watchnow", WatchNow)
		.Param("theme", Theme)
		.Param("ignore_watched", IgnoreWatched)
		.Param("ignore_collected", IgnoreCollected)
		.Param("ignore_watchlisted", IgnoreWatchlisted)
		.Param("parental_nudity", ParentalNudity)
		.Param("parental_violence", ParentalViolence)
		.Param("parental_profanity", ParentalProfanity)
		.Param("parental_alcohol", ParentalAlcohol)
		.Param("parental_frightening", ParentalFrightening)
		.Param("parental_include_unrated", ParentalIncludeUnrated);

}

/// <summary>Filters for smart list items. They narrow the list's own filters and never replace them.</summary>
public sealed class TraktSmartListQuery : TraktMediaFilters {

	/// <summary>Only items released within this many days (1 to 3650).</summary>
	public int? ReleasedWithinDays { get; set; }

	/// <summary>Studio slugs. Prefix a value with <c>-</c> to exclude it.</summary>
	public IEnumerable<string>? Studios { get; set; }

	/// <summary>Person slugs. Prefix a value with <c>-</c> to exclude it.</summary>
	public IEnumerable<string>? People { get; set; }

	/// <summary>How to combine <see cref="People" />: <c>and</c> or <c>or</c>.</summary>
	public string? PeopleOperator { get; set; }

	/// <summary>The role the people must have: <c>any</c>, <c>cast</c>, <c>directing</c>, <c>writing</c> or <c>producing</c>.</summary>
	public string? PeopleRole { get; set; }

	/// <summary>Award slugs.</summary>
	public IEnumerable<string>? Awards { get; set; }

	/// <summary>Award year range, for example <c>2000-2010</c>.</summary>
	public string? AwardYears { get; set; }

	/// <summary>Only award winners rather than nominees.</summary>
	public bool? AwardWon { get; set; }

	/// <summary>The two-letter country for <c>WatchNow</c> filters.</summary>
	public string? WatchNowCountry { get; set; }

	internal override void AppendTo(TraktRequest request) {
		base.AppendTo(request);
		request
			.Param("released_within_days", ReleasedWithinDays)
			.Param("studios", Studios)
			.Param("people", People)
			.Param("people_operator", PeopleOperator)
			.Param("people_role", PeopleRole)
			.Param("awards", Awards)
			.Param("award_years", AwardYears)
			.Param("award_won", AwardWon)
			.Param("watchnow_country", WatchNowCountry);
	}

}
