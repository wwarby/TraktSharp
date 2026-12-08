using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>TV networks.</summary>
public sealed class TraktNetworksModule : TraktModule {

	internal TraktNetworksModule(TraktClient client) : base(client) { }

	/// <summary>Gets all TV networks.</summary>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktNetwork>> GetNetworksAsync(CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktNetwork>(TraktRequest.Get(None, "networks"), cancellationToken);

}
