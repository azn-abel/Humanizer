namespace Humanizer;

/// <summary>
/// Truncate a string to a fixed length.
/// </summary>
class FixedLengthTruncator : ITruncator
{
    /// <summary>
    /// Truncates the specified string to the given length, optionally appending a truncation string.
    /// </summary>
    /// <param name="value">The string to truncate.</param>
    /// <param name="length">The maximum length of the truncated string.</param>
    /// <param name="truncationString">The string to append if truncation occurs.</param>
    /// <param name="truncateFrom">Specifies whether to truncate from the left or right.</param>
    /// <returns>
    /// The truncated string, or <c>null</c> if the input string is <c>null</c>.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the specified length is less than zero.
    /// </exception>
    public string? Truncate(string? value, int length, string? truncationString, TruncateFrom truncateFrom = TruncateFrom.Right)
    {
        if (value == null)
        {
            return null;
        }

        if (value.Length == 0 || value.Length <= length)
        {
            return value;
        }

        if (truncationString == null || truncationString.Length > length)
        {
            return truncateFrom == TruncateFrom.Right
                ? value[..length]
                : value[^length..];
        }

        return truncateFrom == TruncateFrom.Left ? StringHumanizeExtensions.Concat(truncationString.AsSpan(), value.AsSpan(value.Length - length + truncationString.Length)) : StringHumanizeExtensions.Concat(value.AsSpan(0, length - truncationString.Length), truncationString.AsSpan());
    }
}