namespace Humanizer;

/// <summary>
/// <see cref="DateTime"/> extensions related to spatial or temporal relations.
/// </summary>
public static class PrepositionsExtensions
{
    /// <summary>
    /// Returns a new <see cref="DateTime"/> with the specified hour and, optionally
    /// provided minutes, seconds, and milliseconds.
    /// </summary>
    /// <param name="date">The original date to modify.</param>
    /// <param name="hour">The hour to set in the new DateTime.</param>
    /// <param name="min">The minutes to set in the new DateTime (default is 0).</param>
    /// <param name="second">The seconds to set in the new DateTime (default is 0).</param>
    /// <param name="millisecond">The milliseconds to set in the new DateTime (default is 0).</param>
    /// <returns>A new <see cref="DateTime"/> instance with the specified time.</returns>
    public static DateTime At(this DateTime date, int hour, int min = 0, int second = 0, int millisecond = 0) =>
        new(date.Year, date.Month, date.Day, hour, min, second, millisecond);

    /// <summary>
    /// Returns a new instance of <see cref="DateTime"/> based on the provided date where the time is set to midnight.
    /// </summary>
    /// <param name="date">The original date to modify.</param>
    /// <returns>A new <see cref="DateTime"/> instance set to midnight.</returns>
    public static DateTime AtMidnight(this DateTime date) =>
        date.At(0);

    /// <summary>
    /// Returns a new instance of <see cref="DateTime"/> based on the provided date where the time is set to noon.
    /// </summary>
    /// <param name="date">The original date to modify.</param>
    /// <returns>A new <see cref="DateTime"/> instance set to noon.</returns>
    public static DateTime AtNoon(this DateTime date) =>
        date.At(12);

    /// <summary>
    /// Returns a new instance of <see cref="DateTime"/> based on the provided date where the year is set to the provided year.
    /// </summary>
    /// <param name="date">The original date to modify.</param>
    /// <param name="year">The year to set in the new DateTime.</param>
    /// <returns>A new <see cref="DateTime"/> instance with the specified year.</returns>
    public static DateTime In(this DateTime date, int year) =>
        new(year, date.Month, date.Day, date.Hour, date.Minute, date.Second, date.Millisecond);
}