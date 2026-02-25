namespace frBE;

/// <summary>
/// Contains tests for humanizing time spans in the French (Belgium) culture.
/// </summary>
[UseCulture("fr-BE")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of time spans in years.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(366, "1 an")]
    [InlineData(731, "2 ans")]
    [InlineData(1096, "3 ans")]
    [InlineData(4018, "11 ans")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of time spans in months.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(31, "1 mois")]
    [InlineData(61, "2 mois")]
    [InlineData(92, "3 mois")]
    [InlineData(335, "11 mois")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of time spans in weeks.
    /// </summary>
    /// <param name="days">The number of days to convert to weeks.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(14, "2 semaines")]
    [InlineData(7, "1 semaine")]
    public void Weeks(int days, string expected)
    {
        var actual = TimeSpan.FromDays(days).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of time spans in days.
    /// </summary>
    /// <param name="days">The number of days to convert to days.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(6, "6 jours")]
    [InlineData(1, "1 jour")]
    public void Days(int days, string expected)
    {
        var actual = TimeSpan.FromDays(days).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of time spans in hours.
    /// </summary>
    /// <param name="hours">The number of hours to convert to hours.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(2, "2 heures")]
    [InlineData(1, "1 heure")]
    public void Hours(int hours, string expected)
    {
        var actual = TimeSpan.FromHours(hours).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of time spans in minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes to convert to minutes.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(2, "2 minutes")]
    [InlineData(1, "1 minute")]
    public void Minutes(int minutes, string expected)
    {
        var actual = TimeSpan.FromMinutes(minutes).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of time spans in seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to convert to seconds.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(2, "2 secondes")]
    [InlineData(1, "1 seconde")]
    public void Seconds(int seconds, string expected)
    {
        var actual = TimeSpan.FromSeconds(seconds).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of time spans in milliseconds.
    /// </summary>
    /// <param name="ms">The number of milliseconds to convert to milliseconds.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(2, "2 millisecondes")]
    [InlineData(1, "1 milliseconde")]
    public void Milliseconds(int ms, string expected)
    {
        var actual = TimeSpan.FromMilliseconds(ms).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of zero time spans for various minimum units.
    /// </summary>
    /// <param name="minUnit">The minimum time unit to consider.</param>
    /// <param name="expected">The expected humanized string representation.</param>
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
    /// Tests the humanization of zero time spans to words.
    /// </summary>
    [Fact]
    public void NoTimeToWords()
    {
        var noTime = TimeSpan.Zero;
        var actual = noTime.Humanize(toWords: true);
        Assert.Equal("temps nul", actual);
    }
}