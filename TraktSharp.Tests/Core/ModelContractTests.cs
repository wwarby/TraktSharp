using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TraktSharp.Authentication;
using TraktSharp.Models;
using TraktSharp.Serialization;

namespace TraktSharp.Tests.Core;

/// <summary>
///     Checks every model against Trakt's official schemas (Contracts/fields.txt), and that every model reads and writes
///     every one of its properties.
/// </summary>
[TestClass]
public sealed class ModelContractTests {

	// Fields TraktSharp models that the current schemas no longer list, kept because older API responses still send them.
	// issued_at is set by TraktSharp, not Trakt, so a saved device code knows when it expires.
	// Fields the live API sends (seen by tools/TraktSharp.LiveSmoke) that Trakt's published schemas don't list yet.
	private static readonly HashSet<string> KnownExtras = [
		"collected_episodes", "issued_at", "recommendations_at", "order", "width", "height", "recent_count", "connection_count", "my_rating", "summary",
		"original_title", "plex", "featured"
	];

	private static readonly HashSet<string> ContractFields = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Contracts", "fields.txt"))
		.Where(l => l.Length > 0 && !l.StartsWith('#'))
		.ToHashSet(StringComparer.Ordinal);

	public static IEnumerable<object[]> ModelTypes() =>
		typeof(TraktClient).Assembly.GetExportedTypes()
			.Where(t => t.IsClass && !t.IsAbstract && !t.IsGenericTypeDefinition)
			.Where(t => t.Namespace is "TraktSharp.Models" || t == typeof(TraktAccessToken) || t == typeof(TraktDeviceCode))
			.Where(t => TraktJson.Options.GetTypeInfo(t).Kind == JsonTypeInfoKind.Object && t.GetConstructor(Type.EmptyTypes) != null)
			.Where(t => !typeof(TraktQueryParameters).IsAssignableFrom(t))
			.OrderBy(t => t.Name)
			.Select(t => new object[] { t.Name });

	[TestMethod]
	public void CoversEveryModel() => ModelTypes().Count().Should().BeGreaterThan(100);

	[TestMethod]
	[DynamicData(nameof(ModelTypes))]
	public void PropertyNamesAreTraktFields(string typeName) {
		var info = TraktJson.Options.GetTypeInfo(Find(typeName));
		var unknown = info.Properties
			.Where(p => !p.IsExtensionData && !IsIgnored(p) && !ContractFields.Contains(p.Name) && !KnownExtras.Contains(p.Name))
			.Select(p => p.Name);
		unknown.Should().BeEmpty($"{typeName} should only use field names from Trakt's API schemas");
	}

	[TestMethod]
	[DynamicData(nameof(ModelTypes))]
	public void ReadsAndWritesEveryProperty(string typeName) {
		var type = Find(typeName);
		var json = SampleObject(type, 0);

		var model = JsonSerializer.Deserialize(json.ToJsonString(), type, TraktJson.Options)!;

		foreach (var property in TraktJson.Options.GetTypeInfo(type).Properties.Where(p => !p.IsExtensionData && !IsIgnored(p) && p.Get != null && p.Set != null)) {
			property.Get!(model).Should().NotBeNull($"{typeName}.{property.Name} should be read from JSON");
		}

		if (model is TraktObject traktObject) {
			traktObject.AdditionalData.Should().BeNullOrEmpty($"every field of {typeName} has a property");
		}

		var written = JsonNode.Parse(JsonSerializer.Serialize(model, type, TraktJson.Options))!.AsObject();
		written.Select(p => p.Key).Should().BeEquivalentTo(json.Select(p => p.Key), $"{typeName} should write back the fields it read");
	}

	private static bool IsIgnored(JsonPropertyInfo property) =>
		property.AttributeProvider?.IsDefined(typeof(System.Text.Json.Serialization.JsonIgnoreAttribute), true) == true;

	private static Type Find(string name) => typeof(TraktClient).Assembly.GetExportedTypes().Single(t => t.Name == name);

	// Builds a JSON object with a sample value for every writable property of the type.
	private static JsonObject SampleObject(Type type, int depth) {
		var obj = new JsonObject();
		foreach (var property in TraktJson.Options.GetTypeInfo(type).Properties.Where(p => !p.IsExtensionData && !IsIgnored(p) && p.Set != null)) {
			if (SampleValue(property.PropertyType, property.Name, depth) is { } value) {
				obj[property.Name] = value;
			}
		}

		return obj;
	}

	private static JsonNode? SampleValue(Type type, string name, int depth) {
		type = Nullable.GetUnderlyingType(type) ?? type;
		if (type == typeof(string)) {
			return name is "first_aired" or "released" or "updated_at" ? "2024-01-02T03:04:05.000Z" : "text";
		}

		if (type == typeof(int) || type == typeof(long) || type == typeof(short)) {
			return 7;
		}

		if (type == typeof(double) || type == typeof(float) || type == typeof(decimal)) {
			return 7.5;
		}

		if (type == typeof(bool)) {
			return true;
		}

		if (type == typeof(DateTimeOffset) || type == typeof(DateTime)) {
			return "2024-01-02T03:04:05.000Z";
		}

		if (type == typeof(TraktActionDate)) {
			return "released";
		}

		if (type == typeof(Uri)) {
			return "https://trakt.tv/";
		}

		if (type == typeof(JsonElement) || type == typeof(object)) {
			return JsonNode.Parse("{\"any\":1}");
		}

		if (type.IsEnum) {
			var first = Enum.GetValues(type).Cast<object>().First(v => Convert.ToInt64(v) != 0);
			return JsonSerializer.SerializeToNode(first, type, TraktJson.Options);
		}

		if (depth > 4) {
			return null;
		}

		var info = TraktJson.Options.GetTypeInfo(type);
		switch (info.Kind) {
			case JsonTypeInfoKind.Dictionary:
				var key = info.KeyType != null && info.KeyType.IsEnum
					? JsonSerializer.Serialize(Enum.GetValues(info.KeyType).Cast<object>().First(v => Convert.ToInt64(v) != 0), info.KeyType, TraktJson.Options).Trim('"')
					: "1";
				return new JsonObject { [key] = SampleValue(info.ElementType!, name, depth + 1) };
			case JsonTypeInfoKind.Enumerable:
				return new JsonArray(SampleValue(info.ElementType!, name, depth + 1));
			case JsonTypeInfoKind.Object when !type.IsAbstract:
				return SampleObject(type, depth + 1);
			default:
				return null;
		}
	}

}
