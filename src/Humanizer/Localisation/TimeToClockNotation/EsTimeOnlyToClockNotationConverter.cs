#if NET6_0_OR_GREATER

namespace Humanizer
{
    /// <summary>
    /// Converts a <see cref="TimeOnly"/> instance to a clock notation string in Spanish.
    /// </summary>
    class EsTimeOnlyToClockNotationConverter : ITimeOnlyToClockNotationConverter
    {
        const int MORNING = 6; // The hour that defines the start of the morning period.
        const int NOON = 12; // The hour that defines noon.
        const int AFTERNOON = 21; // The hour that defines the start of the evening period.

        /// <summary>
        /// Converts the specified <see cref="TimeOnly"/> to a clock notation string.
        /// </summary>
        /// <param name="time">The time to convert.</param>
        /// <param name="roundToNearestFive">The rounding option for minutes.</param>
        /// <returns>A string representing the time in clock notation.</returns>
        public string Convert(TimeOnly time, ClockNotationRounding roundToNearestFive)
        {
            switch (time)
            {
                case { Hour: 0, Minute: 0 }:
                    return "medianoche";

                case { Hour: 12, Minute: 0 }:
                    return "mediodía";
            }

            var article = GetArticle(time);
            var articleNextHour = GetArticle(time.AddHours(1));
            var hour = NormalizeHour(time).ToWords(GrammaticalGender.Feminine);
            var nextHour = NormalizeHour(time.AddHours(1)).ToWords(GrammaticalGender.Feminine);
            var dayPeriod = GetDayPeriod(time);
            var dayPeriodNextHour = GetDayPeriod(time.AddHours(1));

            var normalizedMinutes = (int)(roundToNearestFive == ClockNotationRounding.NearestFiveMinutes
                ? 5 * Math.Round(time.Minute / 5.0)
                : time.Minute);

            return normalizedMinutes switch
            {
                0 => $"{article} {hour} {dayPeriod}",
                15 => $"{article} {hour} y cuarto {dayPeriod}",
                30 => $"{article} {hour} y media {dayPeriod}",
                35 => $"{articleNextHour} {nextHour} menos veinticinco {dayPeriodNextHour}",
                40 => $"{articleNextHour} {nextHour} menos veinte {dayPeriodNextHour}",
                45 => $"{articleNextHour} {nextHour} menos cuarto {dayPeriodNextHour}",
                50 => $"{articleNextHour} {nextHour} menos diez {dayPeriodNextHour}",
                55 => $"{articleNextHour} {nextHour} menos cinco {dayPeriodNextHour}",
                60 => $"{articleNextHour} {nextHour} {dayPeriodNextHour}",
                _ => $"{article} {hour} y {normalizedMinutes.ToWords()} {dayPeriod}"
            };
        }

        /// <summary>
        /// Normalizes the hour to a 12-hour format.
        /// </summary>
        /// <param name="time">The time to normalize.</param>
        /// <returns>The normalized hour as an integer.</returns>
        static int NormalizeHour(TimeOnly time) =>
            time.Hour % 12 != 0 ? time.Hour % 12 : 12;

        /// <summary>
        /// Gets the appropriate article for the given time.
        /// </summary>
        /// <param name="time">The time to evaluate.</param>
        /// <returns>A string representing the article.</returns>
        static string GetArticle(TimeOnly time) =>
            time.Hour is 1 or 13 ? "la" : "las";

        /// <summary>
        /// Determines the day period for the given time.
        /// </summary>
        /// <param name="time">The time to evaluate.</param>
        /// <returns>A string representing the day period.</returns>
        static string GetDayPeriod(TimeOnly time)
        {
            if (IsEarlyMorning(time))
            {
                return "de la madrugada";
            }

            if (IsMorning(time))
            {
                return "de la mañana";
            }

            if (IsAfternoon(time))
            {
                return "de la tarde";
            }

            return "de la noche";
        }

        /// <summary>
        /// Determines if the given time is considered early morning.
        /// </summary>
        /// <param name="time">The time to evaluate.</param>
        /// <returns><c>true</c> if the time is early morning; otherwise, <c>false</c>.</returns>
        static bool IsEarlyMorning(TimeOnly time) =>
            time.Hour is >= 1 and < MORNING;

        /// <summary>
        /// Determines if the given time is considered morning.
        /// </summary>
        /// <param name="time">The time to evaluate.</param>
        /// <returns><c>true</c> if the time is morning; otherwise, <c>false</c>.</returns>
        static bool IsMorning(TimeOnly time) =>
            time.Hour is >= MORNING and < NOON;

        /// <summary>
        /// Determines if the given time is considered afternoon.
        /// </summary>
        /// <param name="time">The time to evaluate.</param>
        /// <returns><c>true</c> if the time is afternoon; otherwise, <c>false</c>.</returns>
        static bool IsAfternoon(TimeOnly time) =>
            time.Hour is >= NOON and < AFTERNOON;
    }
}

#endif