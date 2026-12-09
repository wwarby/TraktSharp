using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace TraktSharp.Models;

/// <summary>
///     Image URLs for a movie, show, season, episode, person or list. Requested with <see cref="TraktExtended.Full" />
///     (or <see cref="TraktExtended.Images" /> on older endpoints). The API returns URLs without a scheme; use
///     <see cref="ToUri" /> or the <c>First...</c> helpers to get absolute <c>https</c> URIs.
/// </summary>
/// <remarks>Trakt requires apps to cache images rather than hotlink them from its CDN.</remarks>
public sealed class TraktImages : TraktObject {

	/// <summary>Fanart (backdrop) images.</summary>
	public IReadOnlyList<string>? Fanart { get; set; }

	/// <summary>Poster images.</summary>
	public IReadOnlyList<string>? Poster { get; set; }

	/// <summary>Logo images.</summary>
	public IReadOnlyList<string>? Logo { get; set; }

	/// <summary>Clear art images.</summary>
	public IReadOnlyList<string>? Clearart { get; set; }

	/// <summary>Banner images.</summary>
	public IReadOnlyList<string>? Banner { get; set; }

	/// <summary>Thumbnail images.</summary>
	public IReadOnlyList<string>? Thumb { get; set; }

	/// <summary>Episode screenshots.</summary>
	public IReadOnlyList<string>? Screenshot { get; set; }

	/// <summary>Person headshots.</summary>
	public IReadOnlyList<string>? Headshot { get; set; }

	/// <summary>Poster collage for lists.</summary>
	public IReadOnlyList<string>? Posters { get; set; }

	/// <summary>The first poster as an absolute URI, or <c>null</c>.</summary>
	[JsonIgnore]
	public Uri? FirstPoster => ToUri(Poster?.FirstOrDefault());

	/// <summary>The first fanart image as an absolute URI, or <c>null</c>.</summary>
	[JsonIgnore]
	public Uri? FirstFanart => ToUri(Fanart?.FirstOrDefault());

	/// <summary>The first headshot as an absolute URI, or <c>null</c>.</summary>
	[JsonIgnore]
	public Uri? FirstHeadshot => ToUri(Headshot?.FirstOrDefault());

	/// <summary>The first screenshot as an absolute URI, or <c>null</c>.</summary>
	[JsonIgnore]
	public Uri? FirstScreenshot => ToUri(Screenshot?.FirstOrDefault());

	/// <summary>Turns an image URL from the API (which has no scheme) into an absolute <c>https</c> URI.</summary>
	public static Uri? ToUri(string? url) {
		if (string.IsNullOrWhiteSpace(url)) {
			return null;
		}

		return url!.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
			? new Uri(url)
			: new Uri("https://" + url.TrimStart('/'));
	}

}

/// <summary>Poster colours, requested with <see cref="TraktExtended.Colors" />.</summary>
public sealed class TraktMediaColors : TraktObject {

	/// <summary>Dominant poster colours as hex strings.</summary>
	public IReadOnlyList<string>? Poster { get; set; }

	/// <summary>Poster image URLs of a smart list's items.</summary>
	public IReadOnlyList<string>? Posters { get; set; }

}
