namespace lb;

/// <summary>
/// Contains tests for humanizing time spans in the Luxembourgish language.
/// </summary>
[UseCulture("lb-LU")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of years from a given number of days.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(366, "1 Joer")]
    [InlineData(731, "2 Joer")]
    [InlineData(1096, "3 Joer")]
    [InlineData(4018, "11 Joer")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of years to words from a given number of days.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized string representation in words.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(366, "ee Joer")]
    [InlineData(731, "zwee Joer")]
    [InlineData(1096, "dräi Joer")]
    [InlineData(4018, "eelef Joer")]
    public void YearsToWords(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year, toWords: true));

    /// <summary>
    /// Tests the humanization of months from a given number of days.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(31, "1 Mount")]
    [InlineData(61, "2 Méint")]
    [InlineData(92, "3 Méint")]
    [InlineData(335, "11 Méint")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of months to words from a given number of days.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized string representation in words.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(31, "ee Mount")]
    [InlineData(61, "zwee Méint")]
    [InlineData(92, "dräi Méint")]
    [InlineData(335, "eelef Méint")]
    public void MonthsToWords(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year, toWords: true));

    /// <summary>
    /// Tests the humanization of weeks from a given number of days.
    /// </summary>
    /// <param name="days">The number of days to convert to weeks.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(7, "1 Woch")]
    [InlineData(14, "2 Wochen")]
    [InlineData(21, "3 Wochen")]
    [InlineData(77, "11 Wochen")]
    public void Weeks(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of weeks to words from a given number of days.
    /// </summary>
    /// <param name="days">The number of days to convert to weeks.</param>
    /// <param name="expected">The expected humanized string representation in words.</param>
    [Theory]
    [InlineData(7, "eng Woch")]
    [InlineData(14, "zwou Wochen")]
    [InlineData(21, "dräi Wochen")]
    [InlineData(77, "eelef Wochen")]
    public void WeeksToWords(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(toWords: true));

    /// <summary>
    /// Tests the humanization of days from a given number of days.
    /// </summary>
    /// <param name="days">The number of days to humanize.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 Dag")]
    [InlineData(2, "2 Deeg")]
    public void Days(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of days to words from a given number of days.
    /// </summary>
    /// <param name="days">The number of days to humanize.</param>
    /// <param name="expected">The expected humanized string representation in words.</param>
    [Theory]
    [InlineData(1, "een Dag")]
    [InlineData(2, "zwee Deeg")]
    public void DaysToWords(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(toWords: true));

    /// <summary>
    /// Tests the humanization of hours from a given number of hours.
    /// </summary>
    /// <param name="hours">The number of hours to humanize.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 Stonn")]
    [InlineData(2, "2 Stonnen")]
    public void Hours(int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).Humanize());

    /// <summary>
    /// Tests the humanization of hours to words from a given number of hours.
    /// </summary>
    /// <param name="hours">The number of hours to humanize.</param>
    /// <param name="expected">The expected humanized string representation in words.</param>
    [Theory]
    [InlineData(1, "eng Stonn")]
    [InlineData(2, "zwou Stonnen")]
    public void HoursToWords(int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).Humanize(toWords: true));

    /// <summary>
    /// Tests the humanization of minutes from a given number of minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes to humanize.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 Minutt")]
    [InlineData(2, "2 Minutten")]
    public void Minutes(int minutes, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(minutes).Humanize());

    /// <summary>
    /// Tests the humanization of minutes to words from a given number of minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes to humanize.</param>
    /// <param name="expected">The expected humanized string representation in words.</param>
    [Theory]
    [InlineData(1, "eng Minutt")]
    [InlineData(2, "zwou Minutten")]
    public void MinutesToWords(int minutes, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(minutes).Humanize(toWords: true));

    /// <summary>
    /// Tests the humanization of seconds from a given number of seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to humanize.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 Sekonn")]
    [InlineData(2, "2 Sekonnen")]
    public void Seconds(int seconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromSeconds(seconds).Humanize());

    /// <summary>
    /// Tests the humanization of seconds to words from a given number of seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to humanize.</param>
    /// <param name="expected">The expected humanized string representation in words.</param>
    [Theory]
    [InlineData(1, "eng Sekonn")]
    [InlineData(2, "zwou Sekonnen")]
    public void SecondsToWords(int seconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromSeconds(seconds).Humanize(toWords: true));

    /// <summary>
    /// Tests the humanization of milliseconds from a given number of milliseconds.
    /// </summary>
    /// <param name="milliseconds">The number of milliseconds to humanize.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 Millisekonn")]
    [InlineData(2, "2 Millisekonnen")]
    public void Milliseconds(int milliseconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMilliseconds(milliseconds).Humanize());

    /// <summary>
    /// Tests the humanization of milliseconds to words from a given number of milliseconds.
    /// </summary>
    /// <param name="milliseconds">The number of milliseconds to humanize.</param>
    /// <param name="expected">The expected humanized string representation in words.</param>
    [Theory]
    [InlineData(1, "eng Millisekonn")]
    [InlineData(2, "zwou Millisekonnen")]
    public void MillisecondsToWords(int milliseconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMilliseconds(milliseconds).Humanize(toWords: true));

    /// <summary>
    /// Tests the humanization of zero time for various minimum time units.
    /// </summary>
    /// <param name="minUnit">The minimum time unit to use for humanization.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(TimeUnit.Year, "0 Joer")]
    [InlineData(TimeUnit.Month, "0 Méint")]
    [InlineData(TimeUnit.Week, "0 Wochen")]
    [InlineData(TimeUnit.Day, "0 Deeg")]
    [InlineData(TimeUnit.Hour, "0 Stonnen")]
    [InlineData(TimeUnit.Minute, "0 Minutten")]
    [InlineData(TimeUnit.Second, "0 Sekonnen")]
    [InlineData(TimeUnit.Millisecond, "0 Millisekonnen")]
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
    public void NoTimeToWords() =>
        // This one doesn't make a lot of sense but ... w/e
        Assert.Equal("Keng Zäit", TimeSpan.Zero.Humanize(toWords: true));
}