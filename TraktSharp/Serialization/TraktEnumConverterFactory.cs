using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TraktSharp.Serialization;

/// <summary>
///     Converts enums to and from the strings the Trakt API uses. A member's wire value is its
///     <see cref="EnumMemberAttribute.Value" /> when present, otherwise its name in snake_case. Values the API sends that
///     this version of TraktSharp does not know are read as the enum's zero value (named <c>Unknown</c> by convention),
///     so new API values never break deserialization.
/// </summary>
internal sealed class TraktEnumConverterFactory : JsonConverterFactory {

	public override bool CanConvert(Type typeToConvert) => typeToConvert.IsEnum;

	public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) =>
		(JsonConverter) Activator.CreateInstance(typeof(TraktEnumConverter<>).MakeGenericType(typeToConvert))!;

}

internal sealed class TraktEnumConverter<T> : JsonConverter<T> where T : struct, Enum {

	public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) {
		switch (reader.TokenType) {
			case JsonTokenType.String:
				return TraktEnumValues<T>.Parse(reader.GetString());
			case JsonTokenType.Number when reader.TryGetInt64(out var number):
				return (T) Enum.ToObject(typeof(T), number);
			default:
				reader.Skip();
				return default;
		}
	}

	public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) => writer.WriteStringValue(TraktEnumValues<T>.ToWire(value));

	public override T ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => TraktEnumValues<T>.Parse(reader.GetString());

	public override void WriteAsPropertyName(Utf8JsonWriter writer, T value, JsonSerializerOptions options) => writer.WritePropertyName(TraktEnumValues<T>.ToWire(value));

}

/// <summary>Cached wire values for an enum type.</summary>
internal static class TraktEnumValues<T> where T : struct, Enum {

	private static readonly Dictionary<string, T> _byWire = new(StringComparer.OrdinalIgnoreCase);

	private static readonly Dictionary<T, string> _toWire = new();

	static TraktEnumValues() {
		foreach (var field in typeof(T).GetFields(BindingFlags.Public | BindingFlags.Static)) {
			var value = (T) field.GetValue(null)!;
			var wire = field.GetCustomAttribute<EnumMemberAttribute>()?.Value ?? JsonNamingPolicy.SnakeCaseLower.ConvertName(field.Name);
			_toWire[value] = wire;
			_byWire[wire] = value;
		}
	}

	private static readonly bool _isFlags = typeof(T).IsDefined(typeof(FlagsAttribute), false);

	internal static string ToWire(T value) {
		var bits = Convert.ToInt64(value);
		if (!_isFlags || IsSingleBit(bits)) {
			return _toWire.TryGetValue(value, out var wire) ? wire : JsonNamingPolicy.SnakeCaseLower.ConvertName(value.ToString());
		}

		// Combined flags (including named combinations): join the single-bit names, lowest bit first, as the API
		// expects for multi-value parameters such as "movie,show".
		var parts = new List<string>();
		for (var bit = 0; bit < 64; bit++) {
			var flag = 1L << bit;
			if ((bits & flag) != 0) {
				parts.Add(_toWire.TryGetValue((T) Enum.ToObject(typeof(T), flag), out var name) ? name : flag.ToString(System.Globalization.CultureInfo.InvariantCulture));
			}
		}

		return string.Join(",", parts);
	}

	private static bool IsSingleBit(long bits) => bits != 0 && (bits & (bits - 1)) == 0;

	internal static T Parse(string? wire) => wire != null && _byWire.TryGetValue(wire, out var value) ? value : default;

}

/// <summary>Non-generic access to enum wire values, for path segments.</summary>
internal static class TraktEnumWire {

	private static readonly System.Collections.Concurrent.ConcurrentDictionary<Type, Func<Enum, string>> _cache = new();

	// Delegates to TraktEnumValues<T> so paths, queries and JSON bodies share one set of rules (including flags).
	internal static string ToWire(Enum value) => _cache.GetOrAdd(value.GetType(), type => {
		var method = typeof(TraktEnumWire).GetMethod(nameof(ToWireGeneric), BindingFlags.NonPublic | BindingFlags.Static)!.MakeGenericMethod(type);
		return (Func<Enum, string>) method.CreateDelegate(typeof(Func<Enum, string>));
	})(value);

	private static string ToWireGeneric<T>(Enum value) where T : struct, Enum => TraktEnumValues<T>.ToWire((T) value);

}
