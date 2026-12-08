using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TraktSharp.Serialization;

/// <summary>Reads ISO 8601 dates and date-times, treating date-only values as midnight UTC.</summary>
internal sealed class TraktLenientDateTimeOffsetConverter : JsonConverter<DateTimeOffset> {

	public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
		TraktLenientNullableDateTimeOffsetConverter.ReadValue(ref reader) ?? default;

	public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options) =>
		writer.WriteStringValue(value.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture));

}

/// <summary>Nullable version of <see cref="TraktLenientDateTimeOffsetConverter" />; empty strings read as <c>null</c>.</summary>
internal sealed class TraktLenientNullableDateTimeOffsetConverter : JsonConverter<DateTimeOffset?> {

	public override bool HandleNull => true;

	public override DateTimeOffset? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => ReadValue(ref reader);

	public override void Write(Utf8JsonWriter writer, DateTimeOffset? value, JsonSerializerOptions options) {
		if (value.HasValue) {
			writer.WriteStringValue(value.Value.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture));
		} else {
			writer.WriteNullValue();
		}
	}

	internal static DateTimeOffset? ReadValue(ref Utf8JsonReader reader) {
		if (reader.TokenType != JsonTokenType.String) {
			reader.Skip();
			return null;
		}

		// Values without an offset (including date-only values such as "2014-08-01") are UTC in the Trakt API.
		var text = reader.GetString();
		if (string.IsNullOrWhiteSpace(text)) {
			return null;
		}

		return DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var parsed) ? parsed : null;
	}

}
