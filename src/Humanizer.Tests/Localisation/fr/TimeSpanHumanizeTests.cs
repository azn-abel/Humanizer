namespace fr;

/// <summary>
/// Contains tests for humanizing time spans in French.
/// </summary>
[UseCulture("fr")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of years from days.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(366, "1 an")]
    [InlineData(731, "2 ans")]
    [InlineData(1096, "3 ans")]
    [InlineData(4018, "11 ans")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan
            .FromDays(days)
            .Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of years to words from days.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized string in words.</param>
    [Theory]
    [InlineData(366, "un an")]
    [InlineData(731, "deux ans")]
    [InlineData(1096, "trois ans")]
    [InlineData(4018, "onze ans")]
    public void YearsToWord(int days, string expected) =>
        Assert.Equal(expected, TimeSpan
            .FromDays(days)
            .Humanize(maxUnit: TimeUnit.Year, toWords: true));

    /// <summary>
    /// Tests the humanization of months from days.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(31, "1 mois")]
    [InlineData(61, "2 mois")]
    [InlineData(92, "3 mois")]
    [InlineData(335, "11 mois")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan
            .FromDays(days)
            .Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of months to words from days.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized string in words.</param>
    [Theory]
    [InlineData(31, "un mois")]
    [InlineData(61, "deux mois")]
    [InlineData(92, "trois mois")]
    [InlineData(335, "onze mois")]
    public void MonthsToWords(int days, string expected) =>
        Assert.Equal(expected, TimeSpan
            .FromDays(days)
            .Humanize(maxUnit: TimeUnit.Year, toWords: true));

    /// <summary>
    /// Tests the humanization of weeks from days.
    /// </summary>
    /// <param name="days">The number of days to convert to weeks.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(14, "2 semaines")]
    [InlineData(7, "1 semaine")]
    public void Weeks(int days, string expected)
    {
        var actual = TimeSpan
            .FromDays(days)
            .Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of weeks to words from days.
    /// </summary>
    /// <param name="days">The number of days to convert to weeks.</param>
    /// <param name="expected">The expected humanized string in words.</param>
    [Theory]
    [InlineData(14, "deux semaines")]
    [InlineData(7, "une semaine")]
    public void WeeksToWords(int days, string expected)
    {
        var actual = TimeSpan
            .FromDays(days)
            .Humanize(toWords: true);
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of days from days.
    /// </summary>
    /// <param name="days">The number of days to convert to days.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(6, "6 jours")]
    [InlineData(1, "1 jour")]
    public void Days(int days, string expected)
    {
        var actual = TimeSpan
            .FromDays(days)
            .Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of days to words from days.
    /// </summary>
    /// <param name="days">The number of days to convert to days.</param>
    /// <param name="expected">The expected humanized string in words.</param>
    [Theory]
    [InlineData(6, "six jours")]
    [InlineData(1, "un jour")]
    public void DaysToWords(int days, string expected)
    {
        var actual = TimeSpan
            .FromDays(days)
            .Humanize(toWords: true);
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of hours from hours.
    /// </summary>
    /// <param name="hours">The number of hours to convert to hours.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "2 heures")]
    [InlineData(1, "1 heure")]
    public void Hours(int hours, string expected)
    {
        var actual = TimeSpan
            .FromHours(hours)
            .Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of hours to words from hours.
    /// </summary>
    /// <param name="hours">The number of hours to convert to hours.</param>
    /// <param name="expected">The expected humanized string in words.</param>
    [Theory]
    [InlineData(2, "deux heures")]
    [InlineData(1, "une heure")]
    public void HoursToWords(int hours, string expected)
    {
        var actual = TimeSpan
            .FromHours(hours)
            .Humanize(toWords: true);
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of minutes from minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes to convert to minutes.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "2 minutes")]
    [InlineData(1, "1 minute")]
    public void Minutes(int minutes, string expected)
    {
        var actual = TimeSpan
            .FromMinutes(minutes)
            .Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of minutes to words from minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes to convert to minutes.</param>
    /// <param name="expected">The expected humanized string in words.</param>
    [Theory]
    [InlineData(2, "deux minutes")]
    [InlineData(1, "une minute")]
    public void MinutesToWords(int minutes, string expected)
    {
        var actual = TimeSpan
            .FromMinutes(minutes)
            .Humanize(toWords: true);
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of seconds from seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to convert to seconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "2 secondes")]
    [InlineData(1, "1 seconde")]
    public void Seconds(int seconds, string expected)
    {
        var actual = TimeSpan
            .FromSeconds(seconds)
            .Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of seconds to words from seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to convert to seconds.</param>
    /// <param name="expected">The expected humanized string in words.</param>
    [Theory]
    [InlineData(2, "deux secondes")]
    [InlineData(1, "une seconde")]
    public void SecondsToWords(int seconds, string expected)
    {
        var actual = TimeSpan
            .FromSeconds(seconds)
            .Humanize(toWords: true);
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of milliseconds from milliseconds.
    /// </summary>
    /// <param name="ms">The number of milliseconds to convert to milliseconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "2 millisecondes")]
    [InlineData(1, "1 milliseconde")]
    public void Milliseconds(int ms, string expected)
    {
        var actual = TimeSpan
            .FromMilliseconds(ms)
            .Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of milliseconds to words from milliseconds.
    /// </summary>
    /// <param name="ms">The number of milliseconds to convert to milliseconds.</param>
    /// <param name="expected">The expected humanized string in words.</param>
    [Theory]
    [InlineData(2, "deux millisecondes")]
    [InlineData(1, "une milliseconde")]
    public void MillisecondsToWords(int ms, string expected)
    {
        var actual = TimeSpan
            .FromMilliseconds(ms)
            .Humanize(toWords: true);
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of age from days.
    /// </summary>
    /// <param name="days">The number of days to convert to age.</param>
    /// <param name="toWords">Indicates whether to convert the result to words.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(4, false, "4 jours")]
    [InlineData(23, false, "3 semaines")]
    [InlineData(64, false, "2 mois")]
    [InlineData(367, true, "un an")]
    [InlineData(750, true, "deux ans")]
    public void Age(int days, bool toWords, string expected)
    {
        var actual = TimeSpan
            .FromDays(days)
            .ToAge(toWords: toWords);
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of zero time for various time units.
    /// </summary>
    /// <param name="minUnit">The minimum time unit to use for humanization.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(TimeUnit.Year, "0 an")]
    [InlineData(TimeUnit.Month, "0 mois")]
    [InlineData(TimeUnit.Week, "0 semaine")]
    [InlineData(TimeUnit.Day, "0 jour")]
    [InlineData(TimeUnit.Hour, "0 heure")]
    [InlineData(TimeUnit.Minute, "0 minute")]
    [InlineData(TimeUnit.Second, "0 seconde")]
    [InlineData(TimeUnit.Millisecond, "0 milliseconde")]
    public void NoTime(TimeUnit minUnit, string expected)
    {
        var noTime = TimeSpan.Zero;
        var actual = noTime.Humanize(minUnit: minUnit);
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of zero time to words.
    /// </summary>
    [Fact]
    public void NoTimeToWords()
    {
        var noTime = TimeSpan.Zero;
        var actual = noTime.Humanize(toWords: true);
        Assert.Equal("temps nul", actual);
    }
}