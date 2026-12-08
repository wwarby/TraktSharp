using System;
using System.Net.Http;
using TraktSharp.Authentication;
using TraktSharp.Http;
using TraktSharp.Modules;

namespace TraktSharp;

/// <summary>
///     The entry point to the Trakt API. Create one per app (it is thread-safe) and reuse it. Each property groups the
///     API methods of one area, for example <see cref="Movies" /> or <see cref="Sync" />.
/// </summary>
/// <example>
///     <code>
/// using var client = new TraktClient("my-client-id");
/// var trending = await client.Movies.GetTrendingAsync(limit: 10);
/// </code>
/// </example>
public sealed class TraktClient : IDisposable {

	private readonly HttpClient _httpClient;

	private readonly bool _disposeHttpClient;

	/// <summary>Creates a client with just a Client ID, for public endpoints or with a stored token.</summary>
	/// <param name="clientId">Your app's Client ID.</param>
	/// <param name="clientSecret">Your app's Client Secret, if you use it.</param>
	public TraktClient(string clientId, string? clientSecret = null) : this(new TraktClientOptions { ClientId = clientId, ClientSecret = clientSecret }) { }

	/// <summary>Creates a client.</summary>
	/// <param name="options">Settings for the client.</param>
	/// <param name="httpClient">
	///     An <see cref="HttpClient" /> to use, for example one from <c>IHttpClientFactory</c>. It is not disposed with
	///     the client. If omitted, TraktSharp creates and owns one.
	/// </param>
	public TraktClient(TraktClientOptions options, HttpClient? httpClient = null) {
		Options = options ?? throw new ArgumentNullException(nameof(options));
		if (httpClient == null) {
#if NET
			var handler = new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(5), AutomaticDecompression = System.Net.DecompressionMethods.All };
#else
			var handler = new HttpClientHandler { AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate };
#endif
			_httpClient = new HttpClient(handler) { Timeout = options.Timeout };
			_disposeHttpClient = true;
		} else {
			_httpClient = httpClient;
		}

		Http = new TraktHttp(this, _httpClient);
		Authentication = new TraktAuthentication(this);
		Awards = new TraktAwardsModule(this);
		Calendars = new TraktCalendarsModule(this);
		Certifications = new TraktCertificationsModule(this);
		Checkin = new TraktCheckinModule(this);
		Comments = new TraktCommentsModule(this);
		Countries = new TraktCountriesModule(this);
		Episodes = new TraktEpisodesModule(this);
		Genres = new TraktGenresModule(this);
		Languages = new TraktLanguagesModule(this);
		Lists = new TraktListsModule(this);
		Media = new TraktMediaModule(this);
		Movies = new TraktMoviesModule(this);
		Networks = new TraktNetworksModule(this);
		Notes = new TraktNotesModule(this);
		People = new TraktPeopleModule(this);
		Recommendations = new TraktRecommendationsModule(this);
		Scrobble = new TraktScrobbleModule(this);
		Search = new TraktSearchModule(this);
		Seasons = new TraktSeasonsModule(this);
		Shows = new TraktShowsModule(this);
		SmartLists = new TraktSmartListsModule(this);
		Sync = new TraktSyncModule(this);
		Users = new TraktUsersModule(this);
		WatchNow = new TraktWatchNowModule(this);
	}

	/// <summary>The client's settings.</summary>
	public TraktClientOptions Options { get; }

	/// <summary>OAuth sign-in and the current access token.</summary>
	public TraktAuthentication Authentication { get; }

	/// <summary>Awards and award ceremonies.</summary>
	public TraktAwardsModule Awards { get; }

	/// <summary>Calendars of upcoming shows, movies, streaming and disc releases.</summary>
	public TraktCalendarsModule Calendars { get; }

	/// <summary>Content certifications (age ratings).</summary>
	public TraktCertificationsModule Certifications { get; }

	/// <summary>Check in to a movie or episode.</summary>
	public TraktCheckinModule Checkin { get; }

	/// <summary>Comments, replies, likes and reactions.</summary>
	public TraktCommentsModule Comments { get; }

	/// <summary>Countries.</summary>
	public TraktCountriesModule Countries { get; }

	/// <summary>Episodes by Trakt ID.</summary>
	public TraktEpisodesModule Episodes { get; }

	/// <summary>Genres.</summary>
	public TraktGenresModule Genres { get; }

	/// <summary>Languages.</summary>
	public TraktLanguagesModule Languages { get; }

	/// <summary>Public lists.</summary>
	public TraktListsModule Lists { get; }

	/// <summary>Trending, popular and anticipated movies and shows together.</summary>
	public TraktMediaModule Media { get; }

	/// <summary>Movies.</summary>
	public TraktMoviesModule Movies { get; }

	/// <summary>TV networks.</summary>
	public TraktNetworksModule Networks { get; }

	/// <summary>Private notes on movies, shows, seasons, episodes, people and history.</summary>
	public TraktNotesModule Notes { get; }

	/// <summary>People (cast and crew).</summary>
	public TraktPeopleModule People { get; }

	/// <summary>Personal recommendations.</summary>
	public TraktRecommendationsModule Recommendations { get; }

	/// <summary>Scrobble playback from a media player.</summary>
	public TraktScrobbleModule Scrobble { get; }

	/// <summary>Text and ID search.</summary>
	public TraktSearchModule Search { get; }

	/// <summary>Seasons by Trakt ID.</summary>
	public TraktSeasonsModule Seasons { get; }

	/// <summary>Shows, and their seasons and episodes.</summary>
	public TraktShowsModule Shows { get; }

	/// <summary>Smart lists (lists defined by filters).</summary>
	public TraktSmartListsModule SmartLists { get; }

	/// <summary>The signed-in user's history, collection, watchlist, ratings, favorites and playback progress.</summary>
	public TraktSyncModule Sync { get; }

	/// <summary>Users, profiles, lists, follows and settings.</summary>
	public TraktUsersModule Users { get; }

	/// <summary>Streaming services.</summary>
	public TraktWatchNowModule WatchNow { get; }

	internal TraktHttp Http { get; }

	/// <summary>Raised before each HTTP request is sent.</summary>
	public event EventHandler<TraktRequestEventArgs>? BeforeRequest;

	/// <summary>Raised after each HTTP response is received, including error responses.</summary>
	public event EventHandler<TraktResponseEventArgs>? AfterRequest;

	/// <inheritdoc />
	public void Dispose() {
		if (_disposeHttpClient) {
			_httpClient.Dispose();
		}
	}

	internal void OnBeforeRequest(TraktRequestEventArgs e) => BeforeRequest?.Invoke(this, e);

	internal void OnAfterRequest(TraktResponseEventArgs e) => AfterRequest?.Invoke(this, e);

}
