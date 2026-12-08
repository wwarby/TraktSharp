using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TraktSharp.Models;

/// <summary>
///     When something happened, for history and collection requests: a UTC time, or one of the keywords
///     <see cref="Released" />, <see cref="Unknown" /> or <see cref="Now" />. Converts implicitly from
///     <see cref="DateTimeOffset" />.
/// </summary>
[JsonConverter(typeof(TraktActionDateConverter))]
public readonly struct TraktActionDate : IEquatable<TraktActionDate> {

	private TraktActionDate(string value) => Value = value;

	/// <summary>The wire value.</summary>
	public string Value { get; }

	/// <summary>Now.</summary>
	public static TraktActionDate Now => new("now");

	/// <summary>The release date (plus runtime, for episodes).</summary>
	public static TraktActionDate Released => new("released");

	/// <summary>No specific date.</summary>
	public static TraktActionDate Unknown => new("unknown");

	/// <summary>A specific time.</summary>
	public static TraktActionDate At(DateTimeOffset time) => new(time.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture));

	/// <summary>Converts a time.</summary>
	public static implicit operator TraktActionDate(DateTimeOffset time) => At(time);

	/// <inheritdoc />
	public bool Equals(TraktActionDate other) => string.Equals(Value, other.Value, StringComparison.Ordinal);

	/// <inheritdoc />
	public override bool Equals(object? obj) => obj is TraktActionDate other && Equals(other);

	/// <inheritdoc />
	public override int GetHashCode() => Value?.GetHashCode() ?? 0;

	/// <summary>Compares two values.</summary>
	public static bool operator ==(TraktActionDate left, TraktActionDate right) => left.Equals(right);

	/// <summary>Compares two values.</summary>
	public static bool operator !=(TraktActionDate left, TraktActionDate right) => !left.Equals(right);

	/// <inheritdoc />
	public override string ToString() => Value ?? string.Empty;

	internal static TraktActionDate FromWire(string value) => new(value);

}

internal sealed class TraktActionDateConverter : JsonConverter<TraktActionDate> {

	public override TraktActionDate Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
		TraktActionDate.FromWire(reader.GetString() ?? string.Empty);

	public override void Write(Utf8JsonWriter writer, TraktActionDate value, JsonSerializerOptions options) =>
		writer.WriteStringValue(value.Value);

}
