#if NET6_0_OR_GREATER

namespace Humanizer;

/// <summary>
/// Converts a <see cref="TimeOnly"/> to a clock notation string in Catalan.
/// </summary>
class CaTimeOnlyToClockNotationConverter : ITimeOnlyToClockNotationConverter
{
    /// <summary>
    /// The hour representing the start of the morning period.
    /// </summary>
    const int MORNING = 6;

    /// <summary>
    /// The hour representing noon.
    /// </summary>
    const int NOON = 12;

    /// <summary>
    /// The hour representing the start of the afternoon period.
    /// </summary>
    const int AFTERNOON = 21;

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
                return "mitjanit";

            case { Hour: 12, Minute: 0 }:
                return "migdia";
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
            15 => $"{article} {hour} i quart {dayPeriod}",
            30 => $"{article} {hour} i mitja {dayPeriod}",
            35 => $"{articleNextHour} {nextHour} menys vint-i-cinc {dayPeriodNextHour}",
            40 => $"{articleNextHour} {nextHour} menys vint {dayPeriodNextHour}",
            45 => $"{articleNextHour} {nextHour} menys quart {dayPeriodNextHour}",
            50 => $"{articleNextHour} {nextHour} menys deu {dayPeriodNextHour}",
            55 => $"{articleNextHour} {nextHour} menys cinc {dayPeriodNextHour}",
            60 => $"{articleNextHour} {nextHour} {dayPeriodNextHour}",
            _ => $"{article} {hour} i {normalizedMinutes.ToWords()} {dayPeriod}"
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
    /// Gets the article for the specified time.
    /// </summary>
    /// <param name="time">The time to get the article for.</param>
    /// <returns>The article as a string.</returns>
    static string GetArticle(TimeOnly time) =>
        time.Hour is 1 or 13 ? "la" : "les";

    /// <summary>
    /// Gets the day period for the specified time.
    /// </summary>
    /// <param name="time">The time to get the day period for.</param>
    /// <returns>The day period as a string.</returns>
    static string GetDayPeriod(TimeOnly time)
    {
        if (IsEarlyMorning(time))
        {
            return "de la matinada";
        }

        if (IsMorning(time))
        {
            return "del matí";
        }

        if (IsAfternoon(time))
        {
            return "de la tarda";
        }

        return "de la nit";
    }

    /// <summary>
    /// Determines if the specified time is considered early morning.
    /// </summary>
    /// <param name="time">The time to check.</param>
    /// <returns><c>true</c> if the time is early morning; otherwise, <c>false</c>.</returns>
    static bool IsEarlyMorning(TimeOnly time) =>
        time.Hour is >= 1 and < MORNING;

    /// <summary>
    /// Determines if the specified time is considered morning.
    /// </summary>
    /// <param name="time">The time to check.</param>
    /// <returns><c>true</c> if the time is morning; otherwise, <c>false</c>.</returns>
    static bool IsMorning(TimeOnly time) =>
        time.Hour is >= MORNING and < NOON;

    /// <summary>
    /// Determines if the specified time is considered afternoon.
    /// </summary>
    /// <param name="time">The time to check.</param>
    /// <returns><c>true</c> if the time is afternoon; otherwise, <c>false</c>.</returns>
    static bool IsAfternoon(TimeOnly time) =>
        time.Hour is >= NOON and < AFTERNOON;
}

#endif