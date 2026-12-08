using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TraktSharp.Http;
using TraktSharp.Models;

namespace TraktSharp.Modules;

/// <summary>Certifications (age ratings).</summary>
public sealed class TraktCertificationsModule : TraktModule {

	internal TraktCertificationsModule(TraktClient client) : base(client) { }

	/// <summary>Gets US certifications for movies or shows.</summary>
	/// <param name="kind">Movies or shows.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <returns>Certifications keyed by country code (currently only <c>us</c>).</returns>
	public Task<IReadOnlyDictionary<string, IReadOnlyList<TraktCertification>>> GetCertificationsAsync(TraktMediaKind kind, CancellationToken cancellationToken = default) =>
		Http.SendAsync<IReadOnlyDictionary<string, IReadOnlyList<TraktCertification>>>(TraktRequest.Get(None, "certifications/{0}", kind), cancellationToken);

}
