#if NET6_0_OR_GREATER

namespace Humanizer;

/// <summary>
/// Converts a <see cref="TimeOnly"/> instance to a clock notation string in Portuguese.
/// </summary>
class PortugueseTimeOnlyToClockNotationConverter : ITimeOnlyToClockNotationConverter
{
    /// <summary>
    /// Converts the specified <see cref="TimeOnly"/> to a clock notation string.
    /// </summary>
    /// <param name="time">The time to convert.</param>
    /// <param name="roundToNearestFive">Specifies whether to round the minutes to the nearest five.</param>
    /// <returns>A string representing the time in clock notation in Portuguese.</returns>
    /// <remarks>
    /// The conversion handles special cases for midnight and noon, and rounds minutes based on the specified parameter.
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
            00 => $"{normalizedHour.ToWords(GrammaticalGender.Feminine)} horas",
            15 => $"{normalizedHour.ToWords(GrammaticalGender.Feminine)} e um quarto",
            30 => $"{normalizedHour.ToWords(GrammaticalGender.Feminine)} e meia",
            40 => $"{(normalizedHour + 1).ToWords(GrammaticalGender.Feminine)} menos vinte",
            45 => $"{(normalizedHour + 1).ToWords(GrammaticalGender.Feminine)} menos um quarto",
            50 => $"{(normalizedHour + 1).ToWords(GrammaticalGender.Feminine)} menos dez",
            55 => $"{(normalizedHour + 1).ToWords(GrammaticalGender.Feminine)} menos cinco",
            60 => $"{(normalizedHour + 1).ToWords(GrammaticalGender.Feminine)} horas",
            _ => $"{normalizedHour.ToWords(GrammaticalGender.Feminine)} e {normalizedMinutes.ToWords()}"
        };
    }
}

#endif