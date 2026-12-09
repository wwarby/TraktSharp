# Changelog

## 1.0.0

A rewrite for the current Trakt API. See "Upgrading from 0.x" in the README.

### Added
- Every public Trakt endpoint, including ones added since 2019: media charts, smart lists, notes, comment reactions, favorites, hidden items, awards, watch now, saved filters, people updates and hot release calendars.
- OAuth on `auth.trakt.tv` with PKCE, state checks and the device flow, plus automatic token refresh and an `AccessTokenChanged` event.
- Retries for rate limits and transient errors, and typed exceptions for every status code.
- Paging metadata and `TraktPaging` helpers.
- Cancellation on every call, nullable annotations and a .NET 10 target.
- A cross-platform console sample.
- `TraktSharp.Extensions.DependencyInjection`: `AddTraktClient` and `ITraktClientFactory` for apps that use `IHttpClientFactory`.
- Guides for sign-in, syncing, scrobbling, errors and rate limits, images, dependency injection and migrating from 0.x.
- About 1,000 tests, including checks of every route, query parameter and model field against Trakt's official API definitions, and a read-only live smoke test.

### Changed
- System.Text.Json replaces Newtonsoft.Json.
- One pooled `HttpClient` per client, or bring your own.
- Every method is async and returns plain models.

### Fixed
- Box office movies called the anticipated endpoint.
- The refresh token was lost after exchanging an authorization code.
- A new `HttpClient` was created for every request.
- IDs and slugs in paths were lowercased.
- Out-of-date staging and OAuth URLs.

### Removed
- The WPF example.
- Login and "simple auth" endpoints, which Trakt no longer supports.

## 0.3.0 (April 2019)
- Added anticipated, box office, played, collected and watched charts for movies and shows.

## 0.2.0 (March 2019)
- .NET Standard 2.0, plus updates from @WilliamABradley.

## 0.1.0 (2014)
- First public release.
