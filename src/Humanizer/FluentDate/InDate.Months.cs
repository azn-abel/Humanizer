#if NET6_0_OR_GREATER
namespace Humanizer;

/// <summary>
/// Provides static properties and methods to retrieve the first day of each month for a given year or the current year.
/// </summary>
public partial class InDate
{
    /// <summary>
    /// Returns 1st of January of the current year.
    /// </summary>
    /// <returns>A <see cref="DateOnly"/> representing January 1st of the current year.</returns>
    public static DateOnly January
        => new(DateTime.UtcNow.Year, 1, 1);

    /// <summary>
    /// Returns 1st of January of the year passed in.
    /// </summary>
    /// <param name="year">The year for which January 1st is to be returned.</param>
    /// <returns>A <see cref="DateOnly"/> representing January 1st of the specified year.</returns>
    public static DateOnly JanuaryOf(int year)
        => new(year, 1, 1);

    /// <summary>
    /// Returns 1st of February of the current year.
    /// </summary>
    /// <returns>A <see cref="DateOnly"/> representing February 1st of the current year.</returns>
    public static DateOnly February
        => new(DateTime.UtcNow.Year, 2, 1);

    /// <summary>
    /// Returns 1st of February of the year passed in.
    /// </summary>
    /// <param name="year">The year for which February 1st is to be returned.</param>
    /// <returns>A <see cref="DateOnly"/> representing February 1st of the specified year.</returns>
    public static DateOnly FebruaryOf(int year)
        => new(year, 2, 1);

    /// <summary>
    /// Returns 1st of March of the current year.
    /// </summary>
    /// <returns>A <see cref="DateOnly"/> representing March 1st of the current year.</returns>
    public static DateOnly March
        => new(DateTime.UtcNow.Year, 3, 1);

    /// <summary>
    /// Returns 1st of March of the year passed in.
    /// </summary>
    /// <param name="year">The year for which March 1st is to be returned.</param>
    /// <returns>A <see cref="DateOnly"/> representing March 1st of the specified year.</returns>
    public static DateOnly MarchOf(int year)
        => new(year, 3, 1);

    /// <summary>
    /// Returns 1st of April of the current year.
    /// </summary>
    /// <returns>A <see cref="DateOnly"/> representing April 1st of the current year.</returns>
    public static DateOnly April
        => new(DateTime.UtcNow.Year, 4, 1);

    /// <summary>
    /// Returns 1st of April of the year passed in.
    /// </summary>
    /// <param name="year">The year for which April 1st is to be returned.</param>
    /// <returns>A <see cref="DateOnly"/> representing April 1st of the specified year.</returns>
    public static DateOnly AprilOf(int year)
        => new(year, 4, 1);

    /// <summary>
    /// Returns 1st of May of the current year.
    /// </summary>
    /// <returns>A <see cref="DateOnly"/> representing May 1st of the current year.</returns>
    public static DateOnly May
        => new(DateTime.UtcNow.Year, 5, 1);

    /// <summary>
    /// Returns 1st of May of the year passed in.
    /// </summary>
    /// <param name="year">The year for which May 1st is to be returned.</param>
    /// <returns>A <see cref="DateOnly"/> representing May 1st of the specified year.</returns>
    public static DateOnly MayOf(int year)
        => new(year, 5, 1);

    /// <summary>
    /// Returns 1st of June of the current year.
    /// </summary>
    /// <returns>A <see cref="DateOnly"/> representing June 1st of the current year.</returns>
    public static DateOnly June
        => new(DateTime.UtcNow.Year, 6, 1);

    /// <summary>
    /// Returns 1st of June of the year passed in.
    /// </summary>
    /// <param name="year">The year for which June 1st is to be returned.</param>
    /// <returns>A <see cref="DateOnly"/> representing June 1st of the specified year.</returns>
    public static DateOnly JuneOf(int year)
        => new(year, 6, 1);

    /// <summary>
    /// Returns 1st of July of the current year.
    /// </summary>
    /// <returns>A <see cref="DateOnly"/> representing July 1st of the current year.</returns>
    public static DateOnly July
        => new(DateTime.UtcNow.Year, 7, 1);

    /// <summary>
    /// Returns 1st of July of the year passed in.
    /// </summary>
    /// <param name="year">The year for which July 1st is to be returned.</param>
    /// <returns>A <see cref="DateOnly"/> representing July 1st of the specified year.</returns>
    public static DateOnly JulyOf(int year)
        => new(year, 7, 1);

    /// <summary>
    /// Returns 1st of August of the current year.
    /// </summary>
    /// <returns>A <see cref="DateOnly"/> representing August 1st of the current year.</returns>
    public static DateOnly August
        => new(DateTime.UtcNow.Year, 8, 1);

    /// <summary>
    /// Returns 1st of August of the year passed in.
    /// </summary>
    /// <param name="year">The year for which August 1st is to be returned.</param>
    /// <returns>A <see cref="DateOnly"/> representing August 1st of the specified year.</returns>
    public static DateOnly AugustOf(int year)
        => new(year, 8, 1);

    /// <summary>
    /// Returns 1st of September of the current year.
    /// </summary>
    /// <returns>A <see cref="DateOnly"/> representing September 1st of the current year.</returns>
    public static DateOnly September
        => new(DateTime.UtcNow.Year, 9, 1);

    /// <summary>
    /// Returns 1st of September of the year passed in.
    /// </summary>
    /// <param name="year">The year for which September 1st is to be returned.</param>
    /// <returns>A <see cref="DateOnly"/> representing September 1st of the specified year.</returns>
    public static DateOnly SeptemberOf(int year)
        => new(year, 9, 1);

    /// <summary>
    /// Returns 1st of October of the current year.
    /// </summary>
    /// <returns>A <see cref="DateOnly"/> representing October 1st of the current year.</returns>
    public static DateOnly October
        => new(DateTime.UtcNow.Year, 10, 1);

    /// <summary>
    /// Returns 1st of October of the year passed in.
    /// </summary>
    /// <param name="year">The year for which October 1st is to be returned.</param>
    /// <returns>A <see cref="DateOnly"/> representing October 1st of the specified year.</returns>
    public static DateOnly OctoberOf(int year)
        => new(year, 10, 1);

    /// <summary>
    /// Returns 1st of November of the current year.
    /// </summary>
    /// <returns>A <see cref="DateOnly"/> representing November 1st of the current year.</returns>
    public static DateOnly November
        => new(DateTime.UtcNow.Year, 11, 1);

    /// <summary>
    /// Returns 1st of November of the year passed in.
    /// </summary>
    /// <param name="year">The year for which November 1st is to be returned.</param>
    /// <returns>A <see cref="DateOnly"/> representing November 1st of the specified year.</returns>
    public static DateOnly NovemberOf(int year)
        => new(year, 11, 1);

    /// <summary>
    /// Returns 1st of December of the current year.
    /// </summary>
    /// <returns>A <see cref="DateOnly"/> representing December 1st of the current year.</returns>
    public static DateOnly December
        => new(DateTime.UtcNow.Year, 12, 1);

    /// <summary>
    /// Returns 1st of December of the year passed in.
    /// </summary>
    /// <param name="year">The year for which December 1st is to be returned.</param>
    /// <returns>A <see cref="DateOnly"/> representing December 1st of the specified year.</returns>
    public static DateOnly DecemberOf(int year)
        => new(year, 12, 1);
}
#endif