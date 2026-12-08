using System;
using System.Collections.Generic;

namespace TraktSharp.Models;

/// <summary>An award or award ceremony reference.</summary>
public class TraktAwardRef : TraktObject {

	/// <summary>Slug.</summary>
	public string? Slug { get; set; }

	/// <summary>Name.</summary>
	public string? Name { get; set; }

}

/// <summary>An award in the catalog, with its categories.</summary>
public sealed class TraktAwardCatalogEntry : TraktAwardRef {

	/// <summary><c>movie</c> and/or <c>show</c>.</summary>
	public IReadOnlyList<string>? MediaTypes { get; set; }

	/// <summary>The award's categories.</summary>
	public IReadOnlyList<TraktAwardCategory>? Awards { get; set; }

}

/// <summary>An award category.</summary>
public sealed class TraktAwardCategory : TraktAwardRef {

	/// <summary><c>title</c> or <c>person</c>.</summary>
	public string? Kind { get; set; }

}

/// <summary>An award ceremony.</summary>
public sealed class TraktAwardCeremony : TraktAwardRef {

	/// <summary>The edition number.</summary>
	public int? Edition { get; set; }

	/// <summary>The ceremony year.</summary>
	public int? Year { get; set; }

	/// <summary>When nominations were announced.</summary>
	public DateTimeOffset? NominationsAt { get; set; }

	/// <summary>When the ceremony was held.</summary>
	public DateTimeOffset? HeldAt { get; set; }

}

/// <summary>An award nomination or win for a movie, show or person.</summary>
public sealed class TraktAward : TraktObject {

	/// <summary>The award category.</summary>
	public TraktAwardRef? Award { get; set; }

	/// <summary>The ceremony.</summary>
	public TraktAwardCeremony? Ceremony { get; set; }

	/// <summary>The award year.</summary>
	public int? Year { get; set; }

	/// <summary><c>true</c> if won, <c>false</c> if nominated only, <c>null</c> if not decided yet.</summary>
	public bool? Won { get; set; }

	/// <summary>The person, for person categories on a title's awards.</summary>
	public TraktPerson? Person { get; set; }

	/// <summary>The movie, on a person's awards.</summary>
	public TraktMovie? Movie { get; set; }

	/// <summary>The show, on a person's awards.</summary>
	public TraktShow? Show { get; set; }

}
