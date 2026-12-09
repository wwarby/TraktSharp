using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>Awards and award ceremonies.</summary>
public sealed class TraktAwardsModule : TraktModule {

	internal TraktAwardsModule(TraktClient client) : base(client) { }

	/// <summary>Gets all awards Trakt tracks, with their categories.</summary>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <remarks>Limited Access: Trakt only serves this to Premium or specially approved API apps. Other apps get a <see cref="TraktSharp.Exceptions.TraktForbiddenException" />.</remarks>
	public Task<IReadOnlyList<TraktAwardCatalogEntry>> GetAwardsAsync(CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktAwardCatalogEntry>(TraktRequest.Get(None, "awards"), cancellationToken);

	/// <summary>Gets upcoming award ceremonies.</summary>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <remarks>Limited Access: Trakt only serves this to Premium or specially approved API apps. Other apps get a <see cref="TraktSharp.Exceptions.TraktForbiddenException" />.</remarks>
	public Task<IReadOnlyList<TraktAwardCeremony>> GetUpcomingCeremoniesAsync(CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktAwardCeremony>(TraktRequest.Get(None, "awards/ceremonies"), cancellationToken);

}
