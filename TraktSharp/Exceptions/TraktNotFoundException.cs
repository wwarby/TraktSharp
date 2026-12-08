namespace TraktSharp.Exceptions;

/// <summary>404 Not Found: the method exists, but no record was found.</summary>
public class TraktNotFoundException : TraktException {

	/// <summary>Creates a new instance.</summary>
	public TraktNotFoundException(string message, TraktErrorContext context) : base(message, context) { }

}
