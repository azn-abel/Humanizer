namespace mt;

/// <summary>
/// Contains tests for humanizing time spans in Maltese.
/// </summary>
[UseCulture("mt")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of years from days.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(366, "sena")]
    [InlineData(731, "sentejn")]
    [InlineData(1096, "3 snin")]
    [InlineData(4018, "11 snin")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of months from days.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(31, "xahar")]
    [InlineData(61, "xahrejn")]
    [InlineData(92, "3 xhur")]
    [InlineData(335, "11 xhur")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of weeks from days.
    /// </summary>
    /// <param name="days">The number of days to convert to weeks.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(7, "ġimgħa")]
    [InlineData(14, "ġimgħatejn")]
    [InlineData(21, "3 ġimgħat")]
    public void Weeks(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of days from days.
    /// </summary>
    /// <param name="days">The number of days to convert to days.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "ġurnata")]
    [InlineData(2, "jumejn")]
    [InlineData(3, "3 jiem")]
    public void Days(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of hours from hours.
    /// </summary>
    /// <param name="hours">The number of hours to convert to hours.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "siegħa")]
    [InlineData(2, "sagħtejn")]
    [InlineData(3, "3 siegħat")]
    public void Hours(int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).Humanize());

    /// <summary>
    /// Tests the humanization of minutes from minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes to convert to minutes.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "minuta")]
    [InlineData(2, "2 minuti")]
    [InlineData(3, "3 minuti")]
    public void Minutes(int minutes, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(minutes).Humanize());

    /// <summary>
    /// Tests the humanization of seconds from seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to convert to seconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "sekonda")]
    [InlineData(2, "2 sekondi")]
    [InlineData(3, "3 sekondi")]
    public void Seconds(int seconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromSeconds(seconds).Humanize());

    /// <summary>
    /// Tests the humanization of milliseconds from milliseconds.
    /// </summary>
    /// <param name="milliseconds">The number of milliseconds to convert to milliseconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "millisekonda")]
    [InlineData(2, "2 millisekondi")]
    [InlineData(3, "3 millisekondi")]
    public void Milliseconds(int milliseconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMilliseconds(milliseconds).Humanize());

    /// <summary>
    /// Tests the humanization of zero time.
    /// </summary>
    [Fact]
    public void NoTime() =>
        Assert.Equal("0 millisekondi", TimeSpan.Zero.Humanize());

    /// <summary>
    /// Tests the humanization of zero time to words.
    /// </summary>
    [Fact]
    public void NoTimeToWords() =>
        Assert.Equal("xejn", TimeSpan.Zero.Humanize(toWords: true));
}