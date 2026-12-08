using TraktSharp.Http;

namespace TraktSharp.Modules;

/// <summary>Base class for the groups of API methods on <see cref="TraktClient" />.</summary>
public abstract class TraktModule {

	private protected TraktModule(TraktClient client) => Client = client;

	/// <summary>The client this module belongs to.</summary>
	public TraktClient Client { get; }

	private protected TraktHttp Http => Client.Http;

	private protected const TraktAuthRequirement None = TraktAuthRequirement.None;

	private protected const TraktAuthRequirement Optional = TraktAuthRequirement.Optional;

	private protected const TraktAuthRequirement Required = TraktAuthRequirement.Required;

}
