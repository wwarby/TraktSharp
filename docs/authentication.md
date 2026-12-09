# Signing in

Most Trakt data is public and needs only your app's Client ID. Anything about a user (their history, ratings, lists, check-ins and scrobbles) needs them to sign in with OAuth. TraktSharp supports the three flows Trakt offers.

First, create an API app at [app.trakt.tv/settings/apps/api](https://app.trakt.tv/settings/apps/api). Note its Client ID and add every redirect URI your app will use. Apps created since late 2026 get only a Client ID: Trakt has deprecated the client secret in favour of PKCE, and recommends sending it, if you have one, only from your own server.

## Which flow?

| Your app | Use |
|---|---|
| TV, console, smart device, command-line tool | [Device flow](#device-flow) |
| Desktop or mobile app | [Authorization code with PKCE](#authorization-code-with-pkce), with a custom-scheme or loopback redirect |
| Web app | [Authorization code with PKCE](#authorization-code-with-pkce), with an https redirect |

## Device flow

The user opens a short URL on their phone or computer and types a code. Your app doesn't need a browser or a redirect URI.

```csharp
using var trakt = new TraktClient("client-id", "client-secret");

var code = await trakt.Authentication.GetDeviceCodeAsync();
Console.WriteLine($"Go to {code.VerificationUrl} and enter {code.UserCode}");

// Polls at the interval Trakt asks for, until the user approves, denies or the code expires.
var token = await trakt.Authentication.PollDeviceTokenAsync(code);
```

`PollDeviceTokenAsync` throws `TraktDeviceAuthorizationException` if the user denies access or the code expires; its `Failure` property says which. Pass a `CancellationToken` to let the user give up early.

## Authorization code with PKCE

The user signs in on trakt.tv in a browser, and Trakt redirects back to your app with a code.

```csharp
using var trakt = new TraktClient(new TraktClientOptions {
	ClientId = "client-id",
	RedirectUri = "http://127.0.0.1:5123/callback"
});

// Creates a random state value and PKCE verifier. Keep this object until the redirect comes back.
var request = trakt.Authentication.CreateAuthorizationRequest();
OpenBrowser(request.AuthorizationUri);

// When the browser lands on your redirect URI:
var token = await trakt.Authentication.ExchangeRedirectAsync(callbackUri, request);
```

`ExchangeRedirectAsync` checks that the `state` matches, reports `error` responses from Trakt as exceptions, and sends the PKCE verifier. If you handle the redirect yourself, call `ExchangeCodeAsync(code, request.CodeVerifier)`.

`CreateAuthorizationRequest` also takes `signup: true` to show Trakt's sign-up page first, and `forceLogin: true` to make the user sign in again even if they have a trakt.tv session.

### In an ASP.NET Core app

Store the request's `State` and `CodeVerifier` between the two requests, for example in the session or an encrypted cookie:

```csharp
app.MapGet("/trakt/login", (HttpContext http, TraktClient trakt) => {
	var request = trakt.Authentication.CreateAuthorizationRequest();
	http.Session.SetString("trakt_state", request.State);
	http.Session.SetString("trakt_verifier", request.CodeVerifier!);
	return Results.Redirect(request.AuthorizationUri.ToString());
});

app.MapGet("/trakt/callback", async (HttpContext http, string code, string state, TraktClient trakt) => {
	if (state != http.Session.GetString("trakt_state")) {
		return Results.BadRequest();
	}

	var token = await trakt.Authentication.ExchangeCodeAsync(code, http.Session.GetString("trakt_verifier"));
	// Save the token for this user. See "Keeping users signed in" below.
	return Results.Redirect("/");
});
```

A web app serves many users, so create a `TraktClient` per user (or per request) with that user's token. The clients can share one `HttpClient`: see [Using TraktSharp with dependency injection](dependency-injection.md).

## Keeping users signed in

Trakt access tokens last three months and come with a refresh token. TraktSharp refreshes the token shortly before it expires, and once more if Trakt rejects it. **Trakt refresh tokens work only once**, so save the token every time it changes, or the user will have to sign in again:

```csharp
trakt.Authentication.AccessTokenChanged += (_, e) => {
	if (e.AccessToken is null) {
		store.Delete();         // Signed out or revoked
	} else {
		store.Save(e.AccessToken);
	}
};

// When your app starts:
trakt.Authentication.AccessToken = store.Load();
```

`TraktAccessToken` is a plain class that serializes with System.Text.Json, Newtonsoft.Json or anything else. It has `ExpiresAtUtc`, `IsExpired()` and `CanRefresh` if you want to check it yourself.

To refresh by hand, call `RefreshAccessTokenAsync()`. To turn automatic refresh off, set `AutoRefreshToken = false` in `TraktClientOptions`.

## Signing out

```csharp
await trakt.Authentication.RevokeAccessTokenAsync();
```

This revokes the token on Trakt and clears it from the client, which raises `AccessTokenChanged` with `null`.

## Public clients

Mobile and desktop apps can't keep a secret, and new Trakt apps don't have one. Leave `ClientSecret` empty and use PKCE or the device flow: TraktSharp sends the PKCE verifier instead of a secret, and leaves `client_secret` out of every request when it isn't set. Set `ClientSecret` only for an older app that has one, and only in code that runs on your own server.
