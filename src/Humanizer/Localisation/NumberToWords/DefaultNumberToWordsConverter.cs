namespace Humanizer;

/// <summary>
/// Converts numbers to their word representation in a specified culture.
/// </summary>
class DefaultNumberToWordsConverter(CultureInfo? culture) : GenderlessNumberToWordsConverter
{
    /// <summary>
    /// The culture to use for converting numbers to words.
    /// </summary>
    readonly CultureInfo? culture = culture;

    /// <summary>
    /// Converts a number to its word representation.
    /// </summary>
    /// <param name="number">The number to be turned to words.</param>
    /// <returns>A string representing the number in words.</returns>
    public override string Convert(long number) =>
        number.ToString(culture);

    /// <summary>
    /// Converts a number to its ordinal word representation.
    /// </summary>
    /// <param name="number">The number to be turned to ordinal words.</param>
    /// <returns>A string representing the ordinal form of the number in words.</returns>
    public override string ConvertToOrdinal(int number) =>
        number.ToString(culture);
}