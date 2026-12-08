using System;

namespace TraktSharp.Authentication;

/// <summary>Why device sign-in did not complete.</summary>
public enum TraktDeviceAuthorizationFailure {

	/// <summary>The device code is not valid (404).</summary>
	InvalidCode,

	/// <summary>The user already approved this code (409).</summary>
	AlreadyUsed,

	/// <summary>The codes expired before the user approved them (410). Start again.</summary>
	Expired,

	/// <summary>The user denied the request (418).</summary>
	Denied

}

/// <summary>Device sign-in failed. See <see cref="Failure" /> for the reason.</summary>
public sealed class TraktDeviceAuthorizationException : Exception {

	/// <summary>Creates a new instance.</summary>
	public TraktDeviceAuthorizationException(TraktDeviceAuthorizationFailure failure) : base(failure switch {
		TraktDeviceAuthorizationFailure.InvalidCode => "The device code is not valid.",
		TraktDeviceAuthorizationFailure.AlreadyUsed => "The device code has already been used.",
		TraktDeviceAuthorizationFailure.Expired => "The device code expired before the user approved it.",
		_ => "The user denied the sign-in request."
	}) => Failure = failure;

	/// <summary>Why sign-in failed.</summary>
	public TraktDeviceAuthorizationFailure Failure { get; }

}
