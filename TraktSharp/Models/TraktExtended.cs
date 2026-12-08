using System;
using System.Runtime.Serialization;

namespace TraktSharp.Models;

/// <summary>
///     Extra information to include in a response (the <c>extended</c> query parameter). Combine values with <c>|</c>,
///     for example <c>TraktExtended.Full | TraktExtended.Images</c>. Each endpoint supports only some values; see the
///     method's documentation. Requesting more than you need makes responses slower and larger.
/// </summary>
[Flags]
public enum TraktExtended : long {

	/// <summary>Minimal information (the default): title, year and IDs.</summary>
	None = 0,

	/// <summary>Complete information.</summary>
	Full = 1 << 0,

	/// <summary>Image URLs. On most endpoints <see cref="Full" /> now includes images too.</summary>
	Images = 1 << 1,

	/// <summary>Video and audio details. Collection endpoints only.</summary>
	Metadata = 1 << 2,

	/// <summary>Include episodes in seasons.</summary>
	Episodes = 1 << 3,

	/// <summary>Leave seasons out of watched show results.</summary>
	[EnumMember(Value = "noseasons")]
	NoSeasons = 1 << 4,

	/// <summary>Include guest stars in episode cast.</summary>
	GuestStars = 1 << 5,

	/// <summary>Poster colours.</summary>
	Colors = 1 << 6,

	/// <summary>Plex and other streaming service IDs.</summary>
	StreamingIds = 1 << 7,

	/// <summary>Return comment text as Markdown.</summary>
	Markdown = 1 << 8,

	/// <summary>VIP information.</summary>
	Vip = 1 << 9,

	/// <summary>Streaming chart ranks.</summary>
	StreamingRanks = 1 << 10,

	/// <summary>Subgenres.</summary>
	Subgenres = 1 << 11,

	/// <summary>Data for browsing interfaces.</summary>
	Browsing = 1 << 12,

	/// <summary>Everything available, for example external ratings on the ratings endpoints.</summary>
	All = 1 << 13,

	/// <summary>A lower level of minimal information, where supported.</summary>
	Min = 1 << 14

}
