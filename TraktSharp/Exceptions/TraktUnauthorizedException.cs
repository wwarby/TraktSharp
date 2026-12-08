namespace TraktSharp.Exceptions;

/// <summary>401 Unauthorized: OAuth must be provided, or the access token is invalid or expired.</summary>
public class TraktUnauthorizedException : TraktException {

	/// <summary>Creates a new instance.</summary>
	public TraktUnauthorizedException(string message, TraktErrorContext context) : base(message, context) { }

}
