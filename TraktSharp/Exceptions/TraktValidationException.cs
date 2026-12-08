namespace TraktSharp.Exceptions;

/// <summary>422 Unprocessable Entity: the request failed validation.</summary>
public class TraktValidationException : TraktException {

	/// <summary>Creates a new instance.</summary>
	public TraktValidationException(string message, TraktErrorContext context) : base(message, context) { }

}
