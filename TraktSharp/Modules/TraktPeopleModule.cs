using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>People: biographies, filmographies, awards and update feeds.</summary>
public sealed class TraktPeopleModule : TraktModule {

	internal TraktPeopleModule(TraktClient client) : base(client) { }

	/// <summary>Gets a person.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="extended">Use <see cref="TraktExtended.Full" /> for the biography and images.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPerson> GetPersonAsync(string id, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktPerson>(TraktRequest.Get(None, "people/{0}", id).Extended(extended), cancellationToken);

	/// <summary>Gets the movies a person has been in (cast) or worked on (crew, grouped by department).</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktCredits> GetMovieCreditsAsync(string id, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktCredits>(TraktRequest.Get(None, "people/{0}/movies", id).Extended(extended), cancellationToken);

	/// <summary>Gets the shows a person has been in (cast) or worked on (crew, grouped by department).</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktCredits> GetShowCreditsAsync(string id, TraktExtended extended = TraktExtended.None, CancellationToken cancellationToken = default) =>
		Http.SendAsync<TraktCredits>(TraktRequest.Get(None, "people/{0}/shows", id).Extended(extended), cancellationToken);

	/// <summary>Gets lists that contain the person. Trakt marks this endpoint as deprecated.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="type">Which kind of list.</param>
	/// <param name="sort">Sort order.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	[Obsolete("Trakt has deprecated this endpoint.")]
	public Task<TraktPagedList<TraktList>> GetListsAsync(string id, TraktListType type = TraktListType.Personal, TraktListSort sort = TraktListSort.Popular, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktList>(TraktRequest.Get(None, "people/{0}/lists/{1}/{2}", id, type, sort).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets the awards and nominations a person has received.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <remarks>Limited Access: Trakt only serves this to Premium or specially approved API apps. Other apps get a <see cref="TraktSharp.Exceptions.TraktForbiddenException" />.</remarks>
	public Task<IReadOnlyList<TraktAward>> GetAwardsAsync(string id, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktAward>(TraktRequest.Get(None, "people/{0}/awards", id), cancellationToken);

	/// <summary>Gets people updated since a date. Each item has <c>UpdatedAt</c> and <c>Person</c>.</summary>
	/// <param name="startDate">Updated on or after this date (UTC), at most 30 days ago.</param>
	/// <param name="extended">Extra information to include.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<TraktChartItem>> GetUpdatesAsync(DateTimeOffset startDate, TraktExtended extended = TraktExtended.None, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<TraktChartItem>(TraktRequest.Get(None, "people/updates/{0}", startDate).Extended(extended).Page(page, limit), cancellationToken);

	/// <summary>Gets the Trakt IDs of people updated since a date.</summary>
	/// <param name="startDate">Updated on or after this date (UTC), at most 30 days ago.</param>
	/// <param name="page">Page number, from 1.</param>
	/// <param name="limit">Items per page, up to 100.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<TraktPagedList<long>> GetUpdatedIdsAsync(DateTimeOffset startDate, int? page = null, int? limit = null, CancellationToken cancellationToken = default) =>
		Http.SendPagedAsync<long>(TraktRequest.Get(None, "people/updates/id/{0}", startDate).Page(page, limit), cancellationToken);

	/// <summary>Reports a problem with a person's data. Requires OAuth.</summary>
	/// <param name="id">Trakt ID, Trakt slug or IMDb ID.</param>
	/// <param name="reason">The problem.</param>
	/// <param name="message">More detail.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task ReportAsync(string id, TraktReportReason reason, string? message = null, CancellationToken cancellationToken = default) =>
		Http.SendAsync(TraktRequest.Post(Required, "people/{0}/report", id).WithBody(new TraktReport { Reason = reason, Message = message }), cancellationToken);

}
