# Contributing to TraktSharp

Bug reports, fixes and new endpoints are welcome.

## Building and testing

You need the .NET 10 SDK.

```
dotnet build TraktSharp.slnx
dotnet test TraktSharp.Tests
```

The tests run offline against recorded responses and a fake HTTP handler. To check a change against the real API, run the [live smoke test](README.md#live-smoke-test) with your own Trakt API app.

## When Trakt changes its API

Trakt publishes its API definitions at [github.com/trakt/trakt-api](https://github.com/trakt/trakt-api). TraktSharp's tests check every route, query parameter and model field against two files generated from them, `TraktSharp.Tests/Contracts/routes.txt` and `fields.txt`.

1. Clone or pull `trakt-api`.
2. Run `tools/contracts/update.sh <path to trakt-api>` (needs Python 3).
3. Run the tests. `RouteCoverageTests` fails for routes that changed, and `ModelContractTests` for renamed fields.
4. To find routes TraktSharp doesn't call yet, compare `routes.txt` with the requests the module methods make. `RouteCoverageTests` lists every method's route.

## Adding an endpoint

1. Add a method to the module for its first path segment, in `TraktSharp/Modules`. Follow the neighbouring methods: async, a `CancellationToken` last, `TraktPagedList<T>` for paged results, and `Required`, `Optional` or `None` for OAuth as the contract says.
2. Add or extend models in `TraktSharp/Models`. Models inherit `TraktObject`, use nullable properties, and rely on snake_case naming instead of `[JsonPropertyName]` where possible.
3. Write an XML doc comment for every public member. The build fails without one.
4. Add a test in `TraktSharp.Tests/Modules` that checks the request, and a JSON fixture in `TraktSharp.Tests/Response` if the response is new.
5. Add a line to `CHANGELOG.md`.

## Style

`.editorconfig` sets the formatting: tabs and braces on the same line. The build treats warnings as errors.

## Releasing

Maintainers: update the version in the two `.csproj` files and `CHANGELOG.md`, then publish a GitHub release with a tag such as `v1.0.1`. The release workflow builds, tests and pushes both packages to NuGet. It uses NuGet trusted publishing (a policy on the nuget.org account that owns the packages, for this repository and `release.yml`), so no API key is stored in the repository.
