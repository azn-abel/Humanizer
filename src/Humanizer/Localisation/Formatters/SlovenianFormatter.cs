namespace Humanizer
{
    /// <summary>
    /// Provides localization formatting for the Slovenian language.
    /// </summary>
    class SlovenianFormatter : DefaultFormatter
    {
        private const string DualPostfix = "_Dual";
        private const string TrialQuadralPostfix = "_Paucal";

        /// <summary>
        /// Initializes a new instance of the <see cref="SlovenianFormatter"/> class.
        /// </summary>
        /// <param name="culture">The culture information for the formatter.</param>
        public SlovenianFormatter(CultureInfo culture) : base(culture)
        {
        }

        /// <summary>
        /// Gets the resource key based on the number provided.
        /// </summary>
        /// <param name="resourceKey">The base resource key.</param>
        /// <param name="number">The number to determine the appropriate resource key.</param>
        /// <returns>The modified resource key based on the number.</returns>
        /// <remarks>
        /// If the number is 2, the dual postfix is appended.
        /// If the number is 3 or 4, the trial quadral postfix is appended.
        /// Otherwise, the original resource key is returned.
        /// </remarks>
        protected override string GetResourceKey(string resourceKey, int number)
        {
            if (number == 2)
            {
                return resourceKey + DualPostfix;
            }

            // When the count is three or four some words have a different form when counting in Slovenian language
            if (number is 3 or 4)
            {
                return resourceKey + TrialQuadralPostfix;
            }

            return resourceKey;
        }
    }
}