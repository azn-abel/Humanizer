namespace Humanizer;

/// <summary>
/// Can truncate a string.
/// </summary>
public interface ITruncator
{
    /// <summary>
    /// Truncate a string
    /// </summary>
    /// <param name="value">The string to truncate</param>
    /// <param name="length">The length to truncate to</param>
    /// <param name="truncationString">The string used to truncate with</param>
    /// <param name="truncateFrom">The enum value used to determine from where to truncate the string</param>
    /// <returns>The truncated string</returns>
    [return: NotNullIfNotNull(nameof(value))]
    string? Truncate(string? value, int length, string? truncationString, TruncateFrom truncateFrom = TruncateFrom.Right);
}

/// <summary>
/// Specifies the direction from which to truncate the string.
/// </summary>
public enum TruncateFrom
{
    /// <summary>
    /// Truncate from the left side of the string.
    /// </summary>
    Left,

    /// <summary>
    /// Truncate from the right side of the string.
    /// </summary>
    Right
}