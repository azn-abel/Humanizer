namespace Humanizer
{
    /// <summary>
    /// Provides localization formatting for the Croatian language.
    /// </summary>
    class CroatianFormatter : DefaultFormatter
    {
        private const string PaucalPostfix = "_Paucal";

        /// <summary>
        /// Initializes a new instance of the <see cref="CroatianFormatter"/> class.
        /// </summary>
        /// <param name="culture">The culture information for the formatter.</param>
        public CroatianFormatter(CultureInfo culture) : base(culture)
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
            if (mod10 is > 1 and < 5 && number != 12 && number != 13 && number != 14)
            {
                return resourceKey + PaucalPostfix;
            }

            return resourceKey;
        }
    }
}