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
        /// Gets the date and time representing one second from now.
        /// </summary>
        public static DateTime Second
            => DateTime.UtcNow.AddSeconds(1);

        /// <summary>
        /// Gets the date and time representing one second from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate one second in the future.</param>
        /// <returns>The date and time representing one second from the provided date.</returns>
        public static DateTime SecondFrom(DateTime date)
            => date.AddSeconds(1);

        /// <summary>
        /// Gets the date and time representing one minute from now.
        /// </summary>
        public static DateTime Minute
            => DateTime.UtcNow.AddMinutes(1);

        /// <summary>
        /// Gets the date and time representing one minute from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate one minute in the future.</param>
        /// <returns>The date and time representing one minute from the provided date.</returns>
        public static DateTime MinuteFrom(DateTime date)
            => date.AddMinutes(1);

        /// <summary>
        /// Gets the date and time representing one hour from now.
        /// </summary>
        public static DateTime Hour
            => DateTime.UtcNow.AddHours(1);

        /// <summary>
        /// Gets the date and time representing one hour from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate one hour in the future.</param>
        /// <returns>The date and time representing one hour from the provided date.</returns>
        public static DateTime HourFrom(DateTime date)
            => date.AddHours(1);

        /// <summary>
        /// Gets the date and time representing one day from now.
        /// </summary>
        public static DateTime Day
            => DateTime.UtcNow.AddDays(1);

        /// <summary>
        /// Gets the date and time representing one day from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate one day in the future.</param>
        /// <returns>The date and time representing one day from the provided date.</returns>
        public static DateTime DayFrom(DateTime date)
            => date.AddDays(1);

        /// <summary>
        /// Gets the date and time representing one week from now.
        /// </summary>
        public static DateTime Week
            => DateTime.UtcNow.AddDays(7);

        /// <summary>
        /// Gets the date and time representing one week from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate one week in the future.</param>
        /// <returns>The date and time representing one week from the provided date.</returns>
        public static DateTime WeekFrom(DateTime date)
            => date.AddDays(7);

        /// <summary>
        /// Gets the date and time representing one month from now.
        /// </summary>
        public static DateTime Month
            => DateTime.UtcNow.AddMonths(1);

        /// <summary>
        /// Gets the date and time representing one month from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate one month in the future.</param>
        /// <returns>The date and time representing one month from the provided date.</returns>
        public static DateTime MonthFrom(DateTime date)
            => date.AddMonths(1);

        /// <summary>
        /// Gets the date and time representing one year from now.
        /// </summary>
        public static DateTime Year
            => DateTime.UtcNow.AddYears(1);

        /// <summary>
        /// Gets the date and time representing one year from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate one year in the future.</param>
        /// <returns>The date and time representing one year from the provided date.</returns>
        public static DateTime YearFrom(DateTime date)
            => date.AddYears(1);
    }

    /// <summary>
    /// Contains methods for calculating dates two time units in the future.
    /// </summary>
    public static class Two
    {
        /// <summary>
        /// Gets the date and time representing two seconds from now.
        /// </summary>
        public static DateTime Seconds
            => DateTime.UtcNow.AddSeconds(2);

        /// <summary>
        /// Gets the date and time representing two seconds from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate two seconds in the future.</param>
        /// <returns>The date and time representing two seconds from the provided date.</returns>
        public static DateTime SecondsFrom(DateTime date)
            => date.AddSeconds(2);

        /// <summary>
        /// Gets the date and time representing two minutes from now.
        /// </summary>
        public static DateTime Minutes
            => DateTime.UtcNow.AddMinutes(2);

        /// <summary>
        /// Gets the date and time representing two minutes from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate two minutes in the future.</param>
        /// <returns>The date and time representing two minutes from the provided date.</returns>
        public static DateTime MinutesFrom(DateTime date)
            => date.AddMinutes(2);

        /// <summary>
        /// Gets the date and time representing two hours from now.
        /// </summary>
        public static DateTime Hours
            => DateTime.UtcNow.AddHours(2);

        /// <summary>
        /// Gets the date and time representing two hours from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate two hours in the future.</param>
        /// <returns>The date and time representing two hours from the provided date.</returns>
        public static DateTime HoursFrom(DateTime date)
            => date.AddHours(2);

        /// <summary>
        /// Gets the date and time representing two days from now.
        /// </summary>
        public static DateTime Days
            => DateTime.UtcNow.AddDays(2);

        /// <summary>
        /// Gets the date and time representing two days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate two days in the future.</param>
        /// <returns>The date and time representing two days from the provided date.</returns>
        public static DateTime DaysFrom(DateTime date)
            => date.AddDays(2);

        /// <summary>
        /// Gets the date and time representing two weeks from now.
        /// </summary>
        public static DateTime Weeks
            => DateTime.UtcNow.AddDays(14);

        /// <summary>
        /// Gets the date and time representing two weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate two weeks in the future.</param>
        /// <returns>The date and time representing two weeks from the provided date.</returns>
        public static DateTime WeeksFrom(DateTime date)
            => date.AddDays(14);

        /// <summary>
        /// Gets the date and time representing two months from now.
        /// </summary>
        public static DateTime Months
            => DateTime.UtcNow.AddMonths(2);

        /// <summary>
        /// Gets the date and time representing two months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate two months in the future.</param>
        /// <returns>The date and time representing two months from the provided date.</returns>
        public static DateTime MonthsFrom(DateTime date)
            => date.AddMonths(2);

        /// <summary>
        /// Gets the date and time representing two years from now.
        /// </summary>
        public static DateTime Years
            => DateTime.UtcNow.AddYears(2);

        /// <summary>
        /// Gets the date and time representing two years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate two years in the future.</param>
        /// <returns>The date and time representing two years from the provided date.</returns>
        public static DateTime YearsFrom(DateTime date)
            => date.AddYears(2);
    }

    /// <summary>
    /// Contains methods for calculating dates three time units in the future.
    /// </summary>
    public static class Three
    {
        /// <summary>
        /// Gets the date and time representing three seconds from now.
        /// </summary>
        public static DateTime Seconds
            => DateTime.UtcNow.AddSeconds(3);

        /// <summary>
        /// Gets the date and time representing three seconds from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate three seconds in the future.</param>
        /// <returns>The date and time representing three seconds from the provided date.</returns>
        public static DateTime SecondsFrom(DateTime date)
            => date.AddSeconds(3);

        /// <summary>
        /// Gets the date and time representing three minutes from now.
        /// </summary>
        public static DateTime Minutes
            => DateTime.UtcNow.AddMinutes(3);

        /// <summary>
        /// Gets the date and time representing three minutes from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate three minutes in the future.</param>
        /// <returns>The date and time representing three minutes from the provided date.</returns>
        public static DateTime MinutesFrom(DateTime date)
            => date.AddMinutes(3);

        /// <summary>
        /// Gets the date and time representing three hours from now.
        /// </summary>
        public static DateTime Hours
            => DateTime.UtcNow.AddHours(3);

        /// <summary>
        /// Gets the date and time representing three hours from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate three hours in the future.</param>
        /// <returns>The date and time representing three hours from the provided date.</returns>
        public static DateTime HoursFrom(DateTime date)
            => date.AddHours(3);

        /// <summary>
        /// Gets the date and time representing three days from now.
        /// </summary>
        public static DateTime Days
            => DateTime.UtcNow.AddDays(3);

        /// <summary>
        /// Gets the date and time representing three days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate three days in the future.</param>
        /// <returns>The date and time representing three days from the provided date.</returns>
        public static DateTime DaysFrom(DateTime date)
            => date.AddDays(3);

        /// <summary>
        /// Gets the date and time representing three weeks from now.
        /// </summary>
        public static DateTime Weeks
            => DateTime.UtcNow.AddDays(21);

        /// <summary>
        /// Gets the date and time representing three weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate three weeks in the future.</param>
        /// <returns>The date and time representing three weeks from the provided date.</returns>
        public static DateTime WeeksFrom(DateTime date)
            => date.AddDays(21);

        /// <summary>
        /// Gets the date and time representing three months from now.
        /// </summary>
        public static DateTime Months
            => DateTime.UtcNow.AddMonths(3);

        /// <summary>
        /// Gets the date and time representing three months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate three months in the future.</param>
        /// <returns>The date and time representing three months from the provided date.</returns>
        public static DateTime MonthsFrom(DateTime date)
            => date.AddMonths(3);

        /// <summary>
        /// Gets the date and time representing three years from now.
        /// </summary>
        public static DateTime Years
            => DateTime.UtcNow.AddYears(3);

        /// <summary>
        /// Gets the date and time representing three years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate three years in the future.</param>
        /// <returns>The date and time representing three years from the provided date.</returns>
        public static DateTime YearsFrom(DateTime date)
            => date.AddYears(3);
    }

    /// <summary>
    /// Contains methods for calculating dates four time units in the future.
    /// </summary>
    public static class Four
    {
        /// <summary>
        /// Gets the date and time representing four seconds from now.
        /// </summary>
        public static DateTime Seconds
            => DateTime.UtcNow.AddSeconds(4);

        /// <summary>
        /// Gets the date and time representing four seconds from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate four seconds in the future.</param>
        /// <returns>The date and time representing four seconds from the provided date.</returns>
        public static DateTime SecondsFrom(DateTime date)
            => date.AddSeconds(4);

        /// <summary>
        /// Gets the date and time representing four minutes from now.
        /// </summary>
        public static DateTime Minutes
            => DateTime.UtcNow.AddMinutes(4);

        /// <summary>
        /// Gets the date and time representing four minutes from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate four minutes in the future.</param>
        /// <returns>The date and time representing four minutes from the provided date.</returns>
        public static DateTime MinutesFrom(DateTime date)
            => date.AddMinutes(4);

        /// <summary>
        /// Gets the date and time representing four hours from now.
        /// </summary>
        public static DateTime Hours
            => DateTime.UtcNow.AddHours(4);

        /// <summary>
        /// Gets the date and time representing four hours from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate four hours in the future.</param>
        /// <returns>The date and time representing four hours from the provided date.</returns>
        public static DateTime HoursFrom(DateTime date)
            => date.AddHours(4);

        /// <summary>
        /// Gets the date and time representing four days from now.
        /// </summary>
        public static DateTime Days
            => DateTime.UtcNow.AddDays(4);

        /// <summary>
        /// Gets the date and time representing four days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate four days in the future.</param>
        /// <returns>The date and time representing four days from the provided date.</returns>
        public static DateTime DaysFrom(DateTime date)
            => date.AddDays(4);

        /// <summary>
        /// Gets the date and time representing four weeks from now.
        /// </summary>
        public static DateTime Weeks
            => DateTime.UtcNow.AddDays(28);

        /// <summary>
        /// Gets the date and time representing four weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate four weeks in the future.</param>
        /// <returns>The date and time representing four weeks from the provided date.</returns>
        public static DateTime WeeksFrom(DateTime date)
            => date.AddDays(28);

        /// <summary>
        /// Gets the date and time representing four months from now.
        /// </summary>
        public static DateTime Months
            => DateTime.UtcNow.AddMonths(4);

        /// <summary>
        /// Gets the date and time representing four months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate four months in the future.</param>
        /// <returns>The date and time representing four months from the provided date.</returns>
        public static DateTime MonthsFrom(DateTime date)
            => date.AddMonths(4);

        /// <summary>
        /// Gets the date and time representing four years from now.
        /// </summary>
        public static DateTime Years
            => DateTime.UtcNow.AddYears(4);

        /// <summary>
        /// Gets the date and time representing four years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate four years in the future.</param>
        /// <returns>The date and time representing four years from the provided date.</returns>
        public static DateTime YearsFrom(DateTime date)
            => date.AddYears(4);
    }

    /// <summary>
    /// Contains methods for calculating dates five time units in the future.
    /// </summary>
    public static class Five
    {
        /// <summary>
        /// Gets the date and time representing five seconds from now.
        /// </summary>
        public static DateTime Seconds
            => DateTime.UtcNow.AddSeconds(5);

        /// <summary>
        /// Gets the date and time representing five seconds from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate five seconds in the future.</param>
        /// <returns>The date and time representing five seconds from the provided date.</returns>
        public static DateTime SecondsFrom(DateTime date)
            => date.AddSeconds(5);

        /// <summary>
        /// Gets the date and time representing five minutes from now.
        /// </summary>
        public static DateTime Minutes
            => DateTime.UtcNow.AddMinutes(5);

        /// <summary>
        /// Gets the date and time representing five minutes from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate five minutes in the future.</param>
        /// <returns>The date and time representing five minutes from the provided date.</returns>
        public static DateTime MinutesFrom(DateTime date)
            => date.AddMinutes(5);

        /// <summary>
        /// Gets the date and time representing five hours from now.
        /// </summary>
        public static DateTime Hours
            => DateTime.UtcNow.AddHours(5);

        /// <summary>
        /// Gets the date and time representing five hours from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate five hours in the future.</param>
        /// <returns>The date and time representing five hours from the provided date.</returns>
        public static DateTime HoursFrom(DateTime date)
            => date.AddHours(5);

        /// <summary>
        /// Gets the date and time representing five days from now.
        /// </summary>
        public static DateTime Days
            => DateTime.UtcNow.AddDays(5);

        /// <summary>
        /// Gets the date and time representing five days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate five days in the future.</param>
        /// <returns>The date and time representing five days from the provided date.</returns>
        public static DateTime DaysFrom(DateTime date)
            => date.AddDays(5);

        /// <summary>
        /// Gets the date and time representing five weeks from now.
        /// </summary>
        public static DateTime Weeks
            => DateTime.UtcNow.AddDays(35);

        /// <summary>
        /// Gets the date and time representing five weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate five weeks in the future.</param>
        /// <returns>The date and time representing five weeks from the provided date.</returns>
        public static DateTime WeeksFrom(DateTime date)
            => date.AddDays(35);

        /// <summary>
        /// Gets the date and time representing five months from now.
        /// </summary>
        public static DateTime Months
            => DateTime.UtcNow.AddMonths(5);

        /// <summary>
        /// Gets the date and time representing five months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate five months in the future.</param>
        /// <returns>The date and time representing five months from the provided date.</returns>
        public static DateTime MonthsFrom(DateTime date)
            => date.AddMonths(5);

        /// <summary>
        /// Gets the date and time representing five years from now.
        /// </summary>
        public static DateTime Years
            => DateTime.UtcNow.AddYears(5);

        /// <summary>
        /// Gets the date and time representing five years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate five years in the future.</param>
        /// <returns>The date and time representing five years from the provided date.</returns>
        public static DateTime YearsFrom(DateTime date)
            => date.AddYears(5);
    }

    /// <summary>
    /// Contains methods for calculating dates six time units in the future.
    /// </summary>
    public static class Six
    {
        /// <summary>
        /// Gets the date and time representing six seconds from now.
        /// </summary>
        public static DateTime Seconds
            => DateTime.UtcNow.AddSeconds(6);

        /// <summary>
        /// Gets the date and time representing six seconds from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate six seconds in the future.</param>
        /// <returns>The date and time representing six seconds from the provided date.</returns>
        public static DateTime SecondsFrom(DateTime date)
            => date.AddSeconds(6);

        /// <summary>
        /// Gets the date and time representing six minutes from now.
        /// </summary>
        public static DateTime Minutes
            => DateTime.UtcNow.AddMinutes(6);

        /// <summary>
        /// Gets the date and time representing six minutes from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate six minutes in the future.</param>
        /// <returns>The date and time representing six minutes from the provided date.</returns>
        public static DateTime MinutesFrom(DateTime date)
            => date.AddMinutes(6);

        /// <summary>
        /// Gets the date and time representing six hours from now.
        /// </summary>
        public static DateTime Hours
            => DateTime.UtcNow.AddHours(6);

        /// <summary>
        /// Gets the date and time representing six hours from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate six hours in the future.</param>
        /// <returns>The date and time representing six hours from the provided date.</returns>
        public static DateTime HoursFrom(DateTime date)
            => date.AddHours(6);

        /// <summary>
        /// Gets the date and time representing six days from now.
        /// </summary>
        public static DateTime Days
            => DateTime.UtcNow.AddDays(6);

        /// <summary>
        /// Gets the date and time representing six days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate six days in the future.</param>
        /// <returns>The date and time representing six days from the provided date.</returns>
        public static DateTime DaysFrom(DateTime date)
            => date.AddDays(6);

        /// <summary>
        /// Gets the date and time representing six weeks from now.
        /// </summary>
        public static DateTime Weeks
            => DateTime.UtcNow.AddDays(42);

        /// <summary>
        /// Gets the date and time representing six weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate six weeks in the future.</param>
        /// <returns>The date and time representing six weeks from the provided date.</returns>
        public static DateTime WeeksFrom(DateTime date)
            => date.AddDays(42);

        /// <summary>
        /// Gets the date and time representing six months from now.
        /// </summary>
        public static DateTime Months
            => DateTime.UtcNow.AddMonths(6);

        /// <summary>
        /// Gets the date and time representing six months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate six months in the future.</param>
        /// <returns>The date and time representing six months from the provided date.</returns>
        public static DateTime MonthsFrom(DateTime date)
            => date.AddMonths(6);

        /// <summary>
        /// Gets the date and time representing six years from now.
        /// </summary>
        public static DateTime Years
            => DateTime.UtcNow.AddYears(6);

        /// <summary>
        /// Gets the date and time representing six years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate six years in the future.</param>
        /// <returns>The date and time representing six years from the provided date.</returns>
        public static DateTime YearsFrom(DateTime date)
            => date.AddYears(6);
    }

    /// <summary>
    /// Contains methods for calculating dates seven time units in the future.
    /// </summary>
    public static class Seven
    {
        /// <summary>
        /// Gets the date and time representing seven seconds from now.
        /// </summary>
        public static DateTime Seconds
            => DateTime.UtcNow.AddSeconds(7);

        /// <summary>
        /// Gets the date and time representing seven seconds from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate seven seconds in the future.</param>
        /// <returns>The date and time representing seven seconds from the provided date.</returns>
        public static DateTime SecondsFrom(DateTime date)
            => date.AddSeconds(7);

        /// <summary>
        /// Gets the date and time representing seven minutes from now.
        /// </summary>
        public static DateTime Minutes
            => DateTime.UtcNow.AddMinutes(7);

        /// <summary>
        /// Gets the date and time representing seven minutes from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate seven minutes in the future.</param>
        /// <returns>The date and time representing seven minutes from the provided date.</returns>
        public static DateTime MinutesFrom(DateTime date)
            => date.AddMinutes(7);

        /// <summary>
        /// Gets the date and time representing seven hours from now.
        /// </summary>
        public static DateTime Hours
            => DateTime.UtcNow.AddHours(7);

        /// <summary>
        /// Gets the date and time representing seven hours from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate seven hours in the future.</param>
        /// <returns>The date and time representing seven hours from the provided date.</returns>
        public static DateTime HoursFrom(DateTime date)
            => date.AddHours(7);

        /// <summary>
        /// Gets the date and time representing seven days from now.
        /// </summary>
        public static DateTime Days
            => DateTime.UtcNow.AddDays(7);

        /// <summary>
        /// Gets the date and time representing seven days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate seven days in the future.</param>
        /// <returns>The date and time representing seven days from the provided date.</returns>
        public static DateTime DaysFrom(DateTime date)
            => date.AddDays(7);

        /// <summary>
        /// Gets the date and time representing seven weeks from now.
        /// </summary>
        public static DateTime Weeks
            => DateTime.UtcNow.AddDays(49);

        /// <summary>
        /// Gets the date and time representing seven weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate seven weeks in the future.</param>
        /// <returns>The date and time representing seven weeks from the provided date.</returns>
        public static DateTime WeeksFrom(DateTime date)
            => date.AddDays(49);

        /// <summary>
        /// Gets the date and time representing seven months from now.
        /// </summary>
        public static DateTime Months
            => DateTime.UtcNow.AddMonths(7);

        /// <summary>
        /// Gets the date and time representing seven months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate seven months in the future.</param>
        /// <returns>The date and time representing seven months from the provided date.</returns>
        public static DateTime MonthsFrom(DateTime date)
            => date.AddMonths(7);

        /// <summary>
        /// Gets the date and time representing seven years from now.
        /// </summary>
        public static DateTime Years
            => DateTime.UtcNow.AddYears(7);

        /// <summary>
        /// Gets the date and time representing seven years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate seven years in the future.</param>
        /// <returns>The date and time representing seven years from the provided date.</returns>
        public static DateTime YearsFrom(DateTime date)
            => date.AddYears(7);
    }

    /// <summary>
    /// Contains methods for calculating dates eight time units in the future.
    /// </summary>
    public static class Eight
    {
        /// <summary>
        /// Gets the date and time representing eight seconds from now.
        /// </summary>
        public static DateTime Seconds
            => DateTime.UtcNow.AddSeconds(8);

        /// <summary>
        /// Gets the date and time representing eight seconds from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate eight seconds in the future.</param>
        /// <returns>The date and time representing eight seconds from the provided date.</returns>
        public static DateTime SecondsFrom(DateTime date)
            => date.AddSeconds(8);

        /// <summary>
        /// Gets the date and time representing eight minutes from now.
        /// </summary>
        public static DateTime Minutes
            => DateTime.UtcNow.AddMinutes(8);

        /// <summary>
        /// Gets the date and time representing eight minutes from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate eight minutes in the future.</param>
        /// <returns>The date and time representing eight minutes from the provided date.</returns>
        public static DateTime MinutesFrom(DateTime date)
            => date.AddMinutes(8);

        /// <summary>
        /// Gets the date and time representing eight hours from now.
        /// </summary>
        public static DateTime Hours
            => DateTime.UtcNow.AddHours(8);

        /// <summary>
        /// Gets the date and time representing eight hours from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate eight hours in the future.</param>
        /// <returns>The date and time representing eight hours from the provided date.</returns>
        public static DateTime HoursFrom(DateTime date)
            => date.AddHours(8);

        /// <summary>
        /// Gets the date and time representing eight days from now.
        /// </summary>
        public static DateTime Days
            => DateTime.UtcNow.AddDays(8);

        /// <summary>
        /// Gets the date and time representing eight days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate eight days in the future.</param>
        /// <returns>The date and time representing eight days from the provided date.</returns>
        public static DateTime DaysFrom(DateTime date)
            => date.AddDays(8);

        /// <summary>
        /// Gets the date and time representing eight weeks from now.
        /// </summary>
        public static DateTime Weeks
            => DateTime.UtcNow.AddDays(56);

        /// <summary>
        /// Gets the date and time representing eight weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate eight weeks in the future.</param>
        /// <returns>The date and time representing eight weeks from the provided date.</returns>
        public static DateTime WeeksFrom(DateTime date)
            => date.AddDays(56);

        /// <summary>
        /// Gets the date and time representing eight months from now.
        /// </summary>
        public static DateTime Months
            => DateTime.UtcNow.AddMonths(8);

        /// <summary>
        /// Gets the date and time representing eight months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate eight months in the future.</param>
        /// <returns>The date and time representing eight months from the provided date.</returns>
        public static DateTime MonthsFrom(DateTime date)
            => date.AddMonths(8);

        /// <summary>
        /// Gets the date and time representing eight years from now.
        /// </summary>
        public static DateTime Years
            => DateTime.UtcNow.AddYears(8);

        /// <summary>
        /// Gets the date and time representing eight years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate eight years in the future.</param>
        /// <returns>The date and time representing eight years from the provided date.</returns>
        public static DateTime YearsFrom(DateTime date)
            => date.AddYears(8);
    }

    /// <summary>
    /// Contains methods for calculating dates nine time units in the future.
    /// </summary>
    public static class Nine
    {
        /// <summary>
        /// Gets the date and time representing nine seconds from now.
        /// </summary>
        public static DateTime Seconds
            => DateTime.UtcNow.AddSeconds(9);

        /// <summary>
        /// Gets the date and time representing nine seconds from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate nine seconds in the future.</param>
        /// <returns>The date and time representing nine seconds from the provided date.</returns>
        public static DateTime SecondsFrom(DateTime date)
            => date.AddSeconds(9);

        /// <summary>
        /// Gets the date and time representing nine minutes from now.
        /// </summary>
        public static DateTime Minutes
            => DateTime.UtcNow.AddMinutes(9);

        /// <summary>
        /// Gets the date and time representing nine minutes from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate nine minutes in the future.</param>
        /// <returns>The date and time representing nine minutes from the provided date.</returns>
        public static DateTime MinutesFrom(DateTime date)
            => date.AddMinutes(9);

        /// <summary>
        /// Gets the date and time representing nine hours from now.
        /// </summary>
        public static DateTime Hours
            => DateTime.UtcNow.AddHours(9);

        /// <summary>
        /// Gets the date and time representing nine hours from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate nine hours in the future.</param>
        /// <returns>The date and time representing nine hours from the provided date.</returns>
        public static DateTime HoursFrom(DateTime date)
            => date.AddHours(9);

        /// <summary>
        /// Gets the date and time representing nine days from now.
        /// </summary>
        public static DateTime Days
            => DateTime.UtcNow.AddDays(9);

        /// <summary>
        /// Gets the date and time representing nine days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate nine days in the future.</param>
        /// <returns>The date and time representing nine days from the provided date.</returns>
        public static DateTime DaysFrom(DateTime date)
            => date.AddDays(9);

        /// <summary>
        /// Gets the date and time representing nine weeks from now.
        /// </summary>
        public static DateTime Weeks
            => DateTime.UtcNow.AddDays(63);

        /// <summary>
        /// Gets the date and time representing nine weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate nine weeks in the future.</param>
        /// <returns>The date and time representing nine weeks from the provided date.</returns>
        public static DateTime WeeksFrom(DateTime date)
            => date.AddDays(63);

        /// <summary>
        /// Gets the date and time representing nine months from now.
        /// </summary>
        public static DateTime Months
            => DateTime.UtcNow.AddMonths(9);

        /// <summary>
        /// Gets the date and time representing nine months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate nine months in the future.</param>
        /// <returns>The date and time representing nine months from the provided date.</returns>
        public static DateTime MonthsFrom(DateTime date)
            => date.AddMonths(9);

        /// <summary>
        /// Gets the date and time representing nine years from now.
        /// </summary>
        public static DateTime Years
            => DateTime.UtcNow.AddYears(9);

        /// <summary>
        /// Gets the date and time representing nine years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate nine years in the future.</param>
        /// <returns>The date and time representing nine years from the provided date.</returns>
        public static DateTime YearsFrom(DateTime date)
            => date.AddYears(9);
    }

    /// <summary>
    /// Contains methods for calculating dates ten time units in the future.
    /// </summary>
    public static class Ten
    {
        /// <summary>
        /// Gets the date and time representing ten seconds from now.
        /// </summary>
        public static DateTime Seconds
            => DateTime.UtcNow.AddSeconds(10);

        /// <summary>
        /// Gets the date and time representing ten seconds from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate ten seconds in the future.</param>
        /// <returns>The date and time representing ten seconds from the provided date.</returns>
        public static DateTime SecondsFrom(DateTime date)
            => date.AddSeconds(10);

        /// <summary>
        /// Gets the date and time representing ten minutes from now.
        /// </summary>
        public static DateTime Minutes
            => DateTime.UtcNow.AddMinutes(10);

        /// <summary>
        /// Gets the date and time representing ten minutes from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate ten minutes in the future.</param>
        /// <returns>The date and time representing ten minutes from the provided date.</returns>
        public static DateTime MinutesFrom(DateTime date)
            => date.AddMinutes(10);

        /// <summary>
        /// Gets the date and time representing ten hours from now.
        /// </summary>
        public static DateTime Hours
            => DateTime.UtcNow.AddHours(10);

        /// <summary>
        /// Gets the date and time representing ten hours from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate ten hours in the future.</param>
        /// <returns>The date and time representing ten hours from the provided date.</returns>
        public static DateTime HoursFrom(DateTime date)
            => date.AddHours(10);

        /// <summary>
        /// Gets the date and time representing ten days from now.
        /// </summary>
        public static DateTime Days
            => DateTime.UtcNow.AddDays(10);

        /// <summary>
        /// Gets the date and time representing ten days from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate ten days in the future.</param>
        /// <returns>The date and time representing ten days from the provided date.</returns>
        public static DateTime DaysFrom(DateTime date)
            => date.AddDays(10);

        /// <summary>
        /// Gets the date and time representing ten weeks from now.
        /// </summary>
        public static DateTime Weeks
            => DateTime.UtcNow.AddDays(70);

        /// <summary>
        /// Gets the date and time representing ten weeks from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate ten weeks in the future.</param>
        /// <returns>The date and time representing ten weeks from the provided date.</returns>
        public static DateTime WeeksFrom(DateTime date)
            => date.AddDays(70);

        /// <summary>
        /// Gets the date and time representing ten months from now.
        /// </summary>
        public static DateTime Months
            => DateTime.UtcNow.AddMonths(10);

        /// <summary>
        /// Gets the date and time representing ten months from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate ten months in the future.</param>
        /// <returns>The date and time representing ten months from the provided date.</returns>
        public static DateTime MonthsFrom(DateTime date)
            => date.AddMonths(10);

        /// <summary>
        /// Gets the date and time representing ten years from now.
        /// </summary>
        public static DateTime Years
            => DateTime.UtcNow.AddYears(10);

        /// <summary>
        /// Gets the date and time representing ten years from the provided date.
        /// </summary>
        /// <param name="date">The date from which to calculate ten years in the future.</param>
        /// <returns>The date and time representing ten years from the provided date.</returns>
        public static DateTime YearsFrom(DateTime date)
            => date.AddYears(10);
    }

}