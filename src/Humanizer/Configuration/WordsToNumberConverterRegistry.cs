namespace Humanizer
{
    /// <summary>
    /// A registry for converting words to numbers based on the specified culture.
    /// </summary>
    internal class WordsToNumberConverterRegistry : LocaliserRegistry<IWordsToNumberConverter>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WordsToNumberConverterRegistry"/> class.
        /// </summary>
        public WordsToNumberConverterRegistry()
            : base(culture => culture.TwoLetterISOLanguageName == "en"
                ? new EnglishWordsToNumberConverter()
                : new DefaultWordsToNumberConverter(culture)) =>
                 Register("en", _ => new EnglishWordsToNumberConverter());
    }
}