namespace uzCyrl;

/// <summary>
/// Contains unit tests for humanizing time spans in the Uzbek Cyrillic culture.
/// </summary>
[UseCulture("uz-Cyrl-UZ")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of time spans representing years.
    /// </summary>
    /// <param name="days">The number of days to convert into years.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(366, "1 йил")]
    [InlineData(731, "2 йил")]
    [InlineData(1096, "3 йил")]
    [InlineData(4018, "11 йил")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of time spans representing months.
    /// </summary>
    /// <param name="days">The number of days to convert into months.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(31, "1 ой")]
    [InlineData(61, "2 ой")]
    [InlineData(92, "3 ой")]
    [InlineData(335, "11 ой")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of time spans representing weeks.
    /// </summary>
    /// <param name="days">The number of days to convert into weeks.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(14, "2 ҳафта")]
    [InlineData(7, "1 ҳафта")]
    public void Weeks(int days, string expected)
    {
        var actual = TimeSpan.FromDays(days).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of time spans representing days.
    /// </summary>
    /// <param name="days">The number of days to convert into days.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(6, "6 кун")]
    [InlineData(2, "2 кун")]
    public void Days(int days, string expected)
    {
        var actual = TimeSpan.FromDays(days).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of time spans representing hours.
    /// </summary>
    /// <param name="hours">The number of hours to convert into hours.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(2, "2 соат")]
    [InlineData(1, "1 соат")]
    public void Hours(int hours, string expected)
    {
        var actual = TimeSpan.FromHours(hours).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of time spans representing minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes to convert into minutes.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(2, "2 минут")]
    [InlineData(1, "1 минут")]
    public void Minutes(int minutes, string expected)
    {
        var actual = TimeSpan.FromMinutes(minutes).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of time spans representing seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to convert into seconds.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(2, "2 секунд")]
    [InlineData(1, "1 секунд")]
    public void Seconds(int seconds, string expected)
    {
        var actual = TimeSpan.FromSeconds(seconds).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of time spans representing milliseconds.
    /// </summary>
    /// <param name="ms">The number of milliseconds to convert into milliseconds.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(2, "2 миллисекунд")]
    [InlineData(1, "1 миллисекунд")]
    public void Milliseconds(int ms, string expected)
    {
        var actual = TimeSpan.FromMilliseconds(ms).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of a time span representing no time.
    /// </summary>
    [Fact]
    public void NoTime()
    {
        var noTime = TimeSpan.Zero;
        var actual = noTime.Humanize();
        Assert.Equal("0 миллисекунд", actual);
    }

    /// <summary>
    /// Tests the humanization of a time span representing no time to words.
    /// </summary>
    [Fact]
    public void NoTimeToWords()
    {
        var noTime = TimeSpan.Zero;
        var actual = noTime.Humanize(toWords: true);
        Assert.Equal("вақт йўқ", actual);
    }
}