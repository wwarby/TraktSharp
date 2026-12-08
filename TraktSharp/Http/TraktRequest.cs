using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using TraktSharp.Models;
using TraktSharp.Serialization;

namespace TraktSharp.Http;

/// <summary>Describes one API call. Built by the modules and sent by <see cref="TraktHttp" />.</summary>
internal sealed class TraktRequest {

	private readonly List<KeyValuePair<string, string>> _query = [];

	private TraktRequest(HttpMethod method, string path, TraktAuthRequirement auth) {
		Method = method;
		Path = path;
		Auth = auth;
	}

	internal HttpMethod Method { get; }

	internal string Path { get; }

	internal TraktAuthRequirement Auth { get; }

	internal object? Body { get; private set; }

	internal bool UseAuthHost { get; private set; }

	internal bool RetriesDisabled { get; private set; }

	internal IReadOnlyList<KeyValuePair<string, string>> Query => _query;

	/// <summary>Creates a GET request. <paramref name="template" /> uses <c>{0}</c>, <c>{1}</c>... placeholders for path values, which are escaped.</summary>
	internal static TraktRequest Get(TraktAuthRequirement auth, string template, params object?[] args) => new(HttpMethod.Get, BuildPath(template, args), auth);

	internal static TraktRequest Post(TraktAuthRequirement auth, string template, params object?[] args) => new(HttpMethod.Post, BuildPath(template, args), auth);

	internal static TraktRequest Put(TraktAuthRequirement auth, string template, params object?[] args) => new(HttpMethod.Put, BuildPath(template, args), auth);

	internal static TraktRequest Delete(TraktAuthRequirement auth, string template, params object?[] args) => new(HttpMethod.Delete, BuildPath(template, args), auth);

	internal TraktRequest OnAuthHost() {
		UseAuthHost = true;
		return this;
	}

	internal TraktRequest WithoutRetries() {
		RetriesDisabled = true;
		return this;
	}

	internal TraktRequest WithBody(object? body) {
		Body = body;
		return this;
	}

	internal TraktRequest Param(string key, string? value) {
		if (!string.IsNullOrEmpty(value)) {
			_query.RemoveAll(p => p.Key == key);
			_query.Add(new KeyValuePair<string, string>(key, value!));
		}

		return this;
	}

	internal TraktRequest Param(string key, int? value) => Param(key, value?.ToString(CultureInfo.InvariantCulture));

	internal TraktRequest Param(string key, long? value) => Param(key, value?.ToString(CultureInfo.InvariantCulture));

	internal TraktRequest Param(string key, bool? value) => Param(key, value.HasValue ? value.Value ? "true" : "false" : null);

	internal TraktRequest Param<TEnum>(string key, TEnum? value) where TEnum : struct, Enum => Param(key, value.HasValue ? TraktEnumValues<TEnum>.ToWire(value.Value) : null);

	internal TraktRequest Param(string key, IEnumerable<string>? values) => Param(key, values == null ? null : string.Join(",", values.Where(v => !string.IsNullOrWhiteSpace(v))));

	internal TraktRequest Extended(TraktExtended extended) => extended == TraktExtended.None ? this : Param("extended", TraktEnumValues<TraktExtended>.ToWire(extended));

	internal TraktRequest Page(int? page, int? limit) => Param("page", page).Param("limit", limit);

	internal TraktRequest Filters(TraktQueryParameters? parameters) {
		parameters?.AppendTo(this);
		return this;
	}

	internal string BuildRelativeUri() {
		if (_query.Count == 0) {
			return Path;
		}

		var builder = new StringBuilder(Path).Append('?');
		for (var i = 0; i < _query.Count; i++) {
			if (i > 0) {
				builder.Append('&');
			}

			builder.Append(Uri.EscapeDataString(_query[i].Key)).Append('=').Append(Uri.EscapeDataString(_query[i].Value).Replace("%2C", ","));
		}

		return builder.ToString();
	}

	private static string BuildPath(string template, object?[] args) {
		var builder = new StringBuilder(template.Length + 32);
		for (var i = 0; i < template.Length; i++) {
			var c = template[i];
			if (c != '{') {
				builder.Append(c);
				continue;
			}

			var close = template.IndexOf('}', i);
			var index = int.Parse(template.Substring(i + 1, close - i - 1), CultureInfo.InvariantCulture);
			var value = Format(args[index]);
			if (string.IsNullOrEmpty(value)) {
				throw new ArgumentException($"A value is required for path segment {index} of '{template}'.");
			}

			builder.Append(Uri.EscapeDataString(value).Replace("%2C", ","));
			i = close;
		}

		return builder.ToString();
	}

	internal static string? Format(object? value) => value switch {
		null => null,
		string s => s,
		Enum e => TraktEnumWire.ToWire(e),
		DateTimeOffset d => d.UtcDateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
		DateTime d => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
		IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
		_ => value.ToString()
	};

}
