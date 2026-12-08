using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>Countries.</summary>
public sealed class TraktCountriesModule : TraktModule {

	internal TraktCountriesModule(TraktClient client) : base(client) { }

	/// <summary>Gets all countries used for movies or shows.</summary>
	/// <param name="kind">Movies or shows.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktNamedCode>> GetCountriesAsync(TraktMediaKind kind, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktNamedCode>(TraktRequest.Get(None, "countries/{0}", kind), cancellationToken);

}
