using System;

namespace TraktSharp.Models;

/// <summary>A Trakt user's profile.</summary>
public class TraktUser : TraktObject {

	/// <summary>The username.</summary>
	public string? Username { get; set; }

	/// <summary>Whether the profile is private.</summary>
	public bool? Private { get; set; }

	/// <summary>Whether the account has been deleted.</summary>
	public bool? Deleted { get; set; }

	/// <summary>The user's display name.</summary>
	public string? Name { get; set; }

	/// <summary>Whether the user is a VIP.</summary>
	public bool? Vip { get; set; }

	/// <summary>Whether the user is a VIP Executive Producer.</summary>
	public bool? VipEp { get; set; }

	/// <summary>Whether the user is a Trakt director (staff).</summary>
	public bool? Director { get; set; }

	/// <summary>Identifiers. Use <see cref="TraktUserIds.Slug" /> as the user ID in API calls.</summary>
	public TraktUserIds? Ids { get; set; }

	/// <summary>When the user joined.</summary>
	public DateTimeOffset? JoinedAt { get; set; }

	/// <summary>The user's location.</summary>
	public string? Location { get; set; }

	/// <summary>The user's bio.</summary>
	public string? About { get; set; }

	/// <summary>The user's gender.</summary>
	public string? Gender { get; set; }

	/// <summary>The user's age.</summary>
	public int? Age { get; set; }

	/// <summary>Avatar images.</summary>
	public TraktUserImages? Images { get; set; }

	/// <summary>Whether the user is an original VIP.</summary>
	public bool? VipOg { get; set; }

	/// <summary>How many years the user has been a VIP.</summary>
	public int? VipYears { get; set; }

	/// <summary>The user's VIP cover image.</summary>
	public string? VipCoverImage { get; set; }

	/// <summary>When the user became a VIP veteran.</summary>
	public DateTimeOffset? VipVeteranSince { get; set; }

	/// <summary>Years as a VIP veteran.</summary>
	public int? VipVeteranYears { get; set; }

	/// <summary>VIP veteran tier.</summary>
	public int? VipVeteranTier { get; set; }

	/// <summary>VIP veteran title: <c>veteran</c> or <c>legend</c>.</summary>
	public string? VipVeteranTitle { get; set; }

	/// <summary>When the user's VIP grace period ends.</summary>
	public DateTimeOffset? VipGraceEndsAt { get; set; }

	/// <inheritdoc />
	public override string ToString() => Username ?? base.ToString()!;

}

/// <summary>A user's avatar.</summary>
public sealed class TraktUserImages : TraktObject {

	/// <summary>The avatar.</summary>
	public TraktAvatar? Avatar { get; set; }

}

/// <summary>An avatar image.</summary>
public sealed class TraktAvatar : TraktObject {

	/// <summary>The full-size avatar URL.</summary>
	public string? Full { get; set; }

}
