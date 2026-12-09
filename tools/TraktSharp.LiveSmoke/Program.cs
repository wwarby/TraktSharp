// TraktSharp live smoke test.
//
// Calls every read-only (GET) method in TraktSharp against the real Trakt API and writes a Markdown report that lists,
// for each method, whether the call worked and which JSON fields Trakt sent that TraktSharp does not model yet.
//
// It never changes anything on your Trakt account: a guard handler refuses every request that is not a GET, apart from
// the OAuth device-flow calls used to sign in.
//
//   TRAKT_CLIENT_ID=... [TRAKT_CLIENT_SECRET=...] dotnet run --project tools/TraktSharp.LiveSmoke -- [--sign-in] [--report path.md]
//
// Without --sign-in (and without a saved token) only public methods are tested. With --sign-in the tool shows a device
// code to approve at trakt.tv/activate, saves the token to ~/.traktsharp/smoke-token.json and tests the signed-in
// methods too.

using System.Net;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using TraktSharp;
using TraktSharp.Authentication;
using TraktSharp.Exceptions;
using TraktSharp.LiveSmoke;
using TraktSharp.Models;
using TraktSharp.Modules;
using TraktSharp.Serialization;

var signIn = args.Contains("--sign-in");
var reportIndex = Array.IndexOf(args, "--report");
var reportPath = reportIndex >= 0 && reportIndex + 1 < args.Length ? args[reportIndex + 1] : "live-smoke-report.md";
var only = args.SkipWhile(a => a != "--only").Skip(1).FirstOrDefault();

if (args.Contains("--self-test")) {
	// Checks the unmapped-field finder against a hand-written response.
	var found = new SortedSet<string>(StringComparer.Ordinal);
	var sample = JsonSerializer.Deserialize<List<TraktChartItem>>("[{\"watchers\":1,\"brand_new\":2,\"movie\":{\"title\":\"x\",\"ids\":{\"trakt\":1,\"newid\":3},\"surprise\":{}}}]", TraktJson.Options);
	UnmappedFields.Collect(sample, "$", found, new HashSet<object>(ReferenceEqualityComparer.Instance));
	Console.WriteLine(string.Join(", ", found));
	return found.SetEquals(["[].brand_new", "[].movie.ids.newid", "[].movie.surprise"]) ? 0 : 3;
}

var clientId = Environment.GetEnvironmentVariable("TRAKT_CLIENT_ID");
if (string.IsNullOrWhiteSpace(clientId)) {
	Console.Error.WriteLine("Set TRAKT_CLIENT_ID to your Trakt API app's Client ID (and TRAKT_CLIENT_SECRET only if the app has one).");
	return 1;
}

var tokenDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".traktsharp");
var tokenFile = Path.Combine(tokenDir, "smoke-token.json");

// 1. Work out which HTTP method each module method sends, without touching the network.
var methods = ProbeMethods();
var gets = methods.Where(m => m.HttpMethod == "GET").ToList();
Console.WriteLine($"{methods.Count} module methods, {gets.Count} of them read-only GETs.");

// 2. A real client whose HttpClient refuses anything that could change data.
var guard = new ReadOnlyGuardHandler(new HttpClientHandler { AutomaticDecompression = DecompressionMethods.All });
using var http = new HttpClient(guard) { Timeout = TimeSpan.FromSeconds(60) };
using var trakt = new TraktClient(new TraktClientOptions {
	ClientId = clientId,
	ClientSecret = Environment.GetEnvironmentVariable("TRAKT_CLIENT_SECRET"),
	UserAgent = "TraktSharp.LiveSmoke/1.0",
	AccessToken = File.Exists(tokenFile) ? JsonSerializer.Deserialize<TraktAccessToken>(File.ReadAllText(tokenFile)) : null
}, http);

trakt.Authentication.AccessTokenChanged += (_, e) => {
	Directory.CreateDirectory(tokenDir);
	if (e.AccessToken == null) {
		File.Delete(tokenFile);
	} else {
		File.WriteAllText(tokenFile, JsonSerializer.Serialize(e.AccessToken));
	}
};

string? lastBody = null;
string? lastUrl = null;
trakt.AfterRequest += (_, e) => {
	lastUrl = $"{e.Request.Method} {e.Request.RequestUri?.PathAndQuery}";
	if ((int) e.Response.StatusCode is >= 200 and < 300) {
		lastBody = e.ResponseBody;
	}
};

if (signIn && !trakt.Authentication.IsAuthenticated) {
	var code = await trakt.Authentication.GetDeviceCodeAsync();
	Console.WriteLine($"Open {code.VerificationUrl} and enter {code.UserCode}. Waiting...");
	await trakt.Authentication.PollDeviceTokenAsync(code);
}

var authed = trakt.Authentication.IsAuthenticated;
Console.WriteLine(authed ? "Signed in: testing public and signed-in methods." : "Not signed in: testing public methods only.");

// 3. Discover real IDs to call the methods with.
var samples = await Samples.DiscoverAsync(trakt, authed);
Console.WriteLine($"Sample values: {string.Join(", ", samples.Describe())}");

// 4. Call every GET.
var results = new List<Result>();
foreach (var m in gets.Where(m => only == null || m.Name.Contains(only, StringComparison.OrdinalIgnoreCase))) {
	var args2 = new object?[m.Info.GetParameters().Length];
	string? missing = null;
	foreach (var p in m.Info.GetParameters()) {
		if (!samples.TryGetValue(m.Module, p, out var value)) {
			missing = p.Name;
			break;
		}

		args2[p.Position] = value;
	}

	if (missing != null) {
		results.Add(new Result(m.Name, "skipped", $"no sample value for `{missing}`", null, []));
		continue;
	}

	if (m.Info.GetCustomAttribute<ObsoleteAttribute>() is { } obsolete) {
		results.Add(new Result(m.Name, "skipped", $"obsolete: {obsolete.Message}", null, []));
		continue;
	}

	lastBody = null;
	lastUrl = null;
	try {
		var task = (Task) m.Info.Invoke(m.Instance(trakt), args2)!;
		await task;
		var unmapped = new SortedSet<string>(StringComparer.Ordinal);
		if (m.Info.ReturnType.IsGenericType) {
			// Look at what the library actually produced: any field it didn't map lands in a TraktObject's AdditionalData.
			var result = task.GetType().GetProperty("Result")!.GetValue(task);
			UnmappedFields.Collect(result, "$", unmapped, new HashSet<object>(ReferenceEqualityComparer.Instance));
		}

		results.Add(new Result(m.Name, "ok", null, lastUrl, unmapped));
		Console.WriteLine($"  ok    {m.Name}{(unmapped.Count > 0 ? $"  ({unmapped.Count} unmapped)" : string.Empty)}");
	} catch (Exception ex) {
		var inner = ex is TargetInvocationException { InnerException: { } i } ? i : ex;
		var (status, detail) = inner switch {
			InvalidOperationException when !authed && inner.Message.Contains("signed-in", StringComparison.Ordinal) => ("skipped", "needs sign-in"),
			TraktUnauthorizedException when !authed => ("skipped", "needs sign-in"),
			TraktVipRequiredException => ("skipped", "VIP only"),
			TraktForbiddenException when IsLimitedAccess(m.Info) => ("skipped", "Limited Access endpoint: this API app isn't entitled to it (403)"),
			TraktException te => ("FAIL", $"HTTP {(int) te.StatusCode} {te.Error} {te.ErrorDescription} {Trim(te.ResponseBody)}".Trim()),
			_ => ("FAIL", $"{inner.GetType().Name}: {inner.Message}")
		};
		results.Add(new Result(m.Name, status, detail, lastUrl, []));
		Console.WriteLine($"  {status,-5} {m.Name}  {detail}");
	}

	await Task.Delay(250);
}

// 5. Report.
var sb = new StringBuilder();
sb.AppendLine("# TraktSharp live smoke test").AppendLine();
sb.AppendLine($"Run {DateTimeOffset.Now:yyyy-MM-dd HH:mm zzz}, {(authed ? "signed in" : "not signed in")}. ")
	.AppendLine($"{results.Count(r => r.Status == "ok")} ok, {results.Count(r => r.Status == "FAIL")} failed, {results.Count(r => r.Status == "skipped")} skipped, of {results.Count} GET methods.").AppendLine();
sb.AppendLine("| Method | Result | Request | Detail |").AppendLine("|---|---|---|---|");
foreach (var r in results.OrderBy(r => r.Status == "FAIL" ? 0 : r.Status == "ok" ? 2 : 1).ThenBy(r => r.Name)) {
	var detail = r.Detail ?? (r.Unmapped.Count > 0 ? "unmapped: " + string.Join(", ", r.Unmapped.Select(u => $"`{u}`")) : string.Empty);
	sb.AppendLine($"| {r.Name} | {r.Status} | `{r.Url}` | {detail.Replace("|", "\\|")} |");
}

File.WriteAllText(reportPath, sb.ToString());
Console.WriteLine();
Console.WriteLine($"Report written to {Path.GetFullPath(reportPath)}");
return results.Any(r => r.Status == "FAIL") ? 2 : 0;

static bool IsLimitedAccess(MethodInfo info) => TraktSharp.LiveSmoke.LimitedAccess.Methods.Value.Contains(info);

static string Trim(string? s) => s == null ? string.Empty : s.Length > 200 ? s[..200] + "..." : s;

// Calls each module method on an offline client to record which HTTP method it uses.
static List<ModuleMethod> ProbeMethods() {
	var probe = new ProbeHandler();
	using var client = new TraktClient(new TraktClientOptions {
		ClientId = "probe",
		MaxRetries = 0,
		AccessToken = new TraktAccessToken { AccessToken = "probe", ExpiresIn = 86400, CreatedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds() }
	}, new HttpClient(probe));

	var list = new List<ModuleMethod>();
	foreach (var prop in typeof(TraktClient).GetProperties().Where(p => typeof(TraktModule).IsAssignableFrom(p.PropertyType))) {
		foreach (var info in prop.PropertyType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)) {
			probe.LastMethod = null;
			try {
				var task = (Task) info.Invoke(prop.GetValue(client), info.GetParameters().Select(Samples.Dummy).ToArray())!;
				task.GetAwaiter().GetResult();
			} catch {
				// The probe handler fails every request; only the method it saw matters.
			}

			list.Add(new ModuleMethod(prop.Name, $"{prop.Name}.{info.Name}({string.Join(", ", info.GetParameters().Where(p => !p.HasDefaultValue).Select(p => p.Name))})", info, probe.LastMethod ?? "?", c => prop.GetValue(c)!));
		}
	}

	return list;
}

namespace TraktSharp.LiveSmoke {

	// Methods whose XML docs say Trakt limits access to them (403 for most apps), read from TraktSharp.xml.
	internal static class LimitedAccess {
		public static readonly Lazy<HashSet<MethodInfo>> Methods = new(() => {
			var set = new HashSet<MethodInfo>();
			var xmlPath = Path.ChangeExtension(typeof(TraktClient).Assembly.Location, ".xml");
			if (!File.Exists(xmlPath)) {
				return set;
			}

			var limited = System.Xml.Linq.XDocument.Load(xmlPath).Descendants("member")
				.Where(e => (e.Element("remarks")?.Value ?? string.Empty).Contains("Limited Access", StringComparison.Ordinal))
				.Select(e => (string) e.Attribute("name")!)
				.ToHashSet(StringComparer.Ordinal);
			foreach (var type in typeof(TraktClient).Assembly.GetExportedTypes().Where(t => typeof(TraktModule).IsAssignableFrom(t))) {
				foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)) {
					if (limited.Any(n => n.StartsWith($"M:{type.FullName}.{method.Name}", StringComparison.Ordinal))) {
						set.Add(method);
					}
				}
			}

			return set;
		});
	}

	internal sealed record ModuleMethod(string Module, string Name, MethodInfo Info, string HttpMethod, Func<TraktClient, object> Instance);

	internal sealed record Result(string Name, string Status, string? Detail, string? Url, IReadOnlyCollection<string> Unmapped);

	internal sealed class ProbeHandler : HttpMessageHandler {

		public string? LastMethod { get; set; }

		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
			LastMethod = request.Method.Method;
			return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable) { Content = new StringContent("") });
		}

	}

	/// <summary>Lets GETs through to the API, and only the sign-in calls through to the OAuth host. Refuses everything else.</summary>
	internal sealed class ReadOnlyGuardHandler(HttpMessageHandler inner) : DelegatingHandler(inner) {

		private static readonly string[] AllowedOAuthPaths = ["/oauth/device/code", "/oauth/device/token", "/oauth/token"];

		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
			var allowed = request.Method == HttpMethod.Get ||
				(request.Method == HttpMethod.Post && request.RequestUri?.Host == "auth.trakt.tv" && AllowedOAuthPaths.Contains(request.RequestUri.AbsolutePath));
			if (!allowed) {
				throw new InvalidOperationException($"Live smoke test refused {request.Method} {request.RequestUri}: it only sends read-only requests.");
			}

			return base.SendAsync(request, cancellationToken);
		}

	}

	/// <summary>Finds JSON fields in a response that TraktSharp has no property for.</summary>
	internal static class UnmappedFields {

		/// <summary>Collects the fields that ended up in <see cref="TraktObject.AdditionalData" /> anywhere in a result.</summary>
		public static void Collect(object? value, string path, ISet<string> unmapped, ISet<object> seen, int depth = 0) {
			if (value == null || depth > 12 || value is string || value is JsonElement || value.GetType().IsPrimitive || value.GetType().IsEnum || value.GetType().IsValueType) {
				return;
			}

			if (!seen.Add(value)) {
				return;
			}

			switch (value) {
				case TraktObject obj:
					foreach (var key in obj.AdditionalData?.Keys ?? []) {
						unmapped.Add($"{Shorten(path)}.{key}");
					}

					foreach (var prop in obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)) {
						if (prop.Name == nameof(TraktObject.AdditionalData) || prop.GetIndexParameters().Length > 0 || prop.GetCustomAttribute<System.Text.Json.Serialization.JsonIgnoreAttribute>() != null) {
							continue;
						}

						Collect(prop.GetValue(obj), $"{path}.{JsonNamingPolicy.SnakeCaseLower.ConvertName(prop.Name)}", unmapped, seen, depth + 1);
					}

					break;
				case System.Collections.IDictionary dict:
					foreach (System.Collections.DictionaryEntry entry in dict) {
						Collect(entry.Value, $"{path}{{}}", unmapped, seen, depth + 1);
					}

					break;
				case System.Collections.IEnumerable items:
					foreach (var item in items.Cast<object?>().Take(25)) {
						Collect(item, $"{path}[]", unmapped, seen, depth + 1);
					}

					break;
			}
		}

		private static string Shorten(string path) => path.Length > 1 ? path[1..] : string.Empty;

	}

	/// <summary>Real IDs and values to call each method with.</summary>
	internal sealed class Samples {

		private const string Movie = "tron-legacy-2010";
		private const string Show = "breaking-bad";
		private const string Person = "bryan-cranston";
		private const string MovieImdb = "tt1104001";

		private readonly Dictionary<string, object?> _found = new();
		private bool _authed;

		public IEnumerable<string> Describe() => _found.Select(kv => $"{kv.Key}={kv.Value ?? "(none)"}");

		public static async Task<Samples> DiscoverAsync(TraktClient trakt, bool authed) {
			var s = new Samples { _authed = authed };
			s._found["user"] = authed ? "me" : "sean";
			await s.TryAsync("commentId", async () => (await trakt.Movies.GetCommentsAsync(Movie, limit: 1)).FirstOrDefault()?.Id);
			await s.TryAsync("publicListId", async () => (await trakt.Lists.GetPopularAsync(limit: 1)).FirstOrDefault()?.List?.Ids?.Trakt?.ToString());
			await s.TryAsync("seasonTraktId", async () => (await trakt.Seasons.GetSeasonAsync(Show, 1)).Ids?.Trakt);
			await s.TryAsync("episodeTraktId", async () => (await trakt.Episodes.GetEpisodeAsync(Show, 1, 1)).Ids?.Trakt);
			await s.TryAsync("userListId", async () => (await trakt.Users.GetListsAsync((string) s._found["user"]!)).FirstOrDefault()?.Ids?.Trakt?.ToString());
			if (authed) {
				await s.TryAsync("smartListId", async () => (await trakt.Users.GetSmartListsAsync("me")).FirstOrDefault()?.Ids?.Trakt?.ToString());
				await s.TryAsync("noteId", async () => {
					var notes = await trakt.Users.GetNotesAsync("me", limit: 1);
					return notes.FirstOrDefault()?.Note?.Id;
				});
			}

			return s;
		}

		private async Task TryAsync(string key, Func<Task<object?>> find) {
			try {
				_found[key] = await find();
			} catch (Exception ex) {
				Console.WriteLine($"  (could not find a sample {key}: {ex.Message})");
				_found[key] = null;
			}
		}

		private object? Found(string key) => _found.TryGetValue(key, out var v) ? v : null;

		public bool TryGetValue(string module, ParameterInfo p, out object? value) {
			value = Value(module, p);
			if (value is Missing) {
				value = null;
				return false;
			}

			return true;
		}

		private object? Value(string module, ParameterInfo p) {
			var type = Nullable.GetUnderlyingType(p.ParameterType) ?? p.ParameterType;
			switch (p.Name) {
				case "cancellationToken": return CancellationToken.None;
				case "extended": return TraktExtended.Full;
				case "limit": return p.ParameterType == typeof(int) ? 3 : (int?) 3;
				case "showId": return Show;
				case "season": return 1;
				case "episode": return 1;
				case "seasonTraktId": return Found("seasonTraktId") ?? Missing.Value;
				case "episodeTraktId": return Found("episodeTraktId") ?? Missing.Value;
				case "days": return 7;
				case "query" when !p.HasDefaultValue: return "tron";
				case "idType": return TraktIdType.Imdb;
				case "target" when type == typeof(TraktCalendarTarget): return _authed ? TraktCalendarTarget.My : TraktCalendarTarget.All;
				case "year" when p.Member.Name.Contains("Persona", StringComparison.Ordinal): return DateTime.UtcNow.Year; // Personas start in 2026.
				case "year": return DateTime.UtcNow.Year - 1;
				case "listId": return Found("userListId") ?? Missing.Value;
				case "country" when !p.HasDefaultValue: return "us";
				case "startDate" when type == typeof(DateTime): return DateTime.UtcNow.Date.AddDays(-3);
				case "startDate" when type == typeof(DateTimeOffset): return DateTimeOffset.UtcNow.AddDays(-3);
				case "id" when type == typeof(string):
					return module switch {
						"Movies" => Movie,
						"Shows" => Show,
						"People" => Person,
						"Search" => MovieImdb,
						"Lists" => Found("publicListId") ?? Missing.Value,
						"SmartLists" => Found("smartListId") ?? Missing.Value,
						"Users" => Found("user"),
						_ => Missing.Value
					};
				case "id" when type == typeof(long):
					return module switch {
						"Comments" => Found("commentId") ?? Missing.Value,
						"Notes" => Found("noteId") ?? Missing.Value,
						_ => p.HasDefaultValue ? null : Missing.Value
					};
			}

			if (p.HasDefaultValue) {
				return p.DefaultValue is DBNull ? null : p.DefaultValue;
			}

			if (type.IsEnum) {
				return FirstNonZero(type);
			}

			return Missing.Value;
		}

		// Values for the offline probe: anything that lets the method build its request.
		public static object? Dummy(ParameterInfo p) {
			var type = Nullable.GetUnderlyingType(p.ParameterType) ?? p.ParameterType;
			if (p.HasDefaultValue && !(type.IsEnum && p.Name is "type" or "types")) {
				return p.DefaultValue is DBNull ? null : p.DefaultValue;
			}

			return type switch {
				_ when type == typeof(string) => p.Name switch {
					"comment" => "This is a comment of at least five words.",
					"type" => "all",
					_ => "sample-1"
				},
				_ when type == typeof(long) => 1L,
				_ when type == typeof(int) => p.Name == "days" ? 7 : 1,
				_ when type == typeof(double) => 50d,
				_ when type == typeof(bool) => false,
				_ when type == typeof(DateTime) => new DateTime(2026, 1, 1),
				_ when type == typeof(DateTimeOffset) => new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
				_ when type == typeof(CancellationToken) => CancellationToken.None,
				_ when type.IsEnum => FirstNonZero(type),
				_ when type == typeof(TraktMovie) => TraktMovie.FromTraktId(1),
				_ when type == typeof(TraktEpisode) => TraktEpisode.FromTraktId(1),
				_ when type == typeof(TraktShow) => TraktShow.FromTraktId(1),
				_ when type == typeof(TraktTarget) => TraktTarget.Movie(1),
				_ when type == typeof(TraktSyncItems) => TraktSyncItems.ForMovies(TraktSyncMovie.FromTraktId(1)),
				_ when type == typeof(TraktSmartListDefinition) => new TraktSmartListDefinition { Name = "n", Source = "trending", MediaType = "movies" },
				_ when type == typeof(TraktUserSettingsUpdate) => new TraktUserSettingsUpdate(),
				_ when type == typeof(IEnumerable<long>) => new[] { 1L },
				_ => null
			};
		}

		private static object FirstNonZero(Type enumType) {
			foreach (var value in Enum.GetValues(enumType)) {
				if (Convert.ToInt64(value) != 0) {
					return value;
				}
			}

			return Activator.CreateInstance(enumType)!;
		}

	}

}
