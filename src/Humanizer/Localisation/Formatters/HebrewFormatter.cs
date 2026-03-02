namespace Humanizer
{
    /// <summary>
    /// Formatter for Hebrew localization.
    /// </summary>
    class HebrewFormatter : DefaultFormatter
    {
        private const string DualPostfix = "_Dual";
        private const string PluralPostfix = "_Plural";

        /// <summary>
        /// Initializes a new instance of the <see cref="HebrewFormatter"/> class.
        /// </summary>
        /// <param name="culture">The culture information for the formatter.</param>
        public HebrewFormatter(CultureInfo culture) : base(culture)
        {
        }

        /// <summary>
        /// Gets the resource key based on the number for Hebrew pluralization.
        /// </summary>
        /// <param name="resourceKey">The base resource key.</param>
        /// <param name="number">The number to determine the pluralization.</param>
        /// <returns>The resource key modified for pluralization based on the number.</returns>
        /// <remarks>
        /// In Hebrew pluralization, 2 entities get a different word, and entities where the count is between 3 and 10 get another different word.
        /// </remarks>
        protected override string GetResourceKey(string resourceKey, int number)
        {
            //In Hebrew pluralization 2 entities gets a different word.
            if (number == 2)
            {
                return resourceKey + DualPostfix;
            }

            //In Hebrew pluralization entities where the count is between 3 and 10 gets a different word.
            //See http://lib.cet.ac.il/pages/item.asp?item=21585 for explanation
            if (number is >= 3 and <= 10)
            {
                return resourceKey + PluralPostfix;
            }

            return resourceKey;
        }
    }
}