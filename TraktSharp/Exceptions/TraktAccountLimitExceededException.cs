namespace TraktSharp.Exceptions;

/// <summary>
///     420 Account Limit Exceeded: the user has reached a limit such as the number of lists or list items. Read the
///     limits from <c>Users.GetSettingsAsync()</c>. Retrying will not help until the user makes room or upgrades.
/// </summary>
public class TraktAccountLimitExceededException : TraktException {

	/// <summary>Creates a new instance.</summary>
	public TraktAccountLimitExceededException(string message, TraktErrorContext context) : base(message, context) { }

}
