namespace Humanizer;

/// <summary>
/// Converts words representing numbers into their integer equivalents based on the specified culture.
/// </summary>
internal class DefaultWordsToNumberConverter : GenderlessWordsToNumberConverter
{
    private readonly CultureInfo cultureInfo;

    /// <summary>
    /// Initializes a new instance of the <see cref="DefaultWordsToNumberConverter"/> class.
    /// </summary>
    /// <param name="culture">The culture information used for conversion.</param>
    public DefaultWordsToNumberConverter(CultureInfo culture) : base()
    {
        cultureInfo = culture;
    }

    /// <summary>
    /// Converts the specified words into an integer.
    /// </summary>
    /// <param name="words">The words representing a number.</param>
    /// <returns>The integer equivalent of the specified words.</returns>
    public override int Convert(string words)
    {
        TryConvert(words, out var parsedValue);
        return parsedValue;
    }

    /// <summary>
    /// Tries to convert the specified words into an integer.
    /// </summary>
    /// <param name="words">The words representing a number.</param>
    /// <param name="parsedValue">The parsed integer value if conversion is successful.</param>
    /// <returns><c>true</c> if the conversion was successful; otherwise, <c>false</c>.</returns>
    public override bool TryConvert(string words, out int parsedValue) => TryConvert(words, out parsedValue, out _);

    /// <summary>
    /// Tries to convert the specified words into an integer, providing an output for unrecognized words.
    /// </summary>
    /// <param name="words">The words representing a number.</param>
    /// <param name="parsedValue">The parsed integer value if conversion is successful.</param>
    /// <param name="unrecognizedWord">The unrecognized word if conversion fails.</param>
    /// <returns><c>true</c> if the conversion was successful; otherwise, <c>false</c>.</returns>
    /// <exception cref="NotSupportedException">Thrown when the culture is not supported for conversion.</exception>
    public override bool TryConvert(string words, out int parsedValue, out string? unrecognizedWord)
    {
        if (cultureInfo.TwoLetterISOLanguageName == "en")
        {
            return new EnglishWordsToNumberConverter().TryConvert(words, out parsedValue, out unrecognizedWord);
        }
        throw new NotSupportedException($"Words-to-number conversion is not supported for '{cultureInfo.TwoLetterISOLanguageName}'.");
    }
}