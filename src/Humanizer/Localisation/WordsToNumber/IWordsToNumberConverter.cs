namespace Humanizer;

/// <summary>
/// Defines a contract for converting words representing numbers into their integer equivalents.
/// </summary>
public interface IWordsToNumberConverter
{
    /// <summary>
    /// Attempts to convert a string of words into an integer value.
    /// </summary>
    /// <param name="words">The string of words representing a number.</param>
    /// <param name="parsedValue">The parsed integer value if the conversion is successful.</param>
    /// <returns><c>true</c> if the conversion was successful; otherwise, <c>false</c>.</returns>
    bool TryConvert(string words, out int parsedValue);

    /// <summary>
    /// Attempts to convert a string of words into an integer value, providing information about unrecognized parts.
    /// </summary>
    /// <param name="words">The string of words representing a number.</param>
    /// <param name="parsedValue">The parsed integer value if the conversion is successful.</param>
    /// <param name="unrecognizedNumber">A string containing any unrecognized parts of the input.</param>
    /// <returns><c>true</c> if the conversion was successful; otherwise, <c>false</c>.</returns>
    bool TryConvert(string words, out int parsedValue, out string? unrecognizedNumber);

    /// <summary>
    /// Converts a string of words into an integer value.
    /// </summary>
    /// <param name="words">The string of words representing a number.</param>
    /// <returns>The integer value corresponding to the words.</returns>
    /// <exception cref="FormatException">Thrown when the input cannot be converted to an integer.</exception>
    int Convert(string words);
}