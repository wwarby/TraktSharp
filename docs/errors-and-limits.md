# Errors, rate limits and retries

## Exceptions

When Trakt returns an error, TraktSharp throws a subclass of `TraktException`. Every one carries:

| Property | |
|---|---|
| `StatusCode` | The HTTP status |
| `Error`, `ErrorDescription` | Trakt's error code and message, when it sends them |
| `RequestMethod`, `RequestUri`, `RequestBody` | What was sent |
| `ResponseBody`, `ResponseHeaders` | What came back |

| Status | Exception | When |
|---|---|---|
| 400 | `TraktBadRequestException` | The request couldn't be parsed |
| 401 | `TraktUnauthorizedException` | No token, or the token was revoked and couldn't be refreshed |
| 403 | `TraktForbiddenException` | The Client ID is wrong, the user hasn't approved your app, or the method is a Limited Access one your app isn't entitled to (see below) |
| 404 | `TraktNotFoundException` | The movie, user, list or other item doesn't exist |
| 405 | `TraktMethodNotFoundException` | |
| 409 | `TraktConflictException` | Already checked in (`ExpiresAt` says until when), or already scrobbled |
| 412 | `TraktPreconditionFailedException` | |
| 420 | `TraktAccountLimitExceededException` | The user hit a limit for non-VIP accounts, such as the number of lists |
| 422 | `TraktValidationException` | For example, a comment that is too short |
| 423 | `TraktLockedUserAccountException` | `AccountLocked` and `AccountDeactivated` say why |
| 426 | `TraktVipRequiredException` | The method needs Trakt VIP. Send the user to `UpgradeUri` |
| 429 | `TraktRateLimitExceededException` | Still rate limited after retrying. `RetryAfter` and `RateLimit` give the details |
| 5xx | `TraktServerException` | Trakt is down or overloaded |

### Limited Access methods

Trakt serves some endpoints only to [Premium](https://developer.trakt.tv/docs/premium) or specially approved API apps, and answers `403` to everyone else. In TraktSharp these are the awards methods, the watch-now and JustWatch methods, and `Users.GetSocialActivityAsync`. Their XML docs say "Limited Access", so your IDE shows it.

Problems that happen before a request is sent throw the usual .NET exceptions: `ArgumentException` for arguments that can't make a valid request (an empty search query, progress over 100), and `InvalidOperationException` for a method that needs a signed-in user when there isn't one.

```csharp
try {
	await trakt.Lists.LikeAsync("my-list");
} catch (TraktNotFoundException) {
	// The list was deleted
} catch (TraktVipRequiredException ex) {
	ShowUpgradePrompt(ex.UpgradeUri);
} catch (TraktException ex) {
	logger.LogError(ex, "Trakt returned {Status}: {Body}", ex.StatusCode, ex.ResponseBody);
}
```

## Rate limits

Trakt limits how often each signed-in user, and each app and public IP address for anonymous calls, can call the API. For standard apps the [current limits](https://developer.trakt.tv/docs/rate-limiting) are 500 GET calls every 5 minutes, and 1 POST, PUT or DELETE call per second. Premium apps get more. Trakt changes these from time to time, so don't hard-code them.

When Trakt returns 429, TraktSharp waits for the time in the `Retry-After` header (or backs off exponentially if there isn't one) and tries again, up to `MaxRetries` times. Only if it still fails do you get a `TraktRateLimitExceededException`.

To stay well within the limits:

- Use `Sync.GetLastActivitiesAsync` to sync only what changed. See [Syncing](syncing.md).
- Ask for bigger pages (`limit: 100` or more) rather than many small ones.
- Send several items in one `Sync` call rather than one call per item.
- Cache public data such as genres, countries and certifications.
- Calls with a user's token count against that user's allowance, not your app's shared anonymous one. TraktSharp sends the token to endpoints where it is optional (`SendTokenWhenOptional`).

## Retries

| Response | Retried? |
|---|---|
| 429 | Yes, for every method, after `Retry-After` |
| 500, 502, 503, 504, 520, 521, 522 | GET only, with exponential backoff and jitter |
| 401 with an expired token | Once, after refreshing the token |
| Anything else | No |

Writes aren't retried on server errors, because the first attempt might have worked.

Tune retries with `TraktClientOptions`:

```csharp
new TraktClientOptions {
	ClientId = "...",
	MaxRetries = 5,                              // default 3; 0 turns retries off
	RetryBaseDelay = TimeSpan.FromSeconds(2),    // first backoff, doubled each time
	MaxRetryDelay = TimeSpan.FromSeconds(30)     // cap on any single wait, including Retry-After
};
```

Every call takes a `CancellationToken`, which also stops a retry wait.

## Logging

`BeforeRequest` and `AfterRequest` fire for every HTTP request, including retries and token refreshes:

```csharp
trakt.AfterRequest += (_, e) =>
	logger.LogDebug("{Method} {Uri} -> {Status} in {Elapsed} (attempt {Attempt})",
		e.Request.Method, e.Request.RequestUri, (int) e.Response.StatusCode, e.Elapsed, e.Attempt);
```

`BeforeRequest` can also add headers to the outgoing request.
