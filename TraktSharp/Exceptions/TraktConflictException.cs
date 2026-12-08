using System;

namespace TraktSharp.Exceptions;

/// <summary>
///     409 Conflict: the resource already exists. For check-ins, <see cref="ExpiresAt" /> is when the current check-in
///     ends and a new one can start.
/// </summary>
public class TraktConflictException : TraktException {

	/// <summary>Creates a new instance.</summary>
	public TraktConflictException(string message, TraktErrorContext context, DateTimeOffset? expiresAt) : base(message, context) => ExpiresAt = expiresAt;

	/// <summary>When the conflicting check-in expires, if the API said.</summary>
	public DateTimeOffset? ExpiresAt { get; }

}
