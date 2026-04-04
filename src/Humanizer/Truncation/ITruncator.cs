namespace Humanizer;

/// <summary>
/// Provides functionality to truncate a string.
/// </summary>
public interface ITruncator
{
    /// <summary>
    /// Truncates a string to a specified length, appending a truncation string if necessary.
    /// </summary>
    /// <param name="value">The string to truncate.</param>
    /// <param name="length">The length to truncate to.</param>
    /// <param name="truncationString">The string used to indicate truncation.</param>
    /// <param name="truncateFrom">Specifies the direction from which to truncate the string.</param>
    /// <returns>The truncated string, or null if the input string is null.</returns>
    [return: NotNullIfNotNull(nameof(value))]
    string? Truncate(string? value, int length, string? truncationString, TruncateFrom truncateFrom = TruncateFrom.Right);
}