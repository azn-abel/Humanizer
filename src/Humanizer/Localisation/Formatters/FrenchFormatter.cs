namespace Humanizer
{
    /// <summary>
    /// Provides localization formatting for the French language.
    /// </summary>
    class FrenchFormatter : DefaultFormatter
    {
        private const string DualPostfix = "_Dual";

        /// <summary>
        /// Initializes a new instance of the <see cref="FrenchFormatter"/> class.
        /// </summary>
        /// <param name="culture">The culture information for the formatter.</param>
        public FrenchFormatter(CultureInfo culture) : base(culture)
        {
        }

        /// <summary>
        /// Gets the resource key based on the provided resource key and number.
        /// </summary>
        /// <param name="resourceKey">The original resource key.</param>
        /// <param name="number">The number to determine the appropriate resource key.</param>
        /// <returns>The modified resource key based on the number.</returns>
        protected override string GetResourceKey(string resourceKey, int number)
        {
            if (number == 2 && resourceKey is "DateHumanize_MultipleDaysAgo" or "DateHumanize_MultipleDaysFromNow")
            {
                return resourceKey + DualPostfix;
            }

            if (number == 0 && resourceKey.StartsWith("TimeSpanHumanize_Multiple"))
            {
                return resourceKey + "_Singular";
            }

            return resourceKey;
        }
    }
}