using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>Streaming services and where to watch.</summary>
public sealed class TraktWatchNowModule : TraktModule {

	internal TraktWatchNowModule(TraktClient client) : base(client) { }

	/// <summary>Gets streaming services, grouped by country code.</summary>
	/// <param name="country">A two-letter country code, or <c>null</c> for all countries.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <remarks>Limited Access: Trakt only serves this to Premium or specially approved API apps. Other apps get a <see cref="TraktSharp.Exceptions.TraktForbiddenException" />.</remarks>
	public Task<IReadOnlyDictionary<string, IReadOnlyList<TraktWatchNowSource>>> GetSourcesAsync(string? country = null, CancellationToken cancellationToken = default) =>
		Http.SendAsync<IReadOnlyDictionary<string, IReadOnlyList<TraktWatchNowSource>>>(country == null ? TraktRequest.Get(None, "watchnow/sources") : TraktRequest.Get(None, "watchnow/sources/{0}", country), cancellationToken);

	internal static Task<IReadOnlyDictionary<string, TraktWatchNowCountry>> GetWatchNowAsync(TraktHttp http, string template, object[] args, string? country, TraktWatchNowLinks links, bool includeStreamingRanks, CancellationToken cancellationToken) {
		var request = country == null
			? TraktRequest.Get(Optional, template, args)
			: TraktRequest.Get(Optional, template + "/{" + args.Length + "}", args.Concat(new object[] { country }).ToArray());
		return http.SendAsync<IReadOnlyDictionary<string, TraktWatchNowCountry>>(request.Param("links", links == TraktWatchNowLinks.None ? null : (TraktWatchNowLinks?) links).Extended(includeStreamingRanks ? TraktExtended.StreamingRanks : TraktExtended.None), cancellationToken);
	}

}
