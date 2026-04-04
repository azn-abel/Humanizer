namespace Humanizer
{
    /// <summary>
    /// Provides formatting for Ukrainian localization.
    /// </summary>
    class UkrainianFormatter : DefaultFormatter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UkrainianFormatter"/> class.
        /// </summary>
        /// <param name="culture">The culture information for the formatter.</param>
        public UkrainianFormatter(CultureInfo culture)
            : base(culture)
        {
        }

        /// <summary>
        /// Gets the resource key based on the grammatical number.
        /// </summary>
        /// <param name="resourceKey">The base resource key.</param>
        /// <param name="number">The number to determine the grammatical form.</param>
        /// <returns>The formatted resource key based on the grammatical number.</returns>
        protected override string GetResourceKey(string resourceKey, int number)
        {
            var grammaticalNumber = RussianGrammaticalNumberDetector.Detect(number);
            return grammaticalNumber switch
            {
                RussianGrammaticalNumber.Singular => resourceKey + "_Singular",
                RussianGrammaticalNumber.Paucal => resourceKey + "_Paucal",
                _ => resourceKey
            };
        }

        /// <summary>
        /// Converts a number to its word representation based on the time unit and culture.
        /// </summary>
        /// <param name="unit">The time unit to convert.</param>
        /// <param name="number">The number to convert to words.</param>
        /// <param name="culture">The culture information for the conversion.</param>
        /// <returns>The word representation of the number.</returns>
        protected override string NumberToWords(TimeUnit unit, int number, CultureInfo culture) =>
            number.ToWords(GetUnitGender(unit), culture);

        /// <summary>
        /// Gets the grammatical gender for the specified time unit.
        /// </summary>
        /// <param name="unit">The time unit to determine the gender for.</param>
        /// <returns>The grammatical gender associated with the time unit.</returns>
        static GrammaticalGender GetUnitGender(TimeUnit unit) =>
            unit switch
            {
                TimeUnit.Day or TimeUnit.Week or TimeUnit.Month or TimeUnit.Year => GrammaticalGender.Masculine,
                _ => GrammaticalGender.Feminine
            };
    }
}