namespace Humanizer
{
    /// <summary>
    /// Provides localization formatting for the Maltese culture.
    /// </summary>
    class MalteseFormatter : DefaultFormatter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MalteseFormatter"/> class.
        /// </summary>
        /// <param name="culture">The culture information for the formatter.</param>
        public MalteseFormatter(CultureInfo culture) : base(culture)
        {
        }

        /// <summary>
        /// Gets the resource key based on the provided resource key and number.
        /// </summary>
        /// <param name="resourceKey">The original resource key.</param>
        /// <param name="number">The number to determine the appropriate resource key.</param>
        /// <returns>The modified resource key if applicable; otherwise, the original resource key.</returns>
        protected override string GetResourceKey(string resourceKey, int number)
        {
            if (number != 2)
            {
                return resourceKey;
            }

            return resourceKey switch
            {
                "DateHumanize_MultipleDaysAgo" => "DateHumanize_MultipleDaysAgo_Dual",
                "DateHumanize_MultipleDaysFromNow" => "DateHumanize_MultipleDaysFromNow_Dual",
                "DateHumanize_MultipleHoursAgo" => "DateHumanize_MultipleHoursAgo_Dual",
                "DateHumanize_MultipleHoursFromNow" => "DateHumanize_MultipleHoursFromNow_Dual",
                "DateHumanize_MultipleMonthsAgo" => "DateHumanize_MultipleMonthsAgo_Dual",
                "DateHumanize_MultipleMonthsFromNow" => "DateHumanize_MultipleMonthsFromNow_Dual",
                "DateHumanize_MultipleYearsAgo" => "DateHumanize_MultipleYearsAgo_Dual",
                "DateHumanize_MultipleYearsFromNow" => "DateHumanize_MultipleYearsFromNow_Dual",
                "TimeSpanHumanize_MultipleDays" => "TimeSpanHumanize_MultipleDays_Dual",
                "TimeSpanHumanize_MultipleYears" => "TimeSpanHumanize_MultipleYears_Dual",
                "TimeSpanHumanize_MultipleMonths" => "TimeSpanHumanize_MultipleMonths_Dual",
                "TimeSpanHumanize_MultipleHours" => "TimeSpanHumanize_MultipleHours_Dual",
                "TimeSpanHumanize_MultipleWeeks" => "TimeSpanHumanize_MultipleWeeks_Dual",
                _ => resourceKey,
            };
        }
    }
}