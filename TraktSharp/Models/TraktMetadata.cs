using System;
using System.Collections.Generic;

namespace TraktSharp.Models;

/// <summary>A title alias.</summary>
public sealed class TraktAlias : TraktObject {

	/// <summary>The alternative title.</summary>
	public string? Title { get; set; }

	/// <summary>Two-letter country code.</summary>
	public string? Country { get; set; }

}

/// <summary>A movie release in one country.</summary>
public sealed class TraktRelease : TraktObject {

	/// <summary>Two-letter country code.</summary>
	public string? Country { get; set; }

	/// <summary>Certification in that country.</summary>
	public string? Certification { get; set; }

	/// <summary>The release date.</summary>
	public DateTimeOffset? ReleaseDate { get; set; }

	/// <summary><c>unknown</c>, <c>premiere</c>, <c>limited</c>, <c>theatrical</c>, <c>digital</c>, <c>physical</c> or <c>tv</c>.</summary>
	public string? ReleaseType { get; set; }

	/// <summary>A note, for example the festival name.</summary>
	public string? Note { get; set; }

}

/// <summary>A translation of a movie, show, season or episode.</summary>
public sealed class TraktTranslation : TraktObject {

	/// <summary>Translated title.</summary>
	public string? Title { get; set; }

	/// <summary>Translated overview.</summary>
	public string? Overview { get; set; }

	/// <summary>Translated tagline (movies and shows).</summary>
	public string? Tagline { get; set; }

	/// <summary>Two-letter language code.</summary>
	public string? Language { get; set; }

	/// <summary>Two-letter country code, for regional variants.</summary>
	public string? Country { get; set; }

}

/// <summary>A production studio.</summary>
public sealed class TraktStudio : TraktObject {

	/// <summary>The studio name.</summary>
	public string? Name { get; set; }

	/// <summary>Two-letter country code.</summary>
	public string? Country { get; set; }

	/// <summary>Identifiers.</summary>
	public TraktListIds? Ids { get; set; }

	/// <summary>Logos.</summary>
	public TraktImages? Images { get; set; }

}

/// <summary>A video (trailer, clip, featurette and so on).</summary>
public sealed class TraktVideo : TraktObject {

	/// <summary>The title.</summary>
	public string? Title { get; set; }

	/// <summary>The URL.</summary>
	public string? Url { get; set; }

	/// <summary>The hosting site, for example <c>youtube</c>.</summary>
	public string? Site { get; set; }

	/// <summary><c>trailer</c>, <c>clip</c>, <c>teaser</c>, <c>featurette</c>, <c>recap</c>, <c>behind the scenes</c>, <c>opening credits</c> or <c>bloopers</c>.</summary>
	public string? Type { get; set; }

	/// <summary>Resolution, for example 1080.</summary>
	public int? Size { get; set; }

	/// <summary>Whether the video is official.</summary>
	public bool? Official { get; set; }

	/// <summary>When it was published.</summary>
	public DateTimeOffset? PublishedAt { get; set; }

	/// <summary>Two-letter country code.</summary>
	public string? Country { get; set; }

	/// <summary>Two-letter language code.</summary>
	public string? Language { get; set; }

}

/// <summary>An AI summary of what commenters liked and disliked.</summary>
public sealed class TraktSentiments : TraktObject {

	/// <summary>Things people liked.</summary>
	public IReadOnlyList<TraktSentiment>? Good { get; set; }

	/// <summary>Things people disliked.</summary>
	public IReadOnlyList<TraktSentiment>? Bad { get; set; }

	/// <summary>When the comments were analysed.</summary>
	public DateTimeOffset? AnalyzedAt { get; set; }

	/// <summary>How many comments were analysed.</summary>
	public int? CommentCount { get; set; }

}

/// <summary>One sentiment.</summary>
public sealed class TraktSentiment : TraktObject {

	/// <summary>The sentiment.</summary>
	public string? Sentiment { get; set; }

	/// <summary>The comments it was drawn from.</summary>
	public IReadOnlyList<long>? CommentIds { get; set; }

}

/// <summary>A show's certification in one country.</summary>
public sealed class TraktCertificationEntry : TraktObject {

	/// <summary>The certification.</summary>
	public string? Certification { get; set; }

	/// <summary>Two-letter country code.</summary>
	public string? Country { get; set; }

}
