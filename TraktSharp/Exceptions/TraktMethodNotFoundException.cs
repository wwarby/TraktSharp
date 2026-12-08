namespace TraktSharp.Exceptions;

/// <summary>405 Method Not Found: the method doesn't exist.</summary>
public class TraktMethodNotFoundException : TraktException {

	/// <summary>Creates a new instance.</summary>
	public TraktMethodNotFoundException(string message, TraktErrorContext context) : base(message, context) { }

}
