using System;
using System.Net.Http;

namespace TraktSharp;

/// <summary>Raised before each HTTP request is sent. Useful for logging.</summary>
public sealed class TraktRequestEventArgs : EventArgs {

	internal TraktRequestEventArgs(HttpRequestMessage request, string? requestBody, int attempt) {
		Request = request;
		RequestBody = requestBody;
		Attempt = attempt;
	}

	/// <summary>The request about to be sent. Headers can be added here.</summary>
	public HttpRequestMessage Request { get; }

	/// <summary>The JSON body, if any.</summary>
	public string? RequestBody { get; }

	/// <summary>1 for the first attempt, higher for retries.</summary>
	public int Attempt { get; }

}

/// <summary>Raised after each HTTP response is received. Useful for logging.</summary>
public sealed class TraktResponseEventArgs : EventArgs {

	internal TraktResponseEventArgs(HttpRequestMessage request, string? requestBody, HttpResponseMessage response, string responseBody, TimeSpan elapsed, int attempt) {
		Request = request;
		RequestBody = requestBody;
		Response = response;
		ResponseBody = responseBody;
		Elapsed = elapsed;
		Attempt = attempt;
	}

	/// <summary>The request that was sent.</summary>
	public HttpRequestMessage Request { get; }

	/// <summary>The JSON body of the request, if any.</summary>
	public string? RequestBody { get; }

	/// <summary>The response.</summary>
	public HttpResponseMessage Response { get; }

	/// <summary>The response body as text.</summary>
	public string ResponseBody { get; }

	/// <summary>How long the request took.</summary>
	public TimeSpan Elapsed { get; }

	/// <summary>1 for the first attempt, higher for retries.</summary>
	public int Attempt { get; }

}
