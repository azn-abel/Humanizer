#if NET6_0_OR_GREATER
namespace Humanizer;

/// <summary>
/// Provides methods to calculate future dates based on a specified number of days, weeks, months, or years.
/// </summary>
public partial class InDate
{
    /// <summary>
    /// Contains methods for calculating dates that are one unit of time in the future.
    /// </summary>
    public static class One
    {
        /// <summary>
        /// Gets the date that is 1 day from now.
        /// </summary>
        public static DateOnly Day
            => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));

        /// <summary>
        /// Gets the date that is 1 day from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 1 day from the provided date.</returns>
        public static DateOnly DayFrom(DateOnly date)
            => date.AddDays(1);

        /// <summary>
        /// Gets the date that is 1 day from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 1 day from the provided date.</returns>
        public static DateOnly DayFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddDays(1));

        /// <summary>
        /// Gets the date that is 1 week from now.
        /// </summary>
        public static DateOnly Week
            => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7));

        /// <summary>
        /// Gets the date that is 1 week from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 1 week from the provided date.</returns>
        public static DateOnly WeekFrom(DateOnly date)
            => date.AddDays(7);

        /// <summary>
        /// Gets the date that is 1 week from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 1 week from the provided date.</returns>
        public static DateOnly WeekFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddDays(7));

        /// <summary>
        /// Gets the date that is 1 month from now.
        /// </summary>
        public static DateOnly Month
            => DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(1));

        /// <summary>
        /// Gets the date that is 1 month from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 1 month from the provided date.</returns>
        public static DateOnly MonthFrom(DateOnly date)
            => date.AddMonths(1);

        /// <summary>
        /// Gets the date that is 1 month from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 1 month from the provided date.</returns>
        public static DateOnly MonthFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddMonths(1));

        /// <summary>
        /// Gets the date that is 1 year from now.
        /// </summary>
        public static DateOnly Year
            => DateOnly.FromDateTime(DateTime.UtcNow.AddYears(1));

        /// <summary>
        /// Gets the date that is 1 year from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 1 year from the provided date.</returns>
        public static DateOnly YearFrom(DateOnly date)
            => date.AddYears(1);

        /// <summary>
        /// Gets the date that is 1 year from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 1 year from the provided date.</returns>
        public static DateOnly YearFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddYears(1));
    }

    /// <summary>
    /// Contains methods for calculating dates that are two units of time in the future.
    /// </summary>
    public static class Two
    {
        /// <summary>
        /// Gets the date that is 2 days from now.
        /// </summary>
        public static DateOnly Days
            => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2));

        /// <summary>
        /// Gets the date that is 2 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 2 days from the provided date.</returns>
        public static DateOnly DaysFrom(DateOnly date)
            => date.AddDays(2);

        /// <summary>
        /// Gets the date that is 2 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 2 days from the provided date.</returns>
        public static DateOnly DaysFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddDays(2));

        /// <summary>
        /// Gets the date that is 2 weeks from now.
        /// </summary>
        public static DateOnly Weeks
            => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(14));

        /// <summary>
        /// Gets the date that is 2 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 2 weeks from the provided date.</returns>
        public static DateOnly WeeksFrom(DateOnly date)
            => date.AddDays(14);

        /// <summary>
        /// Gets the date that is 2 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 2 weeks from the provided date.</returns>
        public static DateOnly WeeksFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddDays(14));

        /// <summary>
        /// Gets the date that is 2 months from now.
        /// </summary>
        public static DateOnly Months
            => DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(2));

        /// <summary>
        /// Gets the date that is 2 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 2 months from the provided date.</returns>
        public static DateOnly MonthsFrom(DateOnly date)
            => date.AddMonths(2);

        /// <summary>
        /// Gets the date that is 2 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 2 months from the provided date.</returns>
        public static DateOnly MonthsFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddMonths(2));

        /// <summary>
        /// Gets the date that is 2 years from now.
        /// </summary>
        public static DateOnly Years
            => DateOnly.FromDateTime(DateTime.UtcNow.AddYears(2));

        /// <summary>
        /// Gets the date that is 2 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 2 years from the provided date.</returns>
        public static DateOnly YearsFrom(DateOnly date)
            => date.AddYears(2);

        /// <summary>
        /// Gets the date that is 2 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 2 years from the provided date.</returns>
        public static DateOnly YearsFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddYears(2));
    }

    /// <summary>
    /// Contains methods for calculating dates that are three units of time in the future.
    /// </summary>
    public static class Three
    {
        /// <summary>
        /// Gets the date that is 3 days from now.
        /// </summary>
        public static DateOnly Days
            => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3));

        /// <summary>
        /// Gets the date that is 3 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 3 days from the provided date.</returns>
        public static DateOnly DaysFrom(DateOnly date)
            => date.AddDays(3);

        /// <summary>
        /// Gets the date that is 3 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 3 days from the provided date.</returns>
        public static DateOnly DaysFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddDays(3));

        /// <summary>
        /// Gets the date that is 3 weeks from now.
        /// </summary>
        public static DateOnly Weeks
            => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(21));

        /// <summary>
        /// Gets the date that is 3 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 3 weeks from the provided date.</returns>
        public static DateOnly WeeksFrom(DateOnly date)
            => date.AddDays(21);

        /// <summary>
        /// Gets the date that is 3 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 3 weeks from the provided date.</returns>
        public static DateOnly WeeksFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddDays(21));

        /// <summary>
        /// Gets the date that is 3 months from now.
        /// </summary>
        public static DateOnly Months
            => DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(3));

        /// <summary>
        /// Gets the date that is 3 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 3 months from the provided date.</returns>
        public static DateOnly MonthsFrom(DateOnly date)
            => date.AddMonths(3);

        /// <summary>
        /// Gets the date that is 3 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 3 months from the provided date.</returns>
        public static DateOnly MonthsFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddMonths(3));

        /// <summary>
        /// Gets the date that is 3 years from now.
        /// </summary>
        public static DateOnly Years
            => DateOnly.FromDateTime(DateTime.UtcNow.AddYears(3));

        /// <summary>
        /// Gets the date that is 3 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 3 years from the provided date.</returns>
        public static DateOnly YearsFrom(DateOnly date)
            => date.AddYears(3);

        /// <summary>
        /// Gets the date that is 3 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 3 years from the provided date.</returns>
        public static DateOnly YearsFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddYears(3));
    }

    /// <summary>
    /// Contains methods for calculating dates that are four units of time in the future.
    /// </summary>
    public static class Four
    {
        /// <summary>
        /// Gets the date that is 4 days from now.
        /// </summary>
        public static DateOnly Days
            => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(4));

        /// <summary>
        /// Gets the date that is 4 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 4 days from the provided date.</returns>
        public static DateOnly DaysFrom(DateOnly date)
            => date.AddDays(4);

        /// <summary>
        /// Gets the date that is 4 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 4 days from the provided date.</returns>
        public static DateOnly DaysFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddDays(4));

        /// <summary>
        /// Gets the date that is 4 weeks from now.
        /// </summary>
        public static DateOnly Weeks
            => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(28));

        /// <summary>
        /// Gets the date that is 4 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 4 weeks from the provided date.</returns>
        public static DateOnly WeeksFrom(DateOnly date)
            => date.AddDays(28);

        /// <summary>
        /// Gets the date that is 4 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 4 weeks from the provided date.</returns>
        public static DateOnly WeeksFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddDays(28));

        /// <summary>
        /// Gets the date that is 4 months from now.
        /// </summary>
        public static DateOnly Months
            => DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(4));

        /// <summary>
        /// Gets the date that is 4 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 4 months from the provided date.</returns>
        public static DateOnly MonthsFrom(DateOnly date)
            => date.AddMonths(4);

        /// <summary>
        /// Gets the date that is 4 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 4 months from the provided date.</returns>
        public static DateOnly MonthsFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddMonths(4));

        /// <summary>
        /// Gets the date that is 4 years from now.
        /// </summary>
        public static DateOnly Years
            => DateOnly.FromDateTime(DateTime.UtcNow.AddYears(4));

        /// <summary>
        /// Gets the date that is 4 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 4 years from the provided date.</returns>
        public static DateOnly YearsFrom(DateOnly date)
            => date.AddYears(4);

        /// <summary>
        /// Gets the date that is 4 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 4 years from the provided date.</returns>
        public static DateOnly YearsFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddYears(4));
    }

    /// <summary>
    /// Contains methods for calculating dates that are five units of time in the future.
    /// </summary>
    public static class Five
    {
        /// <summary>
        /// Gets the date that is 5 days from now.
        /// </summary>
        public static DateOnly Days
            => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5));

        /// <summary>
        /// Gets the date that is 5 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 5 days from the provided date.</returns>
        public static DateOnly DaysFrom(DateOnly date)
            => date.AddDays(5);

        /// <summary>
        /// Gets the date that is 5 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 5 days from the provided date.</returns>
        public static DateOnly DaysFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddDays(5));

        /// <summary>
        /// Gets the date that is 5 weeks from now.
        /// </summary>
        public static DateOnly Weeks
            => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(35));

        /// <summary>
        /// Gets the date that is 5 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 5 weeks from the provided date.</returns>
        public static DateOnly WeeksFrom(DateOnly date)
            => date.AddDays(35);

        /// <summary>
        /// Gets the date that is 5 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 5 weeks from the provided date.</returns>
        public static DateOnly WeeksFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddDays(35));

        /// <summary>
        /// Gets the date that is 5 months from now.
        /// </summary>
        public static DateOnly Months
            => DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(5));

        /// <summary>
        /// Gets the date that is 5 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 5 months from the provided date.</returns>
        public static DateOnly MonthsFrom(DateOnly date)
            => date.AddMonths(5);

        /// <summary>
        /// Gets the date that is 5 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 5 months from the provided date.</returns>
        public static DateOnly MonthsFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddMonths(5));

        /// <summary>
        /// Gets the date that is 5 years from now.
        /// </summary>
        public static DateOnly Years
            => DateOnly.FromDateTime(DateTime.UtcNow.AddYears(5));

        /// <summary>
        /// Gets the date that is 5 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 5 years from the provided date.</returns>
        public static DateOnly YearsFrom(DateOnly date)
            => date.AddYears(5);

        /// <summary>
        /// Gets the date that is 5 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 5 years from the provided date.</returns>
        public static DateOnly YearsFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddYears(5));
    }

    /// <summary>
    /// Contains methods for calculating dates that are six units of time in the future.
    /// </summary>
    public static class Six
    {
        /// <summary>
        /// Gets the date that is 6 days from now.
        /// </summary>
        public static DateOnly Days
            => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(6));

        /// <summary>
        /// Gets the date that is 6 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 6 days from the provided date.</returns>
        public static DateOnly DaysFrom(DateOnly date)
            => date.AddDays(6);

        /// <summary>
        /// Gets the date that is 6 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 6 days from the provided date.</returns>
        public static DateOnly DaysFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddDays(6));

        /// <summary>
        /// Gets the date that is 6 weeks from now.
        /// </summary>
        public static DateOnly Weeks
            => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(42));

        /// <summary>
        /// Gets the date that is 6 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 6 weeks from the provided date.</returns>
        public static DateOnly WeeksFrom(DateOnly date)
            => date.AddDays(42);

        /// <summary>
        /// Gets the date that is 6 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 6 weeks from the provided date.</returns>
        public static DateOnly WeeksFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddDays(42));

        /// <summary>
        /// Gets the date that is 6 months from now.
        /// </summary>
        public static DateOnly Months
            => DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(6));

        /// <summary>
        /// Gets the date that is 6 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 6 months from the provided date.</returns>
        public static DateOnly MonthsFrom(DateOnly date)
            => date.AddMonths(6);

        /// <summary>
        /// Gets the date that is 6 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 6 months from the provided date.</returns>
        public static DateOnly MonthsFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddMonths(6));

        /// <summary>
        /// Gets the date that is 6 years from now.
        /// </summary>
        public static DateOnly Years
            => DateOnly.FromDateTime(DateTime.UtcNow.AddYears(6));

        /// <summary>
        /// Gets the date that is 6 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 6 years from the provided date.</returns>
        public static DateOnly YearsFrom(DateOnly date)
            => date.AddYears(6);

        /// <summary>
        /// Gets the date that is 6 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 6 years from the provided date.</returns>
        public static DateOnly YearsFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddYears(6));
    }

    /// <summary>
    /// Contains methods for calculating dates that are seven units of time in the future.
    /// </summary>
    public static class Seven
    {
        /// <summary>
        /// Gets the date that is 7 days from now.
        /// </summary>
        public static DateOnly Days
            => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7));

        /// <summary>
        /// Gets the date that is 7 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 7 days from the provided date.</returns>
        public static DateOnly DaysFrom(DateOnly date)
            => date.AddDays(7);

        /// <summary>
        /// Gets the date that is 7 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 7 days from the provided date.</returns>
        public static DateOnly DaysFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddDays(7));

        /// <summary>
        /// Gets the date that is 7 weeks from now.
        /// </summary>
        public static DateOnly Weeks
            => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(49));

        /// <summary>
        /// Gets the date that is 7 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 7 weeks from the provided date.</returns>
        public static DateOnly WeeksFrom(DateOnly date)
            => date.AddDays(49);

        /// <summary>
        /// Gets the date that is 7 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 7 weeks from the provided date.</returns>
        public static DateOnly WeeksFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddDays(49));

        /// <summary>
        /// Gets the date that is 7 months from now.
        /// </summary>
        public static DateOnly Months
            => DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(7));

        /// <summary>
        /// Gets the date that is 7 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 7 months from the provided date.</returns>
        public static DateOnly MonthsFrom(DateOnly date)
            => date.AddMonths(7);

        /// <summary>
        /// Gets the date that is 7 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 7 months from the provided date.</returns>
        public static DateOnly MonthsFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddMonths(7));

        /// <summary>
        /// Gets the date that is 7 years from now.
        /// </summary>
        public static DateOnly Years
            => DateOnly.FromDateTime(DateTime.UtcNow.AddYears(7));

        /// <summary>
        /// Gets the date that is 7 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 7 years from the provided date.</returns>
        public static DateOnly YearsFrom(DateOnly date)
            => date.AddYears(7);

        /// <summary>
        /// Gets the date that is 7 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 7 years from the provided date.</returns>
        public static DateOnly YearsFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddYears(7));
    }

    /// <summary>
    /// Contains methods for calculating dates that are eight units of time in the future.
    /// </summary>
    public static class Eight
    {
        /// <summary>
        /// Gets the date that is 8 days from now.
        /// </summary>
        public static DateOnly Days
            => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(8));

        /// <summary>
        /// Gets the date that is 8 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 8 days from the provided date.</returns>
        public static DateOnly DaysFrom(DateOnly date)
            => date.AddDays(8);

        /// <summary>
        /// Gets the date that is 8 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 8 days from the provided date.</returns>
        public static DateOnly DaysFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddDays(8));

        /// <summary>
        /// Gets the date that is 8 weeks from now.
        /// </summary>
        public static DateOnly Weeks
            => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(56));

        /// <summary>
        /// Gets the date that is 8 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 8 weeks from the provided date.</returns>
        public static DateOnly WeeksFrom(DateOnly date)
            => date.AddDays(56);

        /// <summary>
        /// Gets the date that is 8 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 8 weeks from the provided date.</returns>
        public static DateOnly WeeksFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddDays(56));

        /// <summary>
        /// Gets the date that is 8 months from now.
        /// </summary>
        public static DateOnly Months
            => DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(8));

        /// <summary>
        /// Gets the date that is 8 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 8 months from the provided date.</returns>
        public static DateOnly MonthsFrom(DateOnly date)
            => date.AddMonths(8);

        /// <summary>
        /// Gets the date that is 8 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 8 months from the provided date.</returns>
        public static DateOnly MonthsFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddMonths(8));

        /// <summary>
        /// Gets the date that is 8 years from now.
        /// </summary>
        public static DateOnly Years
            => DateOnly.FromDateTime(DateTime.UtcNow.AddYears(8));

        /// <summary>
        /// Gets the date that is 8 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 8 years from the provided date.</returns>
        public static DateOnly YearsFrom(DateOnly date)
            => date.AddYears(8);

        /// <summary>
        /// Gets the date that is 8 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 8 years from the provided date.</returns>
        public static DateOnly YearsFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddYears(8));
    }

    /// <summary>
    /// Contains methods for calculating dates that are nine units of time in the future.
    /// </summary>
    public static class Nine
    {
        /// <summary>
        /// Gets the date that is 9 days from now.
        /// </summary>
        public static DateOnly Days
            => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(9));

        /// <summary>
        /// Gets the date that is 9 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 9 days from the provided date.</returns>
        public static DateOnly DaysFrom(DateOnly date)
            => date.AddDays(9);

        /// <summary>
        /// Gets the date that is 9 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 9 days from the provided date.</returns>
        public static DateOnly DaysFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddDays(9));

        /// <summary>
        /// Gets the date that is 9 weeks from now.
        /// </summary>
        public static DateOnly Weeks
            => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(63));

        /// <summary>
        /// Gets the date that is 9 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 9 weeks from the provided date.</returns>
        public static DateOnly WeeksFrom(DateOnly date)
            => date.AddDays(63);

        /// <summary>
        /// Gets the date that is 9 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 9 weeks from the provided date.</returns>
        public static DateOnly WeeksFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddDays(63));

        /// <summary>
        /// Gets the date that is 9 months from now.
        /// </summary>
        public static DateOnly Months
            => DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(9));

        /// <summary>
        /// Gets the date that is 9 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 9 months from the provided date.</returns>
        public static DateOnly MonthsFrom(DateOnly date)
            => date.AddMonths(9);

        /// <summary>
        /// Gets the date that is 9 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 9 months from the provided date.</returns>
        public static DateOnly MonthsFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddMonths(9));

        /// <summary>
        /// Gets the date that is 9 years from now.
        /// </summary>
        public static DateOnly Years
            => DateOnly.FromDateTime(DateTime.UtcNow.AddYears(9));

        /// <summary>
        /// Gets the date that is 9 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 9 years from the provided date.</returns>
        public static DateOnly YearsFrom(DateOnly date)
            => date.AddYears(9);

        /// <summary>
        /// Gets the date that is 9 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 9 years from the provided date.</returns>
        public static DateOnly YearsFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddYears(9));
    }

    /// <summary>
    /// Contains methods for calculating dates that are ten units of time in the future.
    /// </summary>
    public static class Ten
    {
        /// <summary>
        /// Gets the date that is 10 days from now.
        /// </summary>
        public static DateOnly Days
            => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10));

        /// <summary>
        /// Gets the date that is 10 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 10 days from the provided date.</returns>
        public static DateOnly DaysFrom(DateOnly date)
            => date.AddDays(10);

        /// <summary>
        /// Gets the date that is 10 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 10 days from the provided date.</returns>
        public static DateOnly DaysFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddDays(10));

        /// <summary>
        /// Gets the date that is 10 weeks from now.
        /// </summary>
        public static DateOnly Weeks
            => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(70));

        /// <summary>
        /// Gets the date that is 10 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 10 weeks from the provided date.</returns>
        public static DateOnly WeeksFrom(DateOnly date)
            => date.AddDays(70);

        /// <summary>
        /// Gets the date that is 10 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 10 weeks from the provided date.</returns>
        public static DateOnly WeeksFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddDays(70));

        /// <summary>
        /// Gets the date that is 10 months from now.
        /// </summary>
        public static DateOnly Months
            => DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(10));

        /// <summary>
        /// Gets the date that is 10 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 10 months from the provided date.</returns>
        public static DateOnly MonthsFrom(DateOnly date)
            => date.AddMonths(10);

        /// <summary>
        /// Gets the date that is 10 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 10 months from the provided date.</returns>
        public static DateOnly MonthsFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddMonths(10));

        /// <summary>
        /// Gets the date that is 10 years from now.
        /// </summary>
        public static DateOnly Years
            => DateOnly.FromDateTime(DateTime.UtcNow.AddYears(10));

        /// <summary>
        /// Gets the date that is 10 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 10 years from the provided date.</returns>
        public static DateOnly YearsFrom(DateOnly date)
            => date.AddYears(10);

        /// <summary>
        /// Gets the date that is 10 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date that is 10 years from the provided date.</returns>
        public static DateOnly YearsFrom(DateTime date)
            => DateOnly.FromDateTime(date.AddYears(10));
    }

}
#endif