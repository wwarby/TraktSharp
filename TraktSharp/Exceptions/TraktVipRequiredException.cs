using System;

namespace TraktSharp.Exceptions;

/// <summary>426 VIP Only: the method needs a Trakt VIP account. Offer the user <see cref="UpgradeUri" />.</summary>
public class TraktVipRequiredException : TraktException {

	/// <summary>The default upgrade page, used when the API does not send <c>X-Upgrade-URL</c>.</summary>
	public static readonly Uri DefaultUpgradeUri = new("https://app.trakt.tv/vip");

	/// <summary>Creates a new instance.</summary>
	public TraktVipRequiredException(string message, TraktErrorContext context) : base(message, context) =>
		UpgradeUri = context.ResponseHeaders.TryGetValue("X-Upgrade-URL", out var url) && Uri.TryCreate(url, UriKind.Absolute, out var uri) ? uri : DefaultUpgradeUri;

	/// <summary>Where the user can upgrade to VIP.</summary>
	public Uri UpgradeUri { get; }

}
