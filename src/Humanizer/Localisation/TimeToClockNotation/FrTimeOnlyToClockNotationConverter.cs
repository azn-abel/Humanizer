#if NET6_0_OR_GREATER

namespace Humanizer
{
    /// <summary>
    /// Converts a <see cref="TimeOnly"/> instance to a clock notation in French.
    /// </summary>
    class FrTimeOnlyToClockNotationConverter : ITimeOnlyToClockNotationConverter
    {
        /// <summary>
        /// Converts the specified <see cref="TimeOnly"/> to a string representation in clock notation.
        /// </summary>
        /// <param name="time">The time to convert.</param>
        /// <param name="roundToNearestFive">The rounding option for the minutes.</param>
        /// <returns>A string representing the time in French clock notation.</returns>
        public string Convert(TimeOnly time, ClockNotationRounding roundToNearestFive)
        {
            var normalizedMinutes = (int)(roundToNearestFive == ClockNotationRounding.NearestFiveMinutes
                ? 5 * Math.Round(time.Minute / 5.0)
                : time.Minute);

            return normalizedMinutes switch
            {
                00 => GetHourExpression(time.Hour),
                60 => GetHourExpression(time.Hour + 1),
                _ => $"{GetHourExpression(time.Hour)} {normalizedMinutes.ToWords(GrammaticalGender.Feminine)}"
            };

            /// <summary>
            /// Gets the hour expression in French based on the hour value.
            /// </summary>
            /// <param name="hour">The hour to convert.</param>
            /// <returns>A string representing the hour in French.</returns>
            static string GetHourExpression(int hour) =>
                hour switch
                {
                    0 => "minuit",
                    12 => "midi",
                    _ => hour.ToWords(GrammaticalGender.Feminine) + (hour > 1 ? " heures" : " heure")
                };
        }
    }
}

#endif