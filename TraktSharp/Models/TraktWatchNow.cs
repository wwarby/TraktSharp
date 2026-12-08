using System.Collections.Generic;

namespace TraktSharp.Models;

/// <summary>Where a title can be watched in one country.</summary>
public sealed class TraktWatchNowCountry : TraktObject {

	/// <summary>Cable providers.</summary>
	public IReadOnlyList<TraktWatchNowOffer>? Cable { get; set; }

	/// <summary>Free providers.</summary>
	public IReadOnlyList<TraktWatchNowOffer>? Free { get; set; }

	/// <summary>Cinemas.</summary>
	public IReadOnlyList<TraktWatchNowOffer>? Cinema { get; set; }

	/// <summary>Subscription services.</summary>
	public IReadOnlyList<TraktWatchNowOffer>? Subscription { get; set; }

	/// <summary>Rent or buy.</summary>
	public IReadOnlyList<TraktWatchNowOffer>? Purchase { get; set; }

	/// <summary>Streaming chart rank, requested with <see cref="TraktExtended.StreamingRanks" />.</summary>
	public TraktStreamingRank? StreamingRanks { get; set; }

}

/// <summary>A way to watch a title on one service.</summary>
public sealed class TraktWatchNowOffer : TraktObject {

	/// <summary>The service's source slug (see <c>WatchNow.GetSourcesAsync</c>).</summary>
	public string? Source { get; set; }

	/// <summary>Web link.</summary>
	public string? Link { get; set; }

	/// <summary>Whether 4K is available.</summary>
	public bool? Uhd { get; set; }

	/// <summary>Currency of the prices.</summary>
	public string? Currency { get; set; }

	/// <summary>Rent and purchase prices.</summary>
	public TraktWatchNowPrices? Prices { get; set; }

	/// <summary>Apple TV deep link.</summary>
	public string? LinkTvos { get; set; }

	/// <summary>Direct link.</summary>
	public string? LinkDirect { get; set; }

	/// <summary>Android deep link.</summary>
	public string? LinkAndroid { get; set; }

}

/// <summary>Rent and purchase prices.</summary>
public sealed class TraktWatchNowPrices : TraktObject {

	/// <summary>Rental price.</summary>
	public string? Rent { get; set; }

	/// <summary>Purchase price.</summary>
	public string? Purchase { get; set; }

}

/// <summary>A streaming chart rank.</summary>
public sealed class TraktStreamingRank : TraktObject {

	/// <summary>The rank.</summary>
	public int? Rank { get; set; }

	/// <summary>Change since the previous period.</summary>
	public int? Delta { get; set; }

	/// <summary>Link to the chart.</summary>
	public string? Link { get; set; }

}

/// <summary>A streaming service.</summary>
public sealed class TraktWatchNowSource : TraktObject {

	/// <summary>The source slug.</summary>
	public string? Source { get; set; }

	/// <summary>The display name.</summary>
	public string? Name { get; set; }

	/// <summary><c>free</c>, <c>tv_everywhere</c>, <c>subscription</c>, <c>purchase</c> or <c>cinema</c>.</summary>
	public string? Type { get; set; }

	/// <summary>Whether the service is free.</summary>
	public bool? Free { get; set; }

	/// <summary>Whether the service is cinemas.</summary>
	public bool? Cinema { get; set; }

	/// <summary>Whether the service is Amazon.</summary>
	public bool? Amazon { get; set; }

	/// <summary>Brand colour.</summary>
	public string? Color { get; set; }

	/// <summary>Number of titles with links.</summary>
	public int? LinkCount { get; set; }

	/// <summary>Logo and channel images.</summary>
	public TraktWatchNowSourceImages? Images { get; set; }

}

/// <summary>Images for a streaming service.</summary>
public sealed class TraktWatchNowSourceImages : TraktObject {

	/// <summary>Logo URL.</summary>
	public string? Logo { get; set; }

	/// <summary>Channel image URL.</summary>
	public string? Channel { get; set; }

}
