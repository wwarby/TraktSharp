using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TraktSharp.Models;
using TraktSharp.Modules;
using TraktSharp.Tests.Infrastructure;

namespace TraktSharp.Tests.Modules;

/// <summary>
///     Calls every public module method with sample arguments and checks that the request it sends matches a route in
///     Trakt's official API contracts (Contracts/routes.txt). Catches typos in paths and wrong HTTP methods.
/// </summary>
[TestClass]
public sealed class RouteCoverageTests {

	private static readonly List<(string Method, string[] Segments)> Routes = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Contracts", "routes.txt"))
		.Where(l => l.Length > 0 && !l.StartsWith('#'))
		.Select(l => l.Split(' '))
		.Select(p => (p[0], p[1].Trim('/').Split('/')))
		.ToList();

	public static IEnumerable<object[]> ModuleMethods() =>
		typeof(TraktClient).GetProperties()
			.Where(p => typeof(TraktModule).IsAssignableFrom(p.PropertyType))
			.SelectMany(p => p.PropertyType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly).Select(m => new object[] { p.Name, m.Name, m.ToString()! }));

	[TestMethod]
	[DynamicData(nameof(ModuleMethods))]
	public async Task MethodCallsAContractRoute(string module, string method, string signature) {
		var handler = new FakeTraktHandler();
		using var client = TestClient.Create(handler, o => o.MaxRetries = 0, TestClient.Token());
		var moduleInstance = typeof(TraktClient).GetProperty(module)!.GetValue(client)!;
		var info = moduleInstance.GetType().GetMethods().Single(m => m.Name == method && m.ToString() == signature);
		handler.RespondJson(IsListResult(info.ReturnType) ? "[]" : "{}");

		var task = (Task) info.Invoke(moduleInstance, info.GetParameters().Select(SampleValue).ToArray())!;
		await task;

		handler.Requests.Should().ContainSingle();
		var request = handler.LastRequest;
		var path = Uri.UnescapeDataString(request.Uri.AbsolutePath).Trim('/').Split('/');
		Routes.Should().Contain(r => r.Method == request.Method.Method && Matches(r.Segments, path),
			$"{module}.{method} sent {request.Method} {request.Uri.AbsolutePath}, which is not a Trakt API route");
	}

	[TestMethod]
	[DynamicData(nameof(ModuleMethods))]
	public async Task QueryParametersAreTraktParameters(string module, string method, string signature) {
		var handler = new FakeTraktHandler();
		using var client = TestClient.Create(handler, o => o.MaxRetries = 0, TestClient.Token());
		var moduleInstance = typeof(TraktClient).GetProperty(module)!.GetValue(client)!;
		var info = moduleInstance.GetType().GetMethods().Single(m => m.Name == method && m.ToString() == signature);
		handler.RespondJson(IsListResult(info.ReturnType) ? "[]" : "{}");

		// Fill in every optional argument too, so every query parameter the method can send is sent.
		var task = (Task) info.Invoke(moduleInstance, info.GetParameters().Select(p => RichValue(p, method)).ToArray())!;
		try {
			await task;
		} catch (ArgumentException) {
			// Some combinations are rejected on purpose (for example an item ID with no type); the plain test covers those methods.
			return;
		}

		var keys = handler.LastRequest.Uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries).Select(p => Uri.UnescapeDataString(p.Split('=')[0]));
		keys.Where(k => !QueryFields.Contains(k)).Should().BeEmpty($"{module}.{method} should only send query parameters from Trakt's API contracts");
	}

	private static readonly HashSet<string> QueryFields = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Contracts", "fields.txt"))
		.Where(l => l.Length > 0 && !l.StartsWith('#'))
		.ToHashSet(StringComparer.Ordinal);

	private static object? RichValue(ParameterInfo parameter, string method) {
		if (!parameter.HasDefaultValue) {
			return SampleValue(parameter);
		}

		var type = Nullable.GetUnderlyingType(parameter.ParameterType) ?? parameter.ParameterType;
		return type switch {
			_ when parameter.Name is "id" or "itemId" && method.Contains("History", StringComparison.Ordinal) => null,
			_ when type == typeof(string) => parameter.Name is "sortBy" ? "rank" : "x",
			_ when type == typeof(int) => parameter.Name == "year" ? 2026 : 2,
			_ when type == typeof(long) => 2L,
			_ when type == typeof(bool) => true,
			_ when type == typeof(DateTimeOffset) => new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
			_ when type == typeof(System.Threading.CancellationToken) => default(System.Threading.CancellationToken),
			_ when type.IsEnum => FirstValue(type),
			_ when type == typeof(IEnumerable<int>) => new[] { 8, 9 },
			_ when typeof(TraktQueryParameters).IsAssignableFrom(type) => Populated(type),
			_ => parameter.DefaultValue is DBNull ? null : parameter.DefaultValue
		};
	}

	private static object Populated(Type type) {
		var instance = Activator.CreateInstance(type)!;
		foreach (var property in type.GetProperties().Where(p => p.CanWrite)) {
			var t = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
			property.SetValue(instance, t == typeof(string) ? "x" : t == typeof(bool) ? true : t == typeof(int) ? 1 : t == typeof(IEnumerable<string>) ? new[] { "x" } : t.IsEnum ? FirstValue(t) : null);
		}

		return instance;
	}

	[TestMethod]
	public void EveryModuleIsExercised() => ModuleMethods().Count().Should().BeGreaterThan(250);

	// Route parameters (":id") match any segment. Trailing route parameters may be left out, as Trakt allows.
	private static bool Matches(string[] route, string[] path) {
		if (path.Length > route.Length) {
			return false;
		}

		for (var i = 0; i < route.Length; i++) {
			if (i >= path.Length) {
				return route.Skip(i).All(s => s.StartsWith(':'));
			}

			if (!route[i].StartsWith(':') && !string.Equals(route[i], path[i], StringComparison.Ordinal)) {
				return false;
			}
		}

		return true;
	}

	private static bool IsListResult(Type returnType) {
		var result = returnType.IsGenericType ? returnType.GetGenericArguments()[0] : typeof(void);
		if (result.IsGenericType && result.GetGenericTypeDefinition() == typeof(Nullable<>)) {
			return false;
		}

		return result != typeof(string) && typeof(IEnumerable).IsAssignableFrom(result) && !IsDictionary(result);
	}

	private static bool IsDictionary(Type type) =>
		type.GetInterfaces().Append(type).Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IReadOnlyDictionary<,>));

	private static object? SampleValue(ParameterInfo parameter) {
		var type = parameter.ParameterType;
		if (parameter.HasDefaultValue && Nullable.GetUnderlyingType(type) == null && !type.IsEnum && type != typeof(string) && !type.IsValueType) {
			return parameter.DefaultValue;
		}

		if (parameter.HasDefaultValue && parameter.Name is not ("type" or "types")) {
			return parameter.DefaultValue is DBNull ? null : parameter.DefaultValue;
		}

		type = Nullable.GetUnderlyingType(type) ?? type;
		return type switch {
			_ when type == typeof(string) => parameter.Name switch {
				"comment" => "This is a comment of at least five words.",
				"notes" => "A short note.",
				"type" => "all",
				_ => "sample-1"
			},
			_ when type == typeof(long) || type == typeof(int) => parameter.Name switch { "days" => 7, "year" => 2026, _ => type == typeof(long) ? (object) 1L : 1 },
			_ when type == typeof(double) => 50d,
			_ when type == typeof(bool) => false,
			_ when type == typeof(DateTime) => new DateTime(2026, 1, 1),
			_ when type == typeof(DateTimeOffset) => new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
			_ when type == typeof(System.Threading.CancellationToken) => default(System.Threading.CancellationToken),
			_ when type.IsEnum => FirstValue(type),
			_ when type == typeof(TraktMovie) => TraktMovie.FromTraktId(1),
			_ when type == typeof(TraktEpisode) => TraktEpisode.FromTraktId(1),
			_ when type == typeof(TraktShow) => TraktShow.FromTraktId(1),
			_ when type == typeof(TraktTarget) => TraktTarget.Movie(1),
			_ when type == typeof(TraktSyncItems) => TraktSyncItems.ForMovies(TraktSyncMovie.FromTraktId(1)),
			_ when type == typeof(TraktSmartListDefinition) => new TraktSmartListDefinition { Name = "n", Source = "trending", MediaType = "movies" },
			_ when type == typeof(TraktUserSettingsUpdate) => new TraktUserSettingsUpdate(),
			_ when type == typeof(IEnumerable<long>) => new[] { 1L },
			_ when type == typeof(IEnumerable<int>) => null,
			_ => null
		};
	}

	private static object FirstValue(Type enumType) {
		foreach (var value in Enum.GetValues(enumType)) {
			if (Convert.ToInt64(value) != 0) {
				return value;
			}
		}

		return Activator.CreateInstance(enumType)!;
	}

}
