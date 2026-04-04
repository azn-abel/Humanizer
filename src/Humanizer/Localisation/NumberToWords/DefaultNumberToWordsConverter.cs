namespace Humanizer;

/// <summary>
/// Converts numbers to their word representation in a specified culture.
/// </summary>
/// <remarks>
/// This class inherits from <see cref="GenderlessNumberToWordsConverter"/> and provides
/// functionality to convert both cardinal and ordinal numbers to words.
/// </remarks>
class DefaultNumberToWordsConverter(CultureInfo? culture) : GenderlessNumberToWordsConverter
{
    readonly CultureInfo? culture = culture;

    /// <summary>
    /// Converts a given number to its word representation.
    /// </summary>
    /// <param name="number">The number to be turned to words.</param>
    /// <returns>A string representing the number in words.</returns>
    public override string Convert(long number) =>
        number.ToString(culture);

    /// <summary>
    /// Converts a given number to its ordinal word representation.
    /// </summary>
    /// <param name="number">The number to be turned to ordinal words.</param>
    /// <returns>A string representing the ordinal number in words.</returns>
    public override string ConvertToOrdinal(int number) =>
        number.ToString(culture);
}