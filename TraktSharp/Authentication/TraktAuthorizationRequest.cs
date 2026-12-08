using System;

namespace TraktSharp.Authentication;

/// <summary>
///     A sign-in request for the authorization code flow, from
///     <see cref="TraktAuthentication.CreateAuthorizationRequest" />. Send the user to <see cref="AuthorizationUri" />,
///     keep this object, and pass it to <see cref="TraktAuthentication.ExchangeRedirectAsync" /> when Trakt redirects back.
/// </summary>
public sealed class TraktAuthorizationRequest {

	internal TraktAuthorizationRequest(Uri authorizationUri, string state, string? codeVerifier, string redirectUri) {
		AuthorizationUri = authorizationUri;
		State = state;
		CodeVerifier = codeVerifier;
		RedirectUri = redirectUri;
	}

	/// <summary>The URL to open in the user's browser.</summary>
	public Uri AuthorizationUri { get; }

	/// <summary>The anti-forgery value Trakt sends back in the redirect.</summary>
	public string State { get; }

	/// <summary>The PKCE code verifier, or <c>null</c> when PKCE is not used.</summary>
	public string? CodeVerifier { get; }

	/// <summary>The redirect URI used for this request.</summary>
	public string RedirectUri { get; }

}
