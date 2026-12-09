using System.Collections.Generic;

namespace TraktSharp.Models;

/// <summary>A genre.</summary>
public sealed class TraktGenre : TraktObject {

	/// <summary>Display name.</summary>
	public string? Name { get; set; }

	/// <summary>Slug, used in filters.</summary>
	public string? Slug { get; set; }

	/// <summary>Subgenres, requested with <c>includeSubgenres</c>.</summary>
	public IReadOnlyList<TraktGenre>? Subgenres { get; set; }

}

/// <summary>A country or language.</summary>
public sealed class TraktNamedCode : TraktObject {

	/// <summary>Display name.</summary>
	public string? Name { get; set; }

	/// <summary>Two-letter code.</summary>
	public string? Code { get; set; }

}

/// <summary>A TV network.</summary>
public sealed class TraktNetwork : TraktObject {

	/// <summary>The network name.</summary>
	public string? Name { get; set; }

	/// <summary>Two-letter country code.</summary>
	public string? Country { get; set; }

	/// <summary>Identifiers.</summary>
	public TraktListIds? Ids { get; set; }

}

/// <summary>A certification (age rating).</summary>
public sealed class TraktCertification : TraktObject {

	/// <summary>Display name, for example <c>PG-13</c>.</summary>
	public string? Name { get; set; }

	/// <summary>Slug, used in filters, for example <c>pg-13</c>.</summary>
	public string? Slug { get; set; }

	/// <summary>What the certification means.</summary>
	public string? Description { get; set; }

}
