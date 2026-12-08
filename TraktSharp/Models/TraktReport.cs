namespace TraktSharp.Models;

/// <summary>The body of a report about a movie, show, person, list, comment or user.</summary>
public sealed class TraktReport {

	/// <summary>Why it is being reported.</summary>
	public TraktReportReason Reason { get; set; }

	/// <summary>More detail.</summary>
	public string? Message { get; set; }

}
