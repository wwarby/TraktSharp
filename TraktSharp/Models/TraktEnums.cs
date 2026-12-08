using System.Runtime.Serialization;

namespace TraktSharp.Models;

/// <summary>A time period for charts such as most watched.</summary>
public enum TraktPeriod {

	/// <summary>Today.</summary>
	Daily = 1,

	/// <summary>This week (the API's default).</summary>
	Weekly,

	/// <summary>This month.</summary>
	Monthly,

	/// <summary>This year.</summary>
	Yearly,

	/// <summary>All time.</summary>
	All

}

/// <summary>How to sort comments.</summary>
public enum TraktCommentSort {

	/// <summary>Newest first.</summary>
	Newest = 1,

	/// <summary>Oldest first.</summary>
	Oldest,

	/// <summary>Most liked first.</summary>
	Likes,

	/// <summary>Most replies first.</summary>
	Replies,

	/// <summary>Highest rated by the author first.</summary>
	Highest,

	/// <summary>Lowest rated by the author first.</summary>
	Lowest,

	/// <summary>Most plays by the author first.</summary>
	Plays

}

/// <summary>Which lists to return.</summary>
public enum TraktListType {

	/// <summary>All lists.</summary>
	All = 1,

	/// <summary>Users' personal lists.</summary>
	Personal,

	/// <summary>Official lists.</summary>
	Official,

	/// <summary>Watchlists.</summary>
	Watchlist,

	/// <summary>Favorites.</summary>
	Favorites

}

/// <summary>How to sort lists.</summary>
public enum TraktListSort {

	/// <summary>Most popular first.</summary>
	Popular = 1,

	/// <summary>Most liked first.</summary>
	Likes,

	/// <summary>Most commented first.</summary>
	Comments,

	/// <summary>Most items first.</summary>
	Items,

	/// <summary>Most recently added first.</summary>
	Added,

	/// <summary>Most recently updated first.</summary>
	Updated

}

/// <summary>Who can see a list.</summary>
public enum TraktPrivacy {

	/// <summary>A value this version of TraktSharp does not know.</summary>
	Unknown,

	/// <summary>Only the owner.</summary>
	Private,

	/// <summary>Anyone.</summary>
	Public,

	/// <summary>The owner's friends.</summary>
	Friends,

	/// <summary>Anyone with the link.</summary>
	Link

}

/// <summary>A sort direction.</summary>
public enum TraktSortDirection {

	/// <summary>A value this version of TraktSharp does not know.</summary>
	Unknown,

	/// <summary>Ascending.</summary>
	Asc,

	/// <summary>Descending.</summary>
	Desc

}

/// <summary>Why an item is being reported.</summary>
public enum TraktReportReason {

	/// <summary>It is a duplicate.</summary>
	Duplicate = 1,

	/// <summary>It should be removed.</summary>
	Remove,

	/// <summary>Its data should be refreshed.</summary>
	DataRefresh,

	/// <summary>Its metadata is wrong.</summary>
	Metadata,

	/// <summary>It is adult content.</summary>
	Adult,

	/// <summary>Its runtime is wrong.</summary>
	Runtime,

	/// <summary>Its language is wrong.</summary>
	Language,

	/// <summary>It is spam.</summary>
	Spam,

	/// <summary>It has a TMDB problem.</summary>
	Tmdb,

	/// <summary>Another reason; explain in the message.</summary>
	Other,

	/// <summary>It contains spoilers (comments).</summary>
	Spoilers,

	/// <summary>It is abusive (comments).</summary>
	Abusive,

	/// <summary>It is bigoted (comments).</summary>
	Bigotry,

	/// <summary>It is political (comments).</summary>
	Political,

	/// <summary>It is off topic (comments).</summary>
	Offtopic,

	/// <summary>It is a support request (comments).</summary>
	Support,

	/// <summary>It is too short (comments).</summary>
	TooShort

}

/// <summary>A kind of media, for endpoints that take a <c>movies</c> or <c>shows</c> path segment.</summary>
public enum TraktMediaKind {

	/// <summary>Movies.</summary>
	Movies = 1,

	/// <summary>Shows.</summary>
	Shows

}

/// <summary>Where watch-now links point.</summary>
[System.Flags]
public enum TraktWatchNowLinks {

	/// <summary>Web links only (the default).</summary>
	[EnumMember(Value = "")]
	None = 0,

	/// <summary>Apple TV deep links.</summary>
	Tvos = 1,

	/// <summary>Direct links.</summary>
	Direct = 2,

	/// <summary>Android deep links.</summary>
	Android = 4,

	/// <summary>webOS launch parameters.</summary>
	Webos = 8

}

/// <summary>Whose calendar to read.</summary>
public enum TraktCalendarTarget {

	/// <summary>The signed-in user's calendar, based on what they watch. Requires OAuth.</summary>
	My = 1,

	/// <summary>Everything on Trakt.</summary>
	All

}

/// <summary>A type of media.</summary>
public enum TraktMediaType {

	/// <summary>Movies.</summary>
	Movie = 1,

	/// <summary>Shows.</summary>
	Show

}

/// <summary>Kinds of item to search for. Combine values to search several kinds at once.</summary>
[System.Flags]
public enum TraktSearchType {

	/// <summary>No type.</summary>
	None = 0,

	/// <summary>Movies.</summary>
	Movie = 1,

	/// <summary>Shows.</summary>
	Show = 2,

	/// <summary>Episodes.</summary>
	Episode = 4,

	/// <summary>People.</summary>
	Person = 8,

	/// <summary>Lists.</summary>
	List = 16

}

/// <summary>The kind of external ID to look up.</summary>
public enum TraktIdType {

	/// <summary>Trakt ID.</summary>
	Trakt = 1,

	/// <summary>IMDb ID (for example <c>tt0848228</c>).</summary>
	Imdb,

	/// <summary>TMDB ID.</summary>
	Tmdb,

	/// <summary>TVDB ID.</summary>
	Tvdb

}

/// <summary>A reaction to a comment.</summary>
public enum TraktReactionType {

	/// <summary>Like.</summary>
	Like = 1,

	/// <summary>Dislike.</summary>
	Dislike,

	/// <summary>Love.</summary>
	Love,

	/// <summary>Laugh.</summary>
	Laugh,

	/// <summary>Shocked.</summary>
	Shocked,

	/// <summary>Bravo.</summary>
	Bravo,

	/// <summary>Spoiler.</summary>
	Spoiler

}

/// <summary>Which comments to include in a comment feed.</summary>
public enum TraktCommentType {

	/// <summary>All comments.</summary>
	All = 1,

	/// <summary>Reviews only.</summary>
	Reviews,

	/// <summary>Shouts (short comments) only.</summary>
	Shouts

}

/// <summary>What a comment feed covers.</summary>
public enum TraktCommentableType {

	/// <summary>Everything.</summary>
	All = 1,

	/// <summary>Movies.</summary>
	Movies,

	/// <summary>Shows.</summary>
	Shows,

	/// <summary>Seasons.</summary>
	Seasons,

	/// <summary>Episodes.</summary>
	Episodes,

	/// <summary>Lists.</summary>
	Lists

}

/// <summary>An entry a note can be attached to.</summary>
public enum TraktNoteAttachmentType {

	/// <summary>A history entry (a play).</summary>
	History = 1,

	/// <summary>The collection entry.</summary>
	Collection,

	/// <summary>The rating.</summary>
	Rating

}

/// <summary>Kinds of item on a list. Combine values to include several.</summary>
[System.Flags]
public enum TraktItemTypes {

	/// <summary>No type.</summary>
	None = 0,

	/// <summary>Movies.</summary>
	Movie = 1,

	/// <summary>Shows.</summary>
	Show = 2,

	/// <summary>Seasons.</summary>
	Season = 4,

	/// <summary>Episodes.</summary>
	Episode = 8,

	/// <summary>People.</summary>
	Person = 16,

	/// <summary>Movies and shows.</summary>
	Media = Movie | Show,

	/// <summary>Movies, shows, seasons and episodes.</summary>
	All = Movie | Show | Season | Episode

}

/// <summary>A kind of item in a user's history, watchlist, ratings or favorites.</summary>
public enum TraktSyncType {

	/// <summary>Every kind.</summary>
	All = 1,

	/// <summary>Movies.</summary>
	Movies,

	/// <summary>Shows.</summary>
	Shows,

	/// <summary>Seasons.</summary>
	Seasons,

	/// <summary>Episodes.</summary>
	Episodes

}

/// <summary>A view of the user's collection.</summary>
public enum TraktCollectionType {

	/// <summary>Movies.</summary>
	Movies = 1,

	/// <summary>Shows, with collected seasons and episodes.</summary>
	Shows,

	/// <summary>Episodes.</summary>
	Episodes,

	/// <summary>Movies and shows.</summary>
	Media

}

/// <summary>A section items can be hidden from.</summary>
public enum TraktHiddenSection {

	/// <summary>Calendars.</summary>
	Calendar = 1,

	/// <summary>Watched progress.</summary>
	ProgressWatched,

	/// <summary>Collected progress.</summary>
	ProgressCollected,

	/// <summary>Recommendations.</summary>
	Recommendations,

	/// <summary>Comments (hides users).</summary>
	Comments,

	/// <summary>Dropped shows.</summary>
	Dropped

}

/// <summary>Whose activity to read.</summary>
public enum TraktSocialType {

	/// <summary>Friends (mutual follows).</summary>
	Friends = 1,

	/// <summary>Followers.</summary>
	Followers,

	/// <summary>People the user follows.</summary>
	Following

}

/// <summary>A section of saved filters.</summary>
public enum TraktFilterSection {

	/// <summary>Movies.</summary>
	Movies = 1,

	/// <summary>Shows.</summary>
	Shows,

	/// <summary>Calendars.</summary>
	Calendars,

	/// <summary>Search.</summary>
	Search

}

/// <summary>The kind of item to use as a profile cover.</summary>
public enum TraktCoverType {

	/// <summary>A movie.</summary>
	Movie = 1,

	/// <summary>A show.</summary>
	Show,

	/// <summary>An episode.</summary>
	Episode

}
