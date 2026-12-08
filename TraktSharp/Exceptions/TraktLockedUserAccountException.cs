namespace TraktSharp.Exceptions;

/// <summary>423 Locked User Account: the user's account is locked or deactivated and they should contact Trakt support.</summary>
public class TraktLockedUserAccountException : TraktException {

	/// <summary>Creates a new instance.</summary>
	public TraktLockedUserAccountException(string message, TraktErrorContext context) : base(message, context) {
		AccountLocked = context.ResponseHeaders.TryGetValue("X-Account-Locked", out var locked) && bool.TryParse(locked, out var l) && l;
		AccountDeactivated = context.ResponseHeaders.TryGetValue("X-Account-Deactivated", out var deactivated) && bool.TryParse(deactivated, out var d) && d;
	}

	/// <summary>The value of the <c>X-Account-Locked</c> header.</summary>
	public bool AccountLocked { get; }

	/// <summary>The value of the <c>X-Account-Deactivated</c> header.</summary>
	public bool AccountDeactivated { get; }

}
