namespace Humanizer
{
    /// <summary>
    /// Represents a formatter for the Catalan language.
    /// </summary>
    class CatalanFormatter : DefaultFormatter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CatalanFormatter"/> class.
        /// </summary>
        /// <param name="culture">The culture information for the formatter.</param>
        public CatalanFormatter(CultureInfo culture) : base(culture) { }

        /// <summary>
        /// Formats the specified time unit into a string representation.
        /// </summary>
        /// <param name="unit">The time unit to format.</param>
        /// <param name="resourceKey">The resource key for the formatting string.</param>
        /// <param name="number">The number to format.</param>
        /// <param name="toWords">Indicates whether to convert the number to words.</param>
        /// <returns>A formatted string representation of the time unit.</returns>
        /// <exception cref="ArgumentException">Thrown when the resource key is invalid.</exception>
        protected override string Format(TimeUnit unit, string resourceKey, int number, bool toWords = false)
        {
            var resolvedKey = GetResourceKey(resourceKey, number);
            var resourceString = Resources.GetResource(resolvedKey, Culture);

            var gender = unit switch
            {
                TimeUnit.Hour or TimeUnit.Week => GrammaticalGender.Feminine,
                _ => GrammaticalGender.Masculine
            };

            return string.Format(resourceString, toWords ? number.ToWords(gender, Culture) : number);
        }
    }
}