using System;
using System.Text.Json;
using TraktSharp.Serialization;

namespace TraktSharp.Exceptions;

/// <summary>
///     429 Too Many Requests. TraktSharp retries these automatically (see <see cref="TraktClientOptions.MaxRetries" />);
///     this is thrown when the retries run out.
/// </summary>
public class TraktRateLimitExceededException : TraktException {

	/// <summary>Creates a new instance.</summary>
	public TraktRateLimitExceededException(string message, TraktErrorContext context, TimeSpan? retryAfter) : base(message, context) {
		RetryAfter = retryAfter;
		if (context.ResponseHeaders.TryGetValue("X-Ratelimit", out var json)) {
			try {
				RateLimit = JsonSerializer.Deserialize<TraktRateLimit>(json, TraktJson.Options);
			} catch (JsonException) {
				// The header is optional debugging information; ignore it if it can't be read.
			}
		}
	}

	/// <summary>How long to wait before retrying, from the <c>Retry-After</c> header.</summary>
	public TimeSpan? RetryAfter { get; }

	/// <summary>The rate limit bucket that was exceeded, from the <c>X-Ratelimit</c> header.</summary>
	public TraktRateLimit? RateLimit { get; }

}

/// <summary>A rate limit bucket, as described by the <c>X-Ratelimit</c> header.</summary>
public sealed class TraktRateLimit {

	/// <summary>The bucket name, for example <c>AUTHED_API_GET_LIMIT</c>.</summary>
	public string? Name { get; set; }

	/// <summary>The length of the window, in seconds.</summary>
	public int? Period { get; set; }

	/// <summary>The number of calls allowed per window.</summary>
	public int? Limit { get; set; }

	/// <summary>The number of calls left in the current window.</summary>
	public int? Remaining { get; set; }

	/// <summary>When the window resets.</summary>
	public DateTimeOffset? Until { get; set; }

}
