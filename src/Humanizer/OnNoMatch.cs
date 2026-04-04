namespace Humanizer;

/// <summary>
/// Dictating what should be done when a match is not found - currently used only for DehumanizeTo.
/// </summary>
public enum OnNoMatch
{
    /// <summary>
    /// This is the default behavior which throws a <see cref="NoMatchFoundException"/> when no match is found.
    /// </summary>
    ThrowsException,

    /// <summary>
    /// If set to <c>ReturnsNull</c>, the method returns <c>null</c> instead of throwing an exception when no match is found.
    /// </summary>
    ReturnsNull
}