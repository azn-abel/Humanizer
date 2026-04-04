namespace Humanizer
{
    /// <summary>
    /// Provides localization formatting for the Serbian language.
    /// </summary>
    class SerbianFormatter : DefaultFormatter
    {
        private const string PaucalPostfix = "_Paucal";

        /// <summary>
        /// Initializes a new instance of the <see cref="SerbianFormatter"/> class.
        /// </summary>
        /// <param name="culture">The culture information associated with this formatter.</param>
        public SerbianFormatter(CultureInfo culture) : base(culture)
        {
        }

        /// <summary>
        /// Gets the resource key based on the provided resource key and number.
        /// </summary>
        /// <param name="resourceKey">The base resource key.</param>
        /// <param name="number">The number to determine the appropriate resource key.</param>
        /// <returns>
        /// The modified resource key if the number is in the paucal range; otherwise, the original resource key.
        /// </returns>
        protected override string GetResourceKey(string resourceKey, int number)
        {
            var mod10 = number % 10;
            if (mod10 is > 1 and < 5)
            {
                return resourceKey + PaucalPostfix;
            }

            return resourceKey;
        }
    }
}