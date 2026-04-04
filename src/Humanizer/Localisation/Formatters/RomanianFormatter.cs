namespace Humanizer
{
    /// <summary>
    /// Provides formatting for Romanian language localization.
    /// </summary>
    class RomanianFormatter : DefaultFormatter
    {
        private const int PrepositionIndicatingDecimals = 2;
        private const int MaxNumeralWithNoPreposition = 19;
        private const int MinNumeralWithNoPreposition = 1;
        private const string UnitPreposition = " de";

        private static readonly double Divider = Math.Pow(10, PrepositionIndicatingDecimals);

        /// <summary>
        /// Initializes a new instance of the <see cref="RomanianFormatter"/> class.
        /// </summary>
        /// <param name="culture">The culture information to use for formatting.</param>
        public RomanianFormatter(CultureInfo culture) : base(culture)
        {
        }

        /// <summary>
        /// Formats the specified time unit into a string representation.
        /// </summary>
        /// <param name="unit">The time unit to format.</param>
        /// <param name="resourceKey">The resource key for localization.</param>
        /// <param name="number">The number to format.</param>
        /// <param name="toWords">Indicates whether to convert the number to words.</param>
        /// <returns>A formatted string representation of the time unit.</returns>
        protected override string Format(TimeUnit unit, string resourceKey, int number, bool toWords = false)
        {
            var format = Resources.GetResource(GetResourceKey(resourceKey, number), Culture);
            var preposition = ShouldUsePreposition(number)
                ? UnitPreposition
                : string.Empty;

            return string.Format(format, number, preposition);
        }

        /// <summary>
        /// Determines whether a preposition should be used based on the given number.
        /// </summary>
        /// <param name="number">The number to evaluate.</param>
        /// <returns><c>true</c> if a preposition should be used; otherwise, <c>false</c>.</returns>
        private static bool ShouldUsePreposition(int number)
        {
            var prepositionIndicatingNumeral = Math.Abs(number % Divider);
            return prepositionIndicatingNumeral is < MinNumeralWithNoPreposition or > MaxNumeralWithNoPreposition;
        }
    }
}