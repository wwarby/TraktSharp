using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>Languages.</summary>
public sealed class TraktLanguagesModule : TraktModule {

	internal TraktLanguagesModule(TraktClient client) : base(client) { }

	/// <summary>Gets all languages used for movies or shows.</summary>
	/// <param name="kind">Movies or shows.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktNamedCode>> GetLanguagesAsync(TraktMediaKind kind, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktNamedCode>(TraktRequest.Get(None, "languages/{0}", kind), cancellationToken);

}
