namespace TraktSharp.Http;

/// <summary>Whether an endpoint needs an OAuth access token.</summary>
internal enum TraktAuthRequirement {

	/// <summary>The endpoint is public. The token is never sent.</summary>
	None,

	/// <summary>The token is sent when available, so responses include the user's data.</summary>
	Optional,

	/// <summary>The endpoint needs a signed-in user.</summary>
	Required

}
