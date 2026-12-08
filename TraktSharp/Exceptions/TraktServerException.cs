namespace TraktSharp.Exceptions;

/// <summary>A 5xx response: the Trakt API failed or is unavailable. Requests that fail this way are retried automatically where it is safe.</summary>
public class TraktServerException : TraktException {

	/// <summary>Creates a new instance.</summary>
	public TraktServerException(string message, TraktErrorContext context) : base(message, context) { }

}
