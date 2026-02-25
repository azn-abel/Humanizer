namespace zhHans;

/// <summary>
/// Tests for humanizing TimeSpan values in the Chinese (Simplified) culture.
/// </summary>
[UseCulture("zh-Hans")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of years from a given number of days.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(366, "1 年")]
    [InlineData(731, "2 年")]
    [InlineData(1096, "3 年")]
    [InlineData(4018, "11 年")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of months from a given number of days.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(31, "1 个月")]
    [InlineData(61, "2 个月")]
    [InlineData(92, "3 个月")]
    [InlineData(335, "11 个月")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of weeks from a given number of days.
    /// </summary>
    /// <param name="days">The number of days to convert to weeks.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(7, "1 周")]
    [InlineData(14, "2 周")]
    [InlineData(21, "3 周")]
    [InlineData(77, "11 周")]
    public void Weeks(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of days from a given number of days.
    /// </summary>
    /// <param name="days">The number of days to humanize.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 天")]
    [InlineData(2, "2 天")]
    public void Days(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of hours from a given number of hours.
    /// </summary>
    /// <param name="hours">The number of hours to humanize.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 小时")]
    [InlineData(2, "2 小时")]
    public void Hours(int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).Humanize());

    /// <summary>
    /// Tests the humanization of minutes from a given number of minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes to humanize.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 分")]
    [InlineData(2, "2 分")]
    public void Minutes(int minutes, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(minutes).Humanize());

    /// <summary>
    /// Tests the humanization of seconds from a given number of seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to humanize.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 秒")]
    [InlineData(2, "2 秒")]
    public void Seconds(int seconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromSeconds(seconds).Humanize());

    /// <summary>
    /// Tests the humanization of milliseconds from a given number of milliseconds.
    /// </summary>
    /// <param name="milliseconds">The number of milliseconds to humanize.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 毫秒")]
    [InlineData(2, "2 毫秒")]
    public void Milliseconds(int milliseconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMilliseconds(milliseconds).Humanize());

    /// <summary>
    /// Tests the humanization of zero time.
    /// </summary>
    [Fact]
    public void NoTime() =>
        Assert.Equal("0 毫秒", TimeSpan.Zero.Humanize());

    /// <summary>
    /// Tests the humanization of zero time to words.
    /// </summary>
    /// <remarks>
    /// This test may not make a lot of sense but is included for completeness.
    /// </remarks>
    [Fact]
    public void NoTimeToWords() =>
        Assert.Equal("没有时间", TimeSpan.Zero.Humanize(toWords: true));
}