using System.Text.Json;
using System.Text.Json.Serialization;

namespace TraktSharp.Serialization;

/// <summary>The JSON settings TraktSharp uses to talk to the Trakt API.</summary>
public static class TraktJson {

	/// <summary>
	///     Serializer options matching the Trakt API: snake_case property names, string enums, nulls omitted from
	///     request bodies and lenient number handling. Use these to serialize or deserialize TraktSharp models yourself,
	///     for example to cache responses.
	/// </summary>
	public static JsonSerializerOptions Options { get; } = CreateOptions();

	private static JsonSerializerOptions CreateOptions() {
		var options = new JsonSerializerOptions(JsonSerializerDefaults.Web) {
			PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
			DictionaryKeyPolicy = null,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			NumberHandling = JsonNumberHandling.AllowReadingFromString,
			ReadCommentHandling = JsonCommentHandling.Skip,
			AllowTrailingCommas = true
		};
		options.Converters.Add(new TraktEnumConverterFactory());
		options.Converters.Add(new TraktLenientDateTimeOffsetConverter());
		options.Converters.Add(new TraktLenientNullableDateTimeOffsetConverter());
		options.MakeReadOnly(true);
		return options;
	}

}
