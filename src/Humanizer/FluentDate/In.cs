namespace Humanizer;

/// <summary>
/// Provides methods for working with dates in a fluent manner.
/// </summary>
public partial class In
{
    /// <summary>
    /// Returns the first of January of the provided year.
    /// </summary>
    /// <param name="year">The year for which the first of January is to be returned.</param>
    /// <returns>A <see cref="DateTime"/> representing the first of January of the specified year.</returns>
    public static DateTime TheYear(int year) =>
        new(year, 1, 1);
}