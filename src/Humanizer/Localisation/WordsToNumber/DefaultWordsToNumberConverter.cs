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
    /// <param name="culture">The culture information used for number conversion.</param>
    public DefaultWordsToNumberConverter(CultureInfo culture) : base(culture)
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
    /// Attempts to convert the specified words into an integer.
    /// </summary>
    /// <param name="words">The words representing a number.</param>
    /// <param name="parsedValue">When this method returns, contains the integer equivalent of the specified words, if the conversion succeeded; otherwise, zero.</param>
    /// <returns><c>true</c> if the conversion succeeded; otherwise, <c>false</c>.</returns>
    public override bool TryConvert(string words, out int parsedValue) => TryConvert(words, out parsedValue, out _);

    /// <summary>
    /// Attempts to convert the specified words into an integer, providing information about unrecognized words.
    /// </summary>
    /// <param name="words">The words representing a number.</param>
    /// <param name="parsedValue">When this method returns, contains the integer equivalent of the specified words, if the conversion succeeded; otherwise, zero.</param>
    /// <param name="unrecognizedWord">When this method returns, contains any unrecognized words from the input.</param>
    /// <returns><c>true</c> if the conversion succeeded; otherwise, <c>false</c>.</returns>
    /// <exception cref="NotSupportedException">Thrown when the culture is not supported for words-to-number conversion.</exception>
    public override bool TryConvert(string words, out int parsedValue, out string? unrecognizedWord)
    {
        if (cultureInfo.TwoLetterISOLanguageName == "en")
        {
            return new EnglishWordsToNumberConverter().TryConvert(words, out parsedValue, out unrecognizedWord);
        }
        throw new NotSupportedException($"Words-to-number conversion is not supported for '{cultureInfo.TwoLetterISOLanguageName}'.");
    }
}