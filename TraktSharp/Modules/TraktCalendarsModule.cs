using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>
///     Calendars of upcoming episodes and movie releases. Use <see cref="TraktCalendarTarget.My" /> for what the signed-in
///     user watches (requires OAuth) or <see cref="TraktCalendarTarget.All" /> for everything. Dates are UTC; fetch at most
///     33 days at a time.
/// </summary>
public sealed class TraktCalendarsModule : TraktModule {

	internal TraktCalendarsModule(TraktClient client) : base(client) { }

	/// <summary>Gets the episodes airing in the date range.</summary>
	/// <param name="target">Whose calendar to read.</param>
	/// <param name="startDate">The first day, in UTC.</param>
	/// <param name="days">How many days to include, up to 33.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="groupByDay">Collapse multiple episodes of a show released on the same day into one entry.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktCalendarItem>> GetShowsAsync(TraktCalendarTarget target, DateTime startDate, int days, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, bool groupByDay = false, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktCalendarItem>(Calendar(target, "shows", startDate, days).Extended(extended).Filters(filters).Param("group", groupByDay ? "day" : null), cancellationToken);

	/// <summary>Gets series premieres (first episodes of new shows) in the date range.</summary>
	/// <param name="target">Whose calendar to read.</param>
	/// <param name="startDate">The first day, in UTC.</param>
	/// <param name="days">How many days to include, up to 33.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktCalendarItem>> GetNewShowsAsync(TraktCalendarTarget target, DateTime startDate, int days, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktCalendarItem>(Calendar(target, "shows/new", startDate, days).Extended(extended).Filters(filters), cancellationToken);

	/// <summary>Gets season premieres in the date range.</summary>
	/// <param name="target">Whose calendar to read.</param>
	/// <param name="startDate">The first day, in UTC.</param>
	/// <param name="days">How many days to include, up to 33.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktCalendarItem>> GetSeasonPremieresAsync(TraktCalendarTarget target, DateTime startDate, int days, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktCalendarItem>(Calendar(target, "shows/premieres", startDate, days).Extended(extended).Filters(filters), cancellationToken);

	/// <summary>Gets season and series finales in the date range.</summary>
	/// <param name="target">Whose calendar to read.</param>
	/// <param name="startDate">The first day, in UTC.</param>
	/// <param name="days">How many days to include, up to 33.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktCalendarItem>> GetFinalesAsync(TraktCalendarTarget target, DateTime startDate, int days, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktCalendarItem>(Calendar(target, "shows/finales", startDate, days).Extended(extended).Filters(filters), cancellationToken);

	/// <summary>Gets movies released in the date range.</summary>
	/// <param name="target">Whose calendar to read.</param>
	/// <param name="startDate">The first day, in UTC.</param>
	/// <param name="days">How many days to include, up to 33.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktCalendarItem>> GetMoviesAsync(TraktCalendarTarget target, DateTime startDate, int days, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktCalendarItem>(Calendar(target, "movies", startDate, days).Extended(extended).Filters(filters), cancellationToken);

	/// <summary>Gets movies released on streaming services in the date range.</summary>
	/// <param name="target">Whose calendar to read.</param>
	/// <param name="startDate">The first day, in UTC.</param>
	/// <param name="days">How many days to include, up to 33.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktCalendarItem>> GetStreamingAsync(TraktCalendarTarget target, DateTime startDate, int days, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktCalendarItem>(Calendar(target, "streaming", startDate, days).Extended(extended).Filters(filters), cancellationToken);

	/// <summary>Gets movies released on DVD or Blu-ray in the date range.</summary>
	/// <param name="target">Whose calendar to read.</param>
	/// <param name="startDate">The first day, in UTC.</param>
	/// <param name="days">How many days to include, up to 33.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktCalendarItem>> GetDvdReleasesAsync(TraktCalendarTarget target, DateTime startDate, int days, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktCalendarItem>(Calendar(target, "dvd", startDate, days).Extended(extended).Filters(filters), cancellationToken);

	/// <summary>Gets a combined feed of movie releases and episodes in the date range.</summary>
	/// <param name="target">Whose calendar to read.</param>
	/// <param name="startDate">The first day, in UTC.</param>
	/// <param name="days">How many days to include, up to 33.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="type">Only movies or only shows. Both when null.</param>
	/// <param name="groupByDay">Collapse multiple episodes of a show released on the same day into one entry.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktCalendarItem>> GetMediaAsync(TraktCalendarTarget target, DateTime startDate, int days, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, TraktMediaType? type = null, bool groupByDay = false, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktCalendarItem>(Calendar(target, "media", startDate, days).Extended(extended).Filters(filters).Param("type", type).Param("group", groupByDay ? "day" : null), cancellationToken);

	/// <summary>Gets the most anticipated movie and episode releases in the date range.</summary>
	/// <param name="startDate">The first day, in UTC.</param>
	/// <param name="days">How many days to include.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="type">Only movies or only shows. Both when null.</param>
	/// <param name="groupByDay">Collapse multiple episodes of a show released on the same day into one entry.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktCalendarItem>> GetHotReleasesAsync(DateTime startDate, int days, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, TraktMediaType? type = null, bool groupByDay = false, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktCalendarItem>(TraktRequest.Get(Optional, "calendars/releases/hot/{0}/{1}", startDate, days).Extended(extended).Filters(filters).Param("type", type).Param("group", groupByDay ? "day" : null), cancellationToken);

	/// <summary>Gets the most anticipated season premieres in the date range.</summary>
	/// <param name="startDate">The first day, in UTC.</param>
	/// <param name="days">How many days to include.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktCalendarItem>> GetHotPremieresAsync(DateTime startDate, int days, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktCalendarItem>(TraktRequest.Get(Optional, "calendars/releases/hot/premieres/{0}/{1}", startDate, days).Extended(extended).Filters(filters), cancellationToken);

	/// <summary>Gets the most anticipated finales in the date range.</summary>
	/// <param name="startDate">The first day, in UTC.</param>
	/// <param name="days">How many days to include.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktCalendarItem>> GetHotFinalesAsync(DateTime startDate, int days, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktCalendarItem>(TraktRequest.Get(Optional, "calendars/releases/hot/finales/{0}/{1}", startDate, days).Extended(extended).Filters(filters), cancellationToken);

	/// <summary>Gets the most anticipated new shows in the date range.</summary>
	/// <param name="startDate">The first day, in UTC.</param>
	/// <param name="days">How many days to include.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="filters">Optional filters.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktCalendarItem>> GetHotNewShowsAsync(DateTime startDate, int days, TraktExtended extended = TraktExtended.None, TraktMediaFilters? filters = null, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktCalendarItem>(TraktRequest.Get(Optional, "calendars/releases/hot/new/{0}/{1}", startDate, days).Extended(extended).Filters(filters), cancellationToken);

	private static TraktRequest Calendar(TraktCalendarTarget target, string kind, DateTime startDate, int days) {
		if (days < 1) {
			throw new ArgumentOutOfRangeException(nameof(days), days, "Days must be at least 1.");
		}

		return target == TraktCalendarTarget.My
			? TraktRequest.Get(Required, "calendars/my/" + kind + "/{0}/{1}", startDate, days)
			: TraktRequest.Get(Optional, "calendars/all/" + kind + "/{0}/{1}", startDate, days);
	}

}
