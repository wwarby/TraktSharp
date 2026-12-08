namespace TraktSharp.Exceptions;

/// <summary>400 Bad Request: the request couldn't be parsed.</summary>
public class TraktBadRequestException : TraktException {

	/// <summary>Creates a new instance.</summary>
	public TraktBadRequestException(string message, TraktErrorContext context) : base(message, context) { }

}
