#if NET6_0_OR_GREATER
namespace Humanizer;

/// <summary>
/// Provides functionality to work with dates in a fluent manner.
/// </summary>
public partial class InDate
{
    /// <summary>
    /// Returns the first of January of the provided year.
    /// </summary>
    /// <param name="year">The year for which the first of January is to be returned.</param>
    /// <returns>A <see cref="DateOnly"/> representing the first of January of the specified year.</returns>
    public static DateOnly TheYear(int year) =>
        new(year, 1, 1);
}
#endif