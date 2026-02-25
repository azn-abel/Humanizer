namespace Humanizer;

/// <summary>
/// Humanizes TimeSpan into human readable form
/// </summary>
public static class TimeSpanHumanizeExtensions
{
    const int DaysInAWeek = 7; ///<summary>Number of days in a week.</summary>
    const double DaysInAYear = 365.2425; // see https://en.wikipedia.org/wiki/Gregorian_calendar ///<summary>Number of days in a year.</summary>
    const double DaysInAMonth = DaysInAYear / 12; ///<summary>Number of days in a month.</summary>

    static readonly TimeUnit[] TimeUnits = [.. Enumerable.Reverse(Enum.GetValues<TimeUnit>())]; ///<summary>Array of time units in reverse order.</summary>

    /// <summary>
    /// Turns a TimeSpan into a human readable form. E.g. 1 day.
    /// </summary>
    /// <param name="timeSpan">The TimeSpan to humanize.</param>
    /// <param name="precision">The maximum number of time units to return. Defaulted is 1 which means the largest unit is returned.</param>
    /// <param name="culture">Culture to use. If null, current thread's UI culture is used.</param>
    /// <param name="maxUnit">The maximum unit of time to output. The default value is <see cref="TimeUnit.Week"/>. The time units <see cref="TimeUnit.Month"/> and <see cref="TimeUnit.Year"/> will give approximations for time spans bigger than 30 days by calculating with 365.2425 days a year and 30.4369 days a month.</param>
    /// <param name="minUnit">The minimum unit of time to output.</param>
    /// <param name="collectionSeparator">The separator to use when combining humanized time parts. If null, the default collection formatter for the current culture is used.</param>
    /// <param name="toWords">Uses words instead of numbers if true. E.g. one day.</param>
    /// <returns>A humanized string representation of the TimeSpan.</returns>
    public static string Humanize(this TimeSpan timeSpan, int precision = 1, CultureInfo? culture = null, TimeUnit maxUnit = TimeUnit.Week, TimeUnit minUnit = TimeUnit.Millisecond, string? collectionSeparator = ", ", bool toWords = false) =>
        Humanize(timeSpan, precision, false, culture, maxUnit, minUnit, collectionSeparator, toWords);

    /// <summary>
    /// Turns a TimeSpan into a human readable form. E.g. 1 day.
    /// </summary>
    /// <param name="timeSpan">The TimeSpan to humanize.</param>
    /// <param name="precision">The maximum number of time units to return.</param>
    /// <param name="countEmptyUnits">Controls whether empty time units should be counted towards maximum number of time units. Leading empty time units never count.</param>
    /// <param name="culture">Culture to use. If null, current thread's UI culture is used.</param>
    /// <param name="maxUnit">The maximum unit of time to output. The default value is <see cref="TimeUnit.Week"/>. The time units <see cref="TimeUnit.Month"/> and <see cref="TimeUnit.Year"/> will give approximations for time spans bigger than 30 days by calculating with 365.2425 days a year and 30.4369 days a month.</param>
    /// <param name="minUnit">The minimum unit of time to output.</param>
    /// <param name="collectionSeparator">The separator to use when combining humanized time parts. If null, the default collection formatter for the current culture is used.</param>
    /// <param name="toWords">Uses words instead of numbers if true. E.g. one day.</param>
    /// <returns>A humanized string representation of the TimeSpan.</returns>
    public static string Humanize(this TimeSpan timeSpan, int precision, bool countEmptyUnits, CultureInfo? culture = null, TimeUnit maxUnit = TimeUnit.Week, TimeUnit minUnit = TimeUnit.Millisecond, string? collectionSeparator = ", ", bool toWords = false)
    {
        var timeParts = CreateTheTimePartsWithUpperAndLowerLimits(timeSpan, culture, maxUnit, minUnit, toWords);
        timeParts = SetPrecisionOfTimeSpan(timeParts, precision, countEmptyUnits);

        return ConcatenateTimeSpanParts(timeParts, culture, collectionSeparator);
    }

    /// <summary>
    /// Turns a TimeSpan into an age expression, e.g. "40 years old"
    /// </summary>
    /// <param name="timeSpan">Elapsed time</param>
    /// <param name="culture">Culture to use. If null, current thread's UI culture is used.</param>
    /// <param name="maxUnit">The maximum unit of time to output. The default value is <see cref="TimeUnit.Year"/>.</param>
    /// <param name="toWords">Uses words instead of numbers if true. E.g. "forty years old".</param>
    /// <returns>Age expression in the given culture/language</returns>
    public static string ToAge(this TimeSpan timeSpan, CultureInfo? culture = null, TimeUnit maxUnit = TimeUnit.Year, bool toWords = false)
    {
        var timeSpanExpression = timeSpan.Humanize(culture: culture, maxUnit: maxUnit, toWords: toWords);

        var cultureFormatter = Configurator.GetFormatter(culture);
        var ageFormat = cultureFormatter.TimeSpanHumanize_Age();
        
        // Fast path: avoid string.Format for common "{0} old" pattern
        if (ageFormat == "{0} old")
        {
            return string.Concat(timeSpanExpression, " old");
        }
        
        return string.Format(ageFormat, timeSpanExpression);
    }

    /// <summary>
    /// Creates the time parts with upper and lower limits based on the provided parameters.
    /// </summary>
    /// <param name="timespan">The TimeSpan to analyze.</param>
    /// <param name="culture">Culture to use. If null, current thread's UI culture is used.</param>
    /// <param name="maxUnit">The maximum unit of time to output.</param>
    /// <param name="minUnit">The minimum unit of time to output.</param>
    /// <param name="toWords">Uses words instead of numbers if true.</param>
    /// <returns>A list of time parts as strings.</returns>
    static List<string?> CreateTheTimePartsWithUpperAndLowerLimits(TimeSpan timespan, CultureInfo? culture, TimeUnit maxUnit, TimeUnit minUnit, bool toWords = false)
    {
        var cultureFormatter = Configurator.GetFormatter(culture);
        var firstValueFound = false;
        var timeParts = new List<string?>();

        foreach (var timeUnit in TimeUnits)
        {
            var timePart = GetTimeUnitPart(timeUnit, timespan, maxUnit, minUnit, cultureFormatter, toWords);

            if (timePart != null || firstValueFound)
            {
                firstValueFound = true;
                timeParts.Add(timePart);
            }
        }

        if (IsContainingOnlyNullValue(timeParts))
        {
            var noTimeValueCultureFormatted = toWords
                ? cultureFormatter.TimeSpanHumanize_Zero()
                : cultureFormatter.TimeSpanHumanize(minUnit, 0);
            timeParts = CreateTimePartsWithNoTimeValue(noTimeValueCultureFormatted);
        }

        return timeParts;
    }

    /// <summary>
    /// Gets the time unit part for a specific time unit.
    /// </summary>
    /// <param name="timeUnitToGet">The time unit to retrieve.</param>
    /// <param name="timespan">The TimeSpan to analyze.</param>
    /// <param name="maximumTimeUnit">The maximum unit of time to output.</param>
    /// <param name="minimumTimeUnit">The minimum unit of time to output.</param>
    /// <param name="cultureFormatter">Formatter for the culture.</param>
    /// <param name="toWords">Uses words instead of numbers if true.</param>
    /// <returns>The formatted time unit part as a string, or null if not applicable.</returns>
    static string? GetTimeUnitPart(TimeUnit timeUnitToGet, TimeSpan timespan, TimeUnit maximumTimeUnit, TimeUnit minimumTimeUnit, IFormatter cultureFormatter, bool toWords = false)
    {
        if (timeUnitToGet <= maximumTimeUnit && timeUnitToGet >= minimumTimeUnit)
        {
            var numberOfTimeUnits = GetTimeUnitNumericalValue(timeUnitToGet, timespan, maximumTimeUnit);
            return BuildFormatTimePart(cultureFormatter, timeUnitToGet, numberOfTimeUnits, toWords);
        }

        return null;
    }

    /// <summary>
    /// Gets the numerical value of a specific time unit from the TimeSpan.
    /// </summary>
    /// <param name="timeUnitToGet">The time unit to retrieve.</param>
    /// <param name="timespan">The TimeSpan to analyze.</param>
    /// <param name="maximumTimeUnit">The maximum unit of time to output.</param>
    /// <returns>The numerical value of the specified time unit.</returns>
    static int GetTimeUnitNumericalValue(TimeUnit timeUnitToGet, TimeSpan timespan, TimeUnit maximumTimeUnit)
    {
        var isTimeUnitToGetTheMaximumTimeUnit = timeUnitToGet == maximumTimeUnit;
        return timeUnitToGet switch
        {
            TimeUnit.Millisecond => GetNormalCaseTimeAsInteger(timespan.Milliseconds, timespan.TotalMilliseconds, isTimeUnitToGetTheMaximumTimeUnit),
            TimeUnit.Second => GetNormalCaseTimeAsInteger(timespan.Seconds, timespan.TotalSeconds, isTimeUnitToGetTheMaximumTimeUnit),
            TimeUnit.Minute => GetNormalCaseTimeAsInteger(timespan.Minutes, timespan.TotalMinutes, isTimeUnitToGetTheMaximumTimeUnit),
            TimeUnit.Hour => GetNormalCaseTimeAsInteger(timespan.Hours, timespan.TotalHours, isTimeUnitToGetTheMaximumTimeUnit),
            TimeUnit.Day => GetSpecialCaseDaysAsInteger(timespan, maximumTimeUnit),
            TimeUnit.Week => GetSpecialCaseWeeksAsInteger(timespan, isTimeUnitToGetTheMaximumTimeUnit),
            TimeUnit.Month => GetSpecialCaseMonthAsInteger(timespan, isTimeUnitToGetTheMaximumTimeUnit),
            TimeUnit.Year => GetSpecialCaseYearAsInteger(timespan),
            _ => 0
        };
    }

    /// <summary>
    /// Gets the special case value for months from the TimeSpan.
    /// </summary>
    /// <param name="timespan">The TimeSpan to analyze.</param>
    /// <param name="isTimeUnitToGetTheMaximumTimeUnit">Indicates if the time unit to get is the maximum time unit.</param>
    /// <returns>The number of months represented by the TimeSpan.</returns>
    static int GetSpecialCaseMonthAsInteger(TimeSpan timespan, bool isTimeUnitToGetTheMaximumTimeUnit)
    {
        if (isTimeUnitToGetTheMaximumTimeUnit)
        {
            return (int)(timespan.Days / DaysInAMonth);
        }

        var remainingDays = timespan.Days % DaysInAYear;
        return (int)(remainingDays / DaysInAMonth);
    }

    /// <summary>
    /// Gets the special case value for years from the TimeSpan.
    /// </summary>
    /// <param name="timespan">The TimeSpan to analyze.</param>
    /// <returns>The number of years represented by the TimeSpan.</returns>
    static int GetSpecialCaseYearAsInteger(TimeSpan timespan) =>
        (int)(timespan.Days / DaysInAYear);

    /// <summary>
    /// Gets the special case value for weeks from the TimeSpan.
    /// </summary>
    /// <param name="timespan">The TimeSpan to analyze.</param>
    /// <param name="isTimeUnitToGetTheMaximumTimeUnit">Indicates if the time unit to get is the maximum time unit.</param>
    /// <returns>The number of weeks represented by the TimeSpan.</returns>
    static int GetSpecialCaseWeeksAsInteger(TimeSpan timespan, bool isTimeUnitToGetTheMaximumTimeUnit)
    {
        if (isTimeUnitToGetTheMaximumTimeUnit || timespan.Days < DaysInAMonth)
        {
            return timespan.Days / DaysInAWeek;
        }

        return 0;
    }

    /// <summary>
    /// Gets the special case value for days from the TimeSpan.
    /// </summary>
    /// <param name="timespan">The TimeSpan to analyze.</param>
    /// <param name="maximumTimeUnit">The maximum unit of time to output.</param>
    /// <returns>The number of days represented by the TimeSpan.</returns>
    static int GetSpecialCaseDaysAsInteger(TimeSpan timespan, TimeUnit maximumTimeUnit)
    {
        if (maximumTimeUnit == TimeUnit.Day)
        {
            return timespan.Days;
        }

        if (timespan.Days < DaysInAMonth || maximumTimeUnit == TimeUnit.Week)
        {
            var remainingDays = timespan.Days % DaysInAWeek;
            return remainingDays;
        }

        return (int)(timespan.Days % DaysInAMonth);
    }

    /// <summary>
    /// Gets the normal case time as an integer from the TimeSpan.
    /// </summary>
    /// <param name="timeNumberOfUnits">The number of time units.</param>
    /// <param name="totalTimeNumberOfUnits">The total time number of units.</param>
    /// <param name="isTimeUnitToGetTheMaximumTimeUnit">Indicates if the time unit to get is the maximum time unit.</param>
    /// <returns>The integer value of the time unit.</returns>
    static int GetNormalCaseTimeAsInteger(int timeNumberOfUnits, double totalTimeNumberOfUnits, bool isTimeUnitToGetTheMaximumTimeUnit)
    {
        if (isTimeUnitToGetTheMaximumTimeUnit)
        {
            try
            {
                return (int)totalTimeNumberOfUnits;
            }
            catch
            {
                //To be implemented so that TimeSpanHumanize method accepts double type as unit
                return 0;
            }
        }

        return timeNumberOfUnits;
    }

    /// <summary>
    /// Builds the formatted time part based on the culture formatter and time unit type.
    /// </summary>
    /// <param name="cultureFormatter">Formatter for the culture.</param>
    /// <param name="timeUnitType">The type of time unit.</param>
    /// <param name="amountOfTimeUnits">The amount of time units.</param>
    /// <param name="toWords">Uses words instead of numbers if true.</param>
    /// <returns>The formatted time part as a string, or null if not applicable.</returns>
    static string? BuildFormatTimePart(IFormatter cultureFormatter, TimeUnit timeUnitType, int amountOfTimeUnits, bool toWords = false) =>
        // Always use positive units to account for negative timespans
        amountOfTimeUnits != 0
            ? cultureFormatter.TimeSpanHumanize(timeUnitType, Math.Abs(amountOfTimeUnits), toWords)
            : null;

    /// <summary>
    /// Creates a list containing a single time part with no time value.
    /// </summary>
    /// <param name="noTimeValue">The string representation of no time value.</param>
    /// <returns>A list containing the no time value string.</returns>
    static List<string?> CreateTimePartsWithNoTimeValue(string noTimeValue) =>
        [noTimeValue];

    /// <summary>
    /// Checks if the provided time parts contain only null values.
    /// </summary>
    /// <param name="timeParts">The collection of time parts to check.</param>
    /// <returns>True if all values are null; otherwise, false.</returns>
    static bool IsContainingOnlyNullValue(IEnumerable<string?> timeParts) =>
        !timeParts.Any(x => x != null);

    /// <summary>
    /// Sets the precision of the time span based on the provided parameters.
    /// </summary>
    /// <param name="timeParts">The collection of time parts to process.</param>
    /// <param name="precision">The maximum number of time parts to return.</param>
    /// <param name="countEmptyUnits">Indicates whether to count empty units.</param>
    /// <returns>A list of time parts with applied precision.</returns>
    static List<string?> SetPrecisionOfTimeSpan(IEnumerable<string?> timeParts, int precision, bool countEmptyUnits)
    {
        if (!countEmptyUnits)
        {
            timeParts = timeParts.Where(x => x != null);
        }

        timeParts = timeParts.Take(precision);
        if (countEmptyUnits)
        {
            timeParts = timeParts.Where(x => x != null);
        }

        return [.. timeParts];
    }

    /// <summary>
    /// Concatenates the time span parts into a single string.
    /// </summary>
    /// <param name="timeSpanParts">The collection of time span parts to concatenate.</param>
    /// <param name="culture">Culture to use. If null, current thread's UI culture is used.</param>
    /// <param name="collectionSeparator">The separator to use when concatenating parts.</param>
    /// <returns>A concatenated string representation of the time span parts.</returns>
    static string ConcatenateTimeSpanParts(IEnumerable<string?> timeSpanParts, CultureInfo? culture, string? collectionSeparator)
    {
        if (collectionSeparator == null)
        {
            return Configurator
                .CollectionFormatters.ResolveForCulture(culture)
                .Humanize(timeSpanParts);
        }

        return string.Join(collectionSeparator, timeSpanParts);
    }
}