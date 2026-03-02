namespace Humanizer
{
    /// <summary>
    /// Formatter for Czech, Slovak, and Polish cultures.
    /// </summary>
    class CzechSlovakPolishFormatter : DefaultFormatter
    {
        private const string PaucalPostfix = "_Paucal";

        /// <summary>
        /// Initializes a new instance of the <see cref="CzechSlovakPolishFormatter"/> class.
        /// </summary>
        /// <param name="culture">The culture information to use for formatting.</param>
        public CzechSlovakPolishFormatter(CultureInfo culture) : base(culture)
        {
        }

        /// <summary>
        /// Gets the resource key based on the number provided.
        /// </summary>
        /// <param name="resourceKey">The base resource key.</param>
        /// <param name="number">The number to determine the appropriate resource key.</param>
        /// <returns>The resource key that corresponds to the number.</returns>
        protected override string GetResourceKey(string resourceKey, int number)
        {
            if (number is > 1 and < 5)
            {
                return resourceKey + PaucalPostfix;
            }

            return resourceKey;
        }
    }
}