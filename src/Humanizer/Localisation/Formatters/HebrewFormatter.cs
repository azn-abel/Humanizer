namespace Humanizer
{
    /// <summary>
    /// Provides formatting for Hebrew localization, extending the default formatter.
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
        /// Gets the resource key based on the number for Hebrew pluralization rules.
        /// </summary>
        /// <param name="resourceKey">The base resource key.</param>
        /// <param name="number">The number to determine the appropriate resource key.</param>
        /// <returns>
        /// The modified resource key based on the number provided.
        /// </returns>
        /// <remarks>
        /// In Hebrew pluralization, the word used for 2 entities is different from that used for other counts.
        /// For counts between 3 and 10, a different word is also used.
        /// </remarks>
        protected override string GetResourceKey(string resourceKey, int number)
        {
            // In Hebrew pluralization 2 entities gets a different word.
            if (number == 2)
            {
                return resourceKey + DualPostfix;
            }

            // In Hebrew pluralization entities where the count is between 3 and 10 gets a different word.
            // See http://lib.cet.ac.il/pages/item.asp?item=21585 for explanation
            if (number is >= 3 and <= 10)
            {
                return resourceKey + PluralPostfix;
            }

            return resourceKey;
        }
    }
}