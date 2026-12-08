using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TraktSharp.Models;

/// <summary>
///     Base class for objects returned by the Trakt API. Fields the API sends that TraktSharp does not model yet are kept
///     in <see cref="AdditionalData" />, so nothing is lost when Trakt adds new fields.
/// </summary>
public abstract class TraktObject {

	/// <summary>Fields from the response that have no property on this type.</summary>
	[JsonExtensionData]
	public IDictionary<string, JsonElement>? AdditionalData { get; set; }

}
