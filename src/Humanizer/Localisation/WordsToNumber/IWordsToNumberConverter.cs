namespace Humanizer;

/// <summary>
/// Defines a contract for converting words to numbers.
/// </summary>
public interface IWordsToNumberConverter
{
    /// <summary>
    /// Tries to convert a string representation of a number in words to its integer value.
    /// </summary>
    /// <param name="words">The string representation of the number in words.</param>
    /// <param name="parsedValue">The parsed integer value if the conversion is successful.</param>
    /// <returns>True if the conversion was successful; otherwise, false.</returns>
    bool TryConvert(string words, out int parsedValue);

    /// <summary>
    /// Tries to convert a string representation of a number in words to its integer value, 
    /// providing information about unrecognized parts of the input.
    /// </summary>
    /// <param name="words">The string representation of the number in words.</param>
    /// <param name="parsedValue">The parsed integer value if the conversion is successful.</param>
    /// <param name="unrecognizedNumber">The unrecognized parts of the input, if any.</param>
    /// <returns>True if the conversion was successful; otherwise, false.</returns>
    bool TryConvert(string words, out int parsedValue, out string? unrecognizedNumber);

    /// <summary>
    /// Converts a string representation of a number in words to its integer value.
    /// </summary>
    /// <param name="words">The string representation of the number in words.</param>
    /// <returns>The parsed integer value.</returns>
    /// <exception cref="FormatException">Thrown when the input cannot be converted to a number.</exception>
    int Convert(string words);
}