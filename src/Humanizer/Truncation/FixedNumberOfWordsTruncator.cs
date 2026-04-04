namespace Humanizer;

/// <summary>
/// Truncate a string to a fixed number of words.
/// </summary>
class FixedNumberOfWordsTruncator : ITruncator
{
    /// <summary>
    /// Truncates the specified string to a fixed number of words.
    /// </summary>
    /// <param name="value">The string to truncate.</param>
    /// <param name="length">The maximum number of words allowed in the truncated string.</param>
    /// <param name="truncationString">The string to append if truncation occurs.</param>
    /// <param name="truncateFrom">Specifies whether to truncate from the left or right.</param>
    /// <returns>The truncated string, or the original string if it contains fewer words than the specified length.</returns>
    public string? Truncate(string? value, int length, string? truncationString, TruncateFrom truncateFrom = TruncateFrom.Right)
    {
        if (value == null)
        {
            return null;
        }

        if (value.Length == 0)
        {
            return value;
        }

        // Count words without allocating array
        var numberOfWords = 0;
        var wasWhiteSpace = true;
        foreach (var c in value)
        {
            if (char.IsWhiteSpace(c))
            {
                wasWhiteSpace = true;
            }
            else if (wasWhiteSpace)
            {
                numberOfWords++;
                wasWhiteSpace = false;
            }
        }

        if (numberOfWords <= length)
        {
            return value;
        }

        return truncateFrom == TruncateFrom.Left
            ? TruncateFromLeft(value, length, truncationString)
            : TruncateFromRight(value, length, truncationString);
    }

    /// <summary>
    /// Truncates the specified string from the right to a fixed number of words.
    /// </summary>
    /// <param name="value">The string to truncate.</param>
    /// <param name="length">The maximum number of words allowed in the truncated string.</param>
    /// <param name="truncationString">The string to append if truncation occurs.</param>
    /// <returns>The truncated string from the right.</returns>
    static string TruncateFromRight(string value, int length, string? truncationString)
    {
        var lastCharactersWasWhiteSpace = true;
        var numberOfWordsProcessed = 0;
        for (var i = 0; i < value.Length; i++)
        {
            if (char.IsWhiteSpace(value[i]))
            {
                if (!lastCharactersWasWhiteSpace)
                {
                    numberOfWordsProcessed++;
                }

                lastCharactersWasWhiteSpace = true;

                if (numberOfWordsProcessed == length)
                {
                    return StringHumanizeExtensions.Concat(value.AsSpan(0, i), truncationString.AsSpan());
                }
            }
            else
            {
                lastCharactersWasWhiteSpace = false;
            }
        }
        return value + truncationString;
    }

    /// <summary>
    /// Truncates the specified string from the left to a fixed number of words.
    /// </summary>
    /// <param name="value">The string to truncate.</param>
    /// <param name="length">The maximum number of words allowed in the truncated string.</param>
    /// <param name="truncationString">The string to append if truncation occurs.</param>
    /// <returns>The truncated string from the left.</returns>
    static string TruncateFromLeft(string value, int length, string? truncationString)
    {
        var lastCharactersWasWhiteSpace = true;
        var numberOfWordsProcessed = 0;
        for (var i = value.Length - 1; i > 0; i--)
        {
            if (char.IsWhiteSpace(value[i]))
            {
                if (!lastCharactersWasWhiteSpace)
                {
                    numberOfWordsProcessed++;
                }

                lastCharactersWasWhiteSpace = true;

                if (numberOfWordsProcessed == length)
                {
                    return StringHumanizeExtensions.Concat(truncationString.AsSpan(), value.AsSpan(i + 1).TrimEnd());
                }
            }
            else
            {
                lastCharactersWasWhiteSpace = false;
            }
        }
        return truncationString + value;
    }
}