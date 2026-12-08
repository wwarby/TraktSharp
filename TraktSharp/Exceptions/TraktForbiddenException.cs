namespace TraktSharp.Exceptions;

/// <summary>403 Forbidden: the API key is invalid or the app is not approved.</summary>
public class TraktForbiddenException : TraktException {

	/// <summary>Creates a new instance.</summary>
	public TraktForbiddenException(string message, TraktErrorContext context) : base(message, context) { }

}
