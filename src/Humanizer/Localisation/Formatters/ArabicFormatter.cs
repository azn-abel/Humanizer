namespace Humanizer
{
    /// <summary>
    /// Provides formatting for Arabic localization.
    /// </summary>
    class ArabicFormatter : DefaultFormatter
    {
        private const string DualPostfix = "_Dual";
        private const string PluralPostfix = "_Plural";

        /// <summary>
        /// Initializes a new instance of the <see cref="ArabicFormatter"/> class.
        /// </summary>
        /// <param name="culture">The culture information to use for formatting.</param>
        public ArabicFormatter(CultureInfo culture) : base(culture)
        {
        }

        /// <summary>
        /// Gets the resource key based on the number for Arabic pluralization.
        /// </summary>
        /// <param name="resourceKey">The base resource key.</param>
        /// <param name="number">The number to determine the pluralization form.</param>
        /// <returns>The resource key modified for the appropriate pluralization form.</returns>
        /// <remarks>
        /// In Arabic pluralization, the word for 2 entities is different from the word for other counts.
        /// Counts between 3 and 10 also have a distinct word.
        /// </remarks>
        protected override string GetResourceKey(string resourceKey, int number)
        {
            // In Arabic pluralization 2 entities gets a different word.
            if (number == 2)
            {
                return resourceKey + DualPostfix;
            }

            // In Arabic pluralization entities where the count is between 3 and 10 gets a different word.
            if (number is >= 3 and <= 10)
            {
                return resourceKey + PluralPostfix;
            }

            return resourceKey;
        }
    }
}