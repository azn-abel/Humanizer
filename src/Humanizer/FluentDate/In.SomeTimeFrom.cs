namespace Humanizer;

/// <summary>
/// Provides methods to calculate future dates based on a specified time interval.
/// </summary>
public partial class In
{
    /// <summary>
    /// Contains methods for calculating dates one time unit in the future.
    /// </summary>
    public static class One
    {
        /// <summary>
        /// Gets the date and time representing 1 second from now.
        /// </summary>
        public static DateTime Second
            => DateTime.UtcNow.AddSeconds(1);

        /// <summary>
        /// Gets the date and time representing 1 second from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 1 second from the provided date.</returns>
        public static DateTime SecondFrom(DateTime date)
            => date.AddSeconds(1);

        /// <summary>
        /// Gets the date and time representing 1 minute from now.
        /// </summary>
        public static DateTime Minute
            => DateTime.UtcNow.AddMinutes(1);

        /// <summary>
        /// Gets the date and time representing 1 minute from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 1 minute from the provided date.</returns>
        public static DateTime MinuteFrom(DateTime date)
            => date.AddMinutes(1);

        /// <summary>
        /// Gets the date and time representing 1 hour from now.
        /// </summary>
        public static DateTime Hour
            => DateTime.UtcNow.AddHours(1);

        /// <summary>
        /// Gets the date and time representing 1 hour from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 1 hour from the provided date.</returns>
        public static DateTime HourFrom(DateTime date)
            => date.AddHours(1);

        /// <summary>
        /// Gets the date and time representing 1 day from now.
        /// </summary>
        public static DateTime Day
            => DateTime.UtcNow.AddDays(1);

        /// <summary>
        /// Gets the date and time representing 1 day from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 1 day from the provided date.</returns>
        public static DateTime DayFrom(DateTime date)
            => date.AddDays(1);

        /// <summary>
        /// Gets the date and time representing 1 week from now.
        /// </summary>
        public static DateTime Week
            => DateTime.UtcNow.AddDays(7);

        /// <summary>
        /// Gets the date and time representing 1 week from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 1 week from the provided date.</returns>
        public static DateTime WeekFrom(DateTime date)
            => date.AddDays(7);

        /// <summary>
        /// Gets the date and time representing 1 month from now.
        /// </summary>
        public static DateTime Month
            => DateTime.UtcNow.AddMonths(1);

        /// <summary>
        /// Gets the date and time representing 1 month from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 1 month from the provided date.</returns>
        public static DateTime MonthFrom(DateTime date)
            => date.AddMonths(1);

        /// <summary>
        /// Gets the date and time representing 1 year from now.
        /// </summary>
        public static DateTime Year
            => DateTime.UtcNow.AddYears(1);

        /// <summary>
        /// Gets the date and time representing 1 year from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 1 year from the provided date.</returns>
        public static DateTime YearFrom(DateTime date)
            => date.AddYears(1);
    }

    /// <summary>
    /// Contains methods for calculating dates two time units in the future.
    /// </summary>
    public static class Two
    {
        /// <summary>
        /// Gets the date and time representing 2 seconds from now.
        /// </summary>
        public static DateTime Seconds
            => DateTime.UtcNow.AddSeconds(2);

        /// <summary>
        /// Gets the date and time representing 2 seconds from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 2 seconds from the provided date.</returns>
        public static DateTime SecondsFrom(DateTime date)
            => date.AddSeconds(2);

        /// <summary>
        /// Gets the date and time representing 2 minutes from now.
        /// </summary>
        public static DateTime Minutes
            => DateTime.UtcNow.AddMinutes(2);

        /// <summary>
        /// Gets the date and time representing 2 minutes from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 2 minutes from the provided date.</returns>
        public static DateTime MinutesFrom(DateTime date)
            => date.AddMinutes(2);

        /// <summary>
        /// Gets the date and time representing 2 hours from now.
        /// </summary>
        public static DateTime Hours
            => DateTime.UtcNow.AddHours(2);

        /// <summary>
        /// Gets the date and time representing 2 hours from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 2 hours from the provided date.</returns>
        public static DateTime HoursFrom(DateTime date)
            => date.AddHours(2);

        /// <summary>
        /// Gets the date and time representing 2 days from now.
        /// </summary>
        public static DateTime Days
            => DateTime.UtcNow.AddDays(2);

        /// <summary>
        /// Gets the date and time representing 2 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 2 days from the provided date.</returns>
        public static DateTime DaysFrom(DateTime date)
            => date.AddDays(2);

        /// <summary>
        /// Gets the date and time representing 2 weeks from now.
        /// </summary>
        public static DateTime Weeks
            => DateTime.UtcNow.AddDays(14);

        /// <summary>
        /// Gets the date and time representing 2 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 2 weeks from the provided date.</returns>
        public static DateTime WeeksFrom(DateTime date)
            => date.AddDays(14);

        /// <summary>
        /// Gets the date and time representing 2 months from now.
        /// </summary>
        public static DateTime Months
            => DateTime.UtcNow.AddMonths(2);

        /// <summary>
        /// Gets the date and time representing 2 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 2 months from the provided date.</returns>
        public static DateTime MonthsFrom(DateTime date)
            => date.AddMonths(2);

        /// <summary>
        /// Gets the date and time representing 2 years from now.
        /// </summary>
        public static DateTime Years
            => DateTime.UtcNow.AddYears(2);

        /// <summary>
        /// Gets the date and time representing 2 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 2 years from the provided date.</returns>
        public static DateTime YearsFrom(DateTime date)
            => date.AddYears(2);
    }

    /// <summary>
    /// Contains methods for calculating dates three time units in the future.
    /// </summary>
    public static class Three
    {
        /// <summary>
        /// Gets the date and time representing 3 seconds from now.
        /// </summary>
        public static DateTime Seconds
            => DateTime.UtcNow.AddSeconds(3);

        /// <summary>
        /// Gets the date and time representing 3 seconds from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 3 seconds from the provided date.</returns>
        public static DateTime SecondsFrom(DateTime date)
            => date.AddSeconds(3);

        /// <summary>
        /// Gets the date and time representing 3 minutes from now.
        /// </summary>
        public static DateTime Minutes
            => DateTime.UtcNow.AddMinutes(3);

        /// <summary>
        /// Gets the date and time representing 3 minutes from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 3 minutes from the provided date.</returns>
        public static DateTime MinutesFrom(DateTime date)
            => date.AddMinutes(3);

        /// <summary>
        /// Gets the date and time representing 3 hours from now.
        /// </summary>
        public static DateTime Hours
            => DateTime.UtcNow.AddHours(3);

        /// <summary>
        /// Gets the date and time representing 3 hours from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 3 hours from the provided date.</returns>
        public static DateTime HoursFrom(DateTime date)
            => date.AddHours(3);

        /// <summary>
        /// Gets the date and time representing 3 days from now.
        /// </summary>
        public static DateTime Days
            => DateTime.UtcNow.AddDays(3);

        /// <summary>
        /// Gets the date and time representing 3 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 3 days from the provided date.</returns>
        public static DateTime DaysFrom(DateTime date)
            => date.AddDays(3);

        /// <summary>
        /// Gets the date and time representing 3 weeks from now.
        /// </summary>
        public static DateTime Weeks
            => DateTime.UtcNow.AddDays(21);

        /// <summary>
        /// Gets the date and time representing 3 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 3 weeks from the provided date.</returns>
        public static DateTime WeeksFrom(DateTime date)
            => date.AddDays(21);

        /// <summary>
        /// Gets the date and time representing 3 months from now.
        /// </summary>
        public static DateTime Months
            => DateTime.UtcNow.AddMonths(3);

        /// <summary>
        /// Gets the date and time representing 3 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 3 months from the provided date.</returns>
        public static DateTime MonthsFrom(DateTime date)
            => date.AddMonths(3);

        /// <summary>
        /// Gets the date and time representing 3 years from now.
        /// </summary>
        public static DateTime Years
            => DateTime.UtcNow.AddYears(3);

        /// <summary>
        /// Gets the date and time representing 3 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 3 years from the provided date.</returns>
        public static DateTime YearsFrom(DateTime date)
            => date.AddYears(3);
    }

    /// <summary>
    /// Contains methods for calculating dates four time units in the future.
    /// </summary>
    public static class Four
    {
        /// <summary>
        /// Gets the date and time representing 4 seconds from now.
        /// </summary>
        public static DateTime Seconds
            => DateTime.UtcNow.AddSeconds(4);

        /// <summary>
        /// Gets the date and time representing 4 seconds from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 4 seconds from the provided date.</returns>
        public static DateTime SecondsFrom(DateTime date)
            => date.AddSeconds(4);

        /// <summary>
        /// Gets the date and time representing 4 minutes from now.
        /// </summary>
        public static DateTime Minutes
            => DateTime.UtcNow.AddMinutes(4);

        /// <summary>
        /// Gets the date and time representing 4 minutes from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 4 minutes from the provided date.</returns>
        public static DateTime MinutesFrom(DateTime date)
            => date.AddMinutes(4);

        /// <summary>
        /// Gets the date and time representing 4 hours from now.
        /// </summary>
        public static DateTime Hours
            => DateTime.UtcNow.AddHours(4);

        /// <summary>
        /// Gets the date and time representing 4 hours from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 4 hours from the provided date.</returns>
        public static DateTime HoursFrom(DateTime date)
            => date.AddHours(4);

        /// <summary>
        /// Gets the date and time representing 4 days from now.
        /// </summary>
        public static DateTime Days
            => DateTime.UtcNow.AddDays(4);

        /// <summary>
        /// Gets the date and time representing 4 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 4 days from the provided date.</returns>
        public static DateTime DaysFrom(DateTime date)
            => date.AddDays(4);

        /// <summary>
        /// Gets the date and time representing 4 weeks from now.
        /// </summary>
        public static DateTime Weeks
            => DateTime.UtcNow.AddDays(28);

        /// <summary>
        /// Gets the date and time representing 4 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 4 weeks from the provided date.</returns>
        public static DateTime WeeksFrom(DateTime date)
            => date.AddDays(28);

        /// <summary>
        /// Gets the date and time representing 4 months from now.
        /// </summary>
        public static DateTime Months
            => DateTime.UtcNow.AddMonths(4);

        /// <summary>
        /// Gets the date and time representing 4 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 4 months from the provided date.</returns>
        public static DateTime MonthsFrom(DateTime date)
            => date.AddMonths(4);

        /// <summary>
        /// Gets the date and time representing 4 years from now.
        /// </summary>
        public static DateTime Years
            => DateTime.UtcNow.AddYears(4);

        /// <summary>
        /// Gets the date and time representing 4 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 4 years from the provided date.</returns>
        public static DateTime YearsFrom(DateTime date)
            => date.AddYears(4);
    }

    /// <summary>
    /// Contains methods for calculating dates five time units in the future.
    /// </summary>
    public static class Five
    {
        /// <summary>
        /// Gets the date and time representing 5 seconds from now.
        /// </summary>
        public static DateTime Seconds
            => DateTime.UtcNow.AddSeconds(5);

        /// <summary>
        /// Gets the date and time representing 5 seconds from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 5 seconds from the provided date.</returns>
        public static DateTime SecondsFrom(DateTime date)
            => date.AddSeconds(5);

        /// <summary>
        /// Gets the date and time representing 5 minutes from now.
        /// </summary>
        public static DateTime Minutes
            => DateTime.UtcNow.AddMinutes(5);

        /// <summary>
        /// Gets the date and time representing 5 minutes from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 5 minutes from the provided date.</returns>
        public static DateTime MinutesFrom(DateTime date)
            => date.AddMinutes(5);

        /// <summary>
        /// Gets the date and time representing 5 hours from now.
        /// </summary>
        public static DateTime Hours
            => DateTime.UtcNow.AddHours(5);

        /// <summary>
        /// Gets the date and time representing 5 hours from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 5 hours from the provided date.</returns>
        public static DateTime HoursFrom(DateTime date)
            => date.AddHours(5);

        /// <summary>
        /// Gets the date and time representing 5 days from now.
        /// </summary>
        public static DateTime Days
            => DateTime.UtcNow.AddDays(5);

        /// <summary>
        /// Gets the date and time representing 5 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 5 days from the provided date.</returns>
        public static DateTime DaysFrom(DateTime date)
            => date.AddDays(5);

        /// <summary>
        /// Gets the date and time representing 5 weeks from now.
        /// </summary>
        public static DateTime Weeks
            => DateTime.UtcNow.AddDays(35);

        /// <summary>
        /// Gets the date and time representing 5 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 5 weeks from the provided date.</returns>
        public static DateTime WeeksFrom(DateTime date)
            => date.AddDays(35);

        /// <summary>
        /// Gets the date and time representing 5 months from now.
        /// </summary>
        public static DateTime Months
            => DateTime.UtcNow.AddMonths(5);

        /// <summary>
        /// Gets the date and time representing 5 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 5 months from the provided date.</returns>
        public static DateTime MonthsFrom(DateTime date)
            => date.AddMonths(5);

        /// <summary>
        /// Gets the date and time representing 5 years from now.
        /// </summary>
        public static DateTime Years
            => DateTime.UtcNow.AddYears(5);

        /// <summary>
        /// Gets the date and time representing 5 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 5 years from the provided date.</returns>
        public static DateTime YearsFrom(DateTime date)
            => date.AddYears(5);
    }

    /// <summary>
    /// Contains methods for calculating dates six time units in the future.
    /// </summary>
    public static class Six
    {
        /// <summary>
        /// Gets the date and time representing 6 seconds from now.
        /// </summary>
        public static DateTime Seconds
            => DateTime.UtcNow.AddSeconds(6);

        /// <summary>
        /// Gets the date and time representing 6 seconds from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 6 seconds from the provided date.</returns>
        public static DateTime SecondsFrom(DateTime date)
            => date.AddSeconds(6);

        /// <summary>
        /// Gets the date and time representing 6 minutes from now.
        /// </summary>
        public static DateTime Minutes
            => DateTime.UtcNow.AddMinutes(6);

        /// <summary>
        /// Gets the date and time representing 6 minutes from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 6 minutes from the provided date.</returns>
        public static DateTime MinutesFrom(DateTime date)
            => date.AddMinutes(6);

        /// <summary>
        /// Gets the date and time representing 6 hours from now.
        /// </summary>
        public static DateTime Hours
            => DateTime.UtcNow.AddHours(6);

        /// <summary>
        /// Gets the date and time representing 6 hours from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 6 hours from the provided date.</returns>
        public static DateTime HoursFrom(DateTime date)
            => date.AddHours(6);

        /// <summary>
        /// Gets the date and time representing 6 days from now.
        /// </summary>
        public static DateTime Days
            => DateTime.UtcNow.AddDays(6);

        /// <summary>
        /// Gets the date and time representing 6 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 6 days from the provided date.</returns>
        public static DateTime DaysFrom(DateTime date)
            => date.AddDays(6);

        /// <summary>
        /// Gets the date and time representing 6 weeks from now.
        /// </summary>
        public static DateTime Weeks
            => DateTime.UtcNow.AddDays(42);

        /// <summary>
        /// Gets the date and time representing 6 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 6 weeks from the provided date.</returns>
        public static DateTime WeeksFrom(DateTime date)
            => date.AddDays(42);

        /// <summary>
        /// Gets the date and time representing 6 months from now.
        /// </summary>
        public static DateTime Months
            => DateTime.UtcNow.AddMonths(6);

        /// <summary>
        /// Gets the date and time representing 6 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 6 months from the provided date.</returns>
        public static DateTime MonthsFrom(DateTime date)
            => date.AddMonths(6);

        /// <summary>
        /// Gets the date and time representing 6 years from now.
        /// </summary>
        public static DateTime Years
            => DateTime.UtcNow.AddYears(6);

        /// <summary>
        /// Gets the date and time representing 6 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 6 years from the provided date.</returns>
        public static DateTime YearsFrom(DateTime date)
            => date.AddYears(6);
    }

    /// <summary>
    /// Contains methods for calculating dates seven time units in the future.
    /// </summary>
    public static class Seven
    {
        /// <summary>
        /// Gets the date and time representing 7 seconds from now.
        /// </summary>
        public static DateTime Seconds
            => DateTime.UtcNow.AddSeconds(7);

        /// <summary>
        /// Gets the date and time representing 7 seconds from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 7 seconds from the provided date.</returns>
        public static DateTime SecondsFrom(DateTime date)
            => date.AddSeconds(7);

        /// <summary>
        /// Gets the date and time representing 7 minutes from now.
        /// </summary>
        public static DateTime Minutes
            => DateTime.UtcNow.AddMinutes(7);

        /// <summary>
        /// Gets the date and time representing 7 minutes from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 7 minutes from the provided date.</returns>
        public static DateTime MinutesFrom(DateTime date)
            => date.AddMinutes(7);

        /// <summary>
        /// Gets the date and time representing 7 hours from now.
        /// </summary>
        public static DateTime Hours
            => DateTime.UtcNow.AddHours(7);

        /// <summary>
        /// Gets the date and time representing 7 hours from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 7 hours from the provided date.</returns>
        public static DateTime HoursFrom(DateTime date)
            => date.AddHours(7);

        /// <summary>
        /// Gets the date and time representing 7 days from now.
        /// </summary>
        public static DateTime Days
            => DateTime.UtcNow.AddDays(7);

        /// <summary>
        /// Gets the date and time representing 7 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 7 days from the provided date.</returns>
        public static DateTime DaysFrom(DateTime date)
            => date.AddDays(7);

        /// <summary>
        /// Gets the date and time representing 7 weeks from now.
        /// </summary>
        public static DateTime Weeks
            => DateTime.UtcNow.AddDays(49);

        /// <summary>
        /// Gets the date and time representing 7 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 7 weeks from the provided date.</returns>
        public static DateTime WeeksFrom(DateTime date)
            => date.AddDays(49);

        /// <summary>
        /// Gets the date and time representing 7 months from now.
        /// </summary>
        public static DateTime Months
            => DateTime.UtcNow.AddMonths(7);

        /// <summary>
        /// Gets the date and time representing 7 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 7 months from the provided date.</returns>
        public static DateTime MonthsFrom(DateTime date)
            => date.AddMonths(7);

        /// <summary>
        /// Gets the date and time representing 7 years from now.
        /// </summary>
        public static DateTime Years
            => DateTime.UtcNow.AddYears(7);

        /// <summary>
        /// Gets the date and time representing 7 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 7 years from the provided date.</returns>
        public static DateTime YearsFrom(DateTime date)
            => date.AddYears(7);
    }

    /// <summary>
    /// Contains methods for calculating dates eight time units in the future.
    /// </summary>
    public static class Eight
    {
        /// <summary>
        /// Gets the date and time representing 8 seconds from now.
        /// </summary>
        public static DateTime Seconds
            => DateTime.UtcNow.AddSeconds(8);

        /// <summary>
        /// Gets the date and time representing 8 seconds from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 8 seconds from the provided date.</returns>
        public static DateTime SecondsFrom(DateTime date)
            => date.AddSeconds(8);

        /// <summary>
        /// Gets the date and time representing 8 minutes from now.
        /// </summary>
        public static DateTime Minutes
            => DateTime.UtcNow.AddMinutes(8);

        /// <summary>
        /// Gets the date and time representing 8 minutes from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 8 minutes from the provided date.</returns>
        public static DateTime MinutesFrom(DateTime date)
            => date.AddMinutes(8);

        /// <summary>
        /// Gets the date and time representing 8 hours from now.
        /// </summary>
        public static DateTime Hours
            => DateTime.UtcNow.AddHours(8);

        /// <summary>
        /// Gets the date and time representing 8 hours from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 8 hours from the provided date.</returns>
        public static DateTime HoursFrom(DateTime date)
            => date.AddHours(8);

        /// <summary>
        /// Gets the date and time representing 8 days from now.
        /// </summary>
        public static DateTime Days
            => DateTime.UtcNow.AddDays(8);

        /// <summary>
        /// Gets the date and time representing 8 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 8 days from the provided date.</returns>
        public static DateTime DaysFrom(DateTime date)
            => date.AddDays(8);

        /// <summary>
        /// Gets the date and time representing 8 weeks from now.
        /// </summary>
        public static DateTime Weeks
            => DateTime.UtcNow.AddDays(56);

        /// <summary>
        /// Gets the date and time representing 8 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 8 weeks from the provided date.</returns>
        public static DateTime WeeksFrom(DateTime date)
            => date.AddDays(56);

        /// <summary>
        /// Gets the date and time representing 8 months from now.
        /// </summary>
        public static DateTime Months
            => DateTime.UtcNow.AddMonths(8);

        /// <summary>
        /// Gets the date and time representing 8 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 8 months from the provided date.</returns>
        public static DateTime MonthsFrom(DateTime date)
            => date.AddMonths(8);

        /// <summary>
        /// Gets the date and time representing 8 years from now.
        /// </summary>
        public static DateTime Years
            => DateTime.UtcNow.AddYears(8);

        /// <summary>
        /// Gets the date and time representing 8 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 8 years from the provided date.</returns>
        public static DateTime YearsFrom(DateTime date)
            => date.AddYears(8);
    }

    /// <summary>
    /// Contains methods for calculating dates nine time units in the future.
    /// </summary>
    public static class Nine
    {
        /// <summary>
        /// Gets the date and time representing 9 seconds from now.
        /// </summary>
        public static DateTime Seconds
            => DateTime.UtcNow.AddSeconds(9);

        /// <summary>
        /// Gets the date and time representing 9 seconds from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 9 seconds from the provided date.</returns>
        public static DateTime SecondsFrom(DateTime date)
            => date.AddSeconds(9);

        /// <summary>
        /// Gets the date and time representing 9 minutes from now.
        /// </summary>
        public static DateTime Minutes
            => DateTime.UtcNow.AddMinutes(9);

        /// <summary>
        /// Gets the date and time representing 9 minutes from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 9 minutes from the provided date.</returns>
        public static DateTime MinutesFrom(DateTime date)
            => date.AddMinutes(9);

        /// <summary>
        /// Gets the date and time representing 9 hours from now.
        /// </summary>
        public static DateTime Hours
            => DateTime.UtcNow.AddHours(9);

        /// <summary>
        /// Gets the date and time representing 9 hours from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 9 hours from the provided date.</returns>
        public static DateTime HoursFrom(DateTime date)
            => date.AddHours(9);

        /// <summary>
        /// Gets the date and time representing 9 days from now.
        /// </summary>
        public static DateTime Days
            => DateTime.UtcNow.AddDays(9);

        /// <summary>
        /// Gets the date and time representing 9 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 9 days from the provided date.</returns>
        public static DateTime DaysFrom(DateTime date)
            => date.AddDays(9);

        /// <summary>
        /// Gets the date and time representing 9 weeks from now.
        /// </summary>
        public static DateTime Weeks
            => DateTime.UtcNow.AddDays(63);

        /// <summary>
        /// Gets the date and time representing 9 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 9 weeks from the provided date.</returns>
        public static DateTime WeeksFrom(DateTime date)
            => date.AddDays(63);

        /// <summary>
        /// Gets the date and time representing 9 months from now.
        /// </summary>
        public static DateTime Months
            => DateTime.UtcNow.AddMonths(9);

        /// <summary>
        /// Gets the date and time representing 9 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 9 months from the provided date.</returns>
        public static DateTime MonthsFrom(DateTime date)
            => date.AddMonths(9);

        /// <summary>
        /// Gets the date and time representing 9 years from now.
        /// </summary>
        public static DateTime Years
            => DateTime.UtcNow.AddYears(9);

        /// <summary>
        /// Gets the date and time representing 9 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 9 years from the provided date.</returns>
        public static DateTime YearsFrom(DateTime date)
            => date.AddYears(9);
    }

    /// <summary>
    /// Contains methods for calculating dates ten time units in the future.
    /// </summary>
    public static class Ten
    {
        /// <summary>
        /// Gets the date and time representing 10 seconds from now.
        /// </summary>
        public static DateTime Seconds
            => DateTime.UtcNow.AddSeconds(10);

        /// <summary>
        /// Gets the date and time representing 10 seconds from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 10 seconds from the provided date.</returns>
        public static DateTime SecondsFrom(DateTime date)
            => date.AddSeconds(10);

        /// <summary>
        /// Gets the date and time representing 10 minutes from now.
        /// </summary>
        public static DateTime Minutes
            => DateTime.UtcNow.AddMinutes(10);

        /// <summary>
        /// Gets the date and time representing 10 minutes from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 10 minutes from the provided date.</returns>
        public static DateTime MinutesFrom(DateTime date)
            => date.AddMinutes(10);

        /// <summary>
        /// Gets the date and time representing 10 hours from now.
        /// </summary>
        public static DateTime Hours
            => DateTime.UtcNow.AddHours(10);

        /// <summary>
        /// Gets the date and time representing 10 hours from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 10 hours from the provided date.</returns>
        public static DateTime HoursFrom(DateTime date)
            => date.AddHours(10);

        /// <summary>
        /// Gets the date and time representing 10 days from now.
        /// </summary>
        public static DateTime Days
            => DateTime.UtcNow.AddDays(10);

        /// <summary>
        /// Gets the date and time representing 10 days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 10 days from the provided date.</returns>
        public static DateTime DaysFrom(DateTime date)
            => date.AddDays(10);

        /// <summary>
        /// Gets the date and time representing 10 weeks from now.
        /// </summary>
        public static DateTime Weeks
            => DateTime.UtcNow.AddDays(70);

        /// <summary>
        /// Gets the date and time representing 10 weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 10 weeks from the provided date.</returns>
        public static DateTime WeeksFrom(DateTime date)
            => date.AddDays(70);

        /// <summary>
        /// Gets the date and time representing 10 months from now.
        /// </summary>
        public static DateTime Months
            => DateTime.UtcNow.AddMonths(10);

        /// <summary>
        /// Gets the date and time representing 10 months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 10 months from the provided date.</returns>
        public static DateTime MonthsFrom(DateTime date)
            => date.AddMonths(10);

        /// <summary>
        /// Gets the date and time representing 10 years from now.
        /// </summary>
        public static DateTime Years
            => DateTime.UtcNow.AddYears(10);

        /// <summary>
        /// Gets the date and time representing 10 years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate the future date.</param>
        /// <returns>The date and time representing 10 years from the provided date.</returns>
        public static DateTime YearsFrom(DateTime date)
            => date.AddYears(10);
    }

}