#if NET6_0_OR_GREATER

namespace Humanizer;

/// <summary>
/// The interface used to localise the ToClockNotation method.
/// </summary>
public interface ITimeOnlyToClockNotationConverter
{
    /// <summary>
    /// Converts the specified time to Clock Notation.
    /// </summary>
    /// <param name="time">The time to convert.</param>
    /// <param name="roundToNearestFive">The rounding option for the conversion.</param>
    /// <returns>A string representing the time in Clock Notation.</returns>
    string Convert(TimeOnly time, ClockNotationRounding roundToNearestFive);
}

#endif