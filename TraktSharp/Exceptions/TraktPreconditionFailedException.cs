namespace TraktSharp.Exceptions;

/// <summary>412 Precondition Failed: the request must use the <c>application/json</c> content type.</summary>
public class TraktPreconditionFailedException : TraktException {

	/// <summary>Creates a new instance.</summary>
	public TraktPreconditionFailedException(string message, TraktErrorContext context) : base(message, context) { }

}
