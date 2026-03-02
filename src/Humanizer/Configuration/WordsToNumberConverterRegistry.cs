namespace Humanizer;

/// <summary>
/// Registry for converting words to numbers based on the specified culture.
/// </summary>
internal class WordsToNumberConverterRegistry : LocaliserRegistry<IWordsToNumberConverter>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WordsToNumberConverterRegistry"/> class.
    /// </summary>
    /// <remarks>
    /// The constructor registers the English words to number converter for the "en" culture.
    /// For other cultures, it registers a default words to number converter.
    /// </remarks>
    public WordsToNumberConverterRegistry()
        : base(culture => culture.TwoLetterISOLanguageName == "en"
            ? new EnglishWordsToNumberConverter()
            : new DefaultWordsToNumberConverter(culture)) =>
             Register("en", _ => new EnglishWordsToNumberConverter());
}