namespace Humanizer
{
    /// <summary>
    /// Provides formatting for Bulgarian language localization.
    /// </summary>
    class BulgarianFormatter : DefaultFormatter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BulgarianFormatter"/> class.
        /// </summary>
        /// <param name="culture">The culture information for the formatter.</param>
        public BulgarianFormatter(CultureInfo culture)
            : base(culture)
        {
        }

        /// <summary>
        /// Converts a number to its word representation based on the specified time unit.
        /// </summary>
        /// <param name="unit">The time unit to be used for conversion.</param>
        /// <param name="number">The number to convert to words.</param>
        /// <param name="culture">The culture information for the conversion.</param>
        /// <returns>A string representing the number in words.</returns>
        protected override string NumberToWords(TimeUnit unit, int number, CultureInfo culture) =>
            number.ToWords(GetUnitGender(unit), culture);

        /// <summary>
        /// Determines the grammatical gender of the specified time unit.
        /// </summary>
        /// <param name="unit">The time unit for which to determine the gender.</param>
        /// <returns>The grammatical gender of the time unit.</returns>
        static GrammaticalGender GetUnitGender(TimeUnit unit) =>
            unit switch
            {
                TimeUnit.Hour or TimeUnit.Day or TimeUnit.Month => GrammaticalGender.Masculine,
                _ => GrammaticalGender.Feminine
            };
    }
}