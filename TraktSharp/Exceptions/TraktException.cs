using System;
using System.Collections.Generic;
using System.Net;

namespace TraktSharp.Exceptions;

/// <summary>
///     The Trakt API returned an error. Catch this to handle every API error, or one of its subclasses to handle a
///     specific status code.
/// </summary>
public class TraktException : Exception {

	/// <summary>Creates a new instance.</summary>
	public TraktException(string message, TraktErrorContext context, Exception? innerException = null) : base(message, innerException) {
		StatusCode = context.StatusCode;
		Error = context.Error;
		ErrorDescription = context.ErrorDescription;
		RequestMethod = context.RequestMethod;
		RequestUri = context.RequestUri;
		RequestBody = context.RequestBody;
		ResponseBody = context.ResponseBody;
		ResponseHeaders = context.ResponseHeaders;
	}

	/// <summary>The HTTP status code of the response.</summary>
	public HttpStatusCode StatusCode { get; }

	/// <summary>The <c>error</c> value from the response body, when the API sent one.</summary>
	public string? Error { get; }

	/// <summary>The <c>error_description</c> value from the response body, when the API sent one.</summary>
	public string? ErrorDescription { get; }

	/// <summary>The HTTP method of the request.</summary>
	public string RequestMethod { get; }

	/// <summary>The URI of the request.</summary>
	public Uri? RequestUri { get; }

	/// <summary>The JSON body of the request, if any.</summary>
	public string? RequestBody { get; }

	/// <summary>The raw body of the response, if any.</summary>
	public string? ResponseBody { get; }

	/// <summary>The response headers, keyed case-insensitively.</summary>
	public IReadOnlyDictionary<string, string> ResponseHeaders { get; }

}

/// <summary>Details of a failed request, used to build a <see cref="TraktException" />.</summary>
public sealed class TraktErrorContext {

	/// <summary>The HTTP status code of the response.</summary>
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The <c>error</c> value from the response body.</summary>
	public string? Error { get; set; }

	/// <summary>The <c>error_description</c> value from the response body.</summary>
	public string? ErrorDescription { get; set; }

	/// <summary>The HTTP method of the request.</summary>
	public string RequestMethod { get; set; } = string.Empty;

	/// <summary>The URI of the request.</summary>
	public Uri? RequestUri { get; set; }

	/// <summary>The JSON body of the request.</summary>
	public string? RequestBody { get; set; }

	/// <summary>The raw body of the response.</summary>
	public string? ResponseBody { get; set; }

	/// <summary>The response headers.</summary>
	public IReadOnlyDictionary<string, string> ResponseHeaders { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

}
