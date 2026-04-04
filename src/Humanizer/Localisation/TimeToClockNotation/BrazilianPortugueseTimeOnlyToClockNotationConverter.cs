#if NET6_0_OR_GREATER

namespace Humanizer
{
    /// <summary>
    /// Converts a <see cref="TimeOnly"/> instance to a clock notation string in Brazilian Portuguese.
    /// </summary>
    class BrazilianPortugueseTimeOnlyToClockNotationConverter : ITimeOnlyToClockNotationConverter
    {
        /// <summary>
        /// Converts the specified <see cref="TimeOnly"/> to a clock notation string.
        /// </summary>
        /// <param name="time">The time to convert.</param>
        /// <param name="roundToNearestFive">Specifies whether to round the minutes to the nearest five.</param>
        /// <returns>A string representing the time in clock notation.</returns>
        /// <remarks>
        /// The method handles special cases for midnight and noon, and rounds the minutes based on the specified parameter.
        /// </remarks>
        public string Convert(TimeOnly time, ClockNotationRounding roundToNearestFive)
        {
            switch (time)
            {
                case { Hour: 0, Minute: 0 }:
                    return "meia-noite";
                case { Hour: 12, Minute: 0 }:
                    return "meio-dia";
            }

            var normalizedHour = time.Hour % 12;
            var normalizedMinutes = (int)(roundToNearestFive == ClockNotationRounding.NearestFiveMinutes
                ? 5 * Math.Round(time.Minute / 5.0)
                : time.Minute);

            return normalizedMinutes switch
            {
                00 => $"{normalizedHour.ToWords(GrammaticalGender.Feminine)} em ponto",
                30 => $"{normalizedHour.ToWords(GrammaticalGender.Feminine)} e meia",
                40 => $"vinte para as {(normalizedHour + 1).ToWords(GrammaticalGender.Feminine)}",
                45 => $"quinze para as {(normalizedHour + 1).ToWords(GrammaticalGender.Feminine)}",
                50 => $"dez para as {(normalizedHour + 1).ToWords(GrammaticalGender.Feminine)}",
                55 => $"cinco para as {(normalizedHour + 1).ToWords(GrammaticalGender.Feminine)}",
                60 => $"{(normalizedHour + 1).ToWords(GrammaticalGender.Feminine)} em ponto",
                _ => $"{normalizedHour.ToWords(GrammaticalGender.Feminine)} e {normalizedMinutes.ToWords()}"
            };
        }
    }
}

#endif