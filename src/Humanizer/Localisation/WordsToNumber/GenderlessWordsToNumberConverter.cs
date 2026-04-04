namespace Humanizer;

/// <summary>
/// Abstract base class for converting genderless words to numbers.
/// </summary>
internal abstract class GenderlessWordsToNumberConverter : IWordsToNumberConverter
{
    /// <summary>
    /// Converts the specified words to an integer number.
    /// </summary>
    /// <param name="words">The words representing a number.</param>
    /// <returns>The converted integer number.</returns>
    public abstract int Convert(string words);

    /// <summary>
    /// Tries to convert the specified words to an integer number.
    /// </summary>
    /// <param name="words">The words representing a number.</param>
    /// <param name="parsedValue">When this method returns, contains the converted integer number if the conversion succeeded; otherwise, zero.</param>
    /// <returns><c>true</c> if the conversion succeeded; otherwise, <c>false</c>.</returns>
    public abstract bool TryConvert(string words, out int parsedValue);

    /// <summary>
    /// Tries to convert the specified words to an integer number and provides information about unrecognized parts.
    /// </summary>
    /// <param name="words">The words representing a number.</param>
    /// <param name="parsedValue">When this method returns, contains the converted integer number if the conversion succeeded; otherwise, zero.</param>
    /// <param name="unrecognizedNumber">When this method returns, contains any unrecognized parts of the input words.</param>
    /// <returns><c>true</c> if the conversion succeeded; otherwise, <c>false</c>.</returns>
    public abstract bool TryConvert(string words, out int parsedValue, out string? unrecognizedNumber);
}