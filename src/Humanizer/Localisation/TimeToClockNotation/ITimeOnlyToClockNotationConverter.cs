#if NET6_0_OR_GREATER

namespace Humanizer;

/// <summary>
/// The interface used to localise the ToClockNotation method.
/// </summary>
public interface ITimeOnlyToClockNotationConverter
{
    /// <summary>
    /// Converts the time to Clock Notation.
    /// </summary>
    /// <param name="time">The time to be converted.</param>
    /// <param name="roundToNearestFive">The rounding option for the clock notation.</param>
    /// <returns>A string representing the time in clock notation.</returns>
    string Convert(TimeOnly time, ClockNotationRounding roundToNearestFive);
}

#endif