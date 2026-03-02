namespace Humanizer;

/// <summary>
/// Abstract class that provides methods to convert genderless words to numbers.
/// </summary>
internal abstract class GenderlessWordsToNumberConverter : IWordsToNumberConverter
{
    /// <summary>
    /// Converts the specified words to an integer.
    /// </summary>
    /// <param name="words">The words to convert.</param>
    /// <returns>The converted integer value.</returns>
    public abstract int Convert(string words);

    /// <summary>
    /// Tries to convert the specified words to an integer.
    /// </summary>
    /// <param name="words">The words to convert.</param>
    /// <param name="parsedValue">The parsed integer value if conversion is successful.</param>
    /// <returns><c>true</c> if conversion is successful; otherwise, <c>false</c>.</returns>
    public abstract bool TryConvert(string words, out int parsedValue);

    /// <summary>
    /// Tries to convert the specified words to an integer and provides unrecognized parts.
    /// </summary>
    /// <param name="words">The words to convert.</param>
    /// <param name="parsedValue">The parsed integer value if conversion is successful.</param>
    /// <param name="unrecognizedNumber">The unrecognized number parts if conversion is not successful.</param>
    /// <returns><c>true</c> if conversion is successful; otherwise, <c>false</c>.</returns>
    public abstract bool TryConvert(string words, out int parsedValue, out string? unrecognizedNumber);
}