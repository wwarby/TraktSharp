using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>Genres.</summary>
public sealed class TraktGenresModule : TraktModule {

	internal TraktGenresModule(TraktClient client) : base(client) { }

	/// <summary>Gets all genres for movies or shows.</summary>
	/// <param name="kind">Movies or shows.</param>
	/// <param name="includeSubgenres">Include each genre's subgenres.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	public Task<IReadOnlyList<TraktGenre>> GetGenresAsync(TraktMediaKind kind, bool includeSubgenres = false, CancellationToken cancellationToken = default) =>
		Http.SendListAsync<TraktGenre>(TraktRequest.Get(None, "genres/{0}", kind).Extended(includeSubgenres ? TraktExtended.Subgenres : TraktExtended.None), cancellationToken);

}
