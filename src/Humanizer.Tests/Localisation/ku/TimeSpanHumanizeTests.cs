namespace ku;

/// <summary>
/// Contains tests for humanizing time spans in the Kurdish language.
/// </summary>
[UseCulture("ku")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of years based on the number of days.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized string representation of the years.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(366, "1 ساڵ")]
    [InlineData(731, "2 ساڵ")]
    [InlineData(1096, "3 ساڵ")]
    [InlineData(4018, "11 ساڵ")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of months based on the number of days.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized string representation of the months.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(31, "1 مانگ")]
    [InlineData(61, "2 مانگ")]
    [InlineData(92, "3 مانگ")]
    [InlineData(335, "11 مانگ")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of weeks based on the number of days.
    /// </summary>
    /// <param name="days">The number of days to convert to weeks.</param>
    /// <param name="expected">The expected humanized string representation of the weeks.</param>
    [Theory]
    [InlineData(7, "1 هەفتە")]
    [InlineData(77, "11 هەفتە")]
    public void Weeks(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of days based on the number of days.
    /// </summary>
    /// <param name="days">The number of days to humanize.</param>
    /// <param name="expected">The expected humanized string representation of the days.</param>
    [Theory]
    [InlineData(1, "1 ڕۆژ")]
    [InlineData(3, "3 ڕۆژ")]
    public void Days(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of hours based on the number of hours.
    /// </summary>
    /// <param name="hours">The number of hours to humanize.</param>
    /// <param name="expected">The expected humanized string representation of the hours.</param>
    [Theory]
    [InlineData(1, "1 کاتژمێر")]
    [InlineData(11, "11 کاتژمێر")]
    public void Hours(int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).Humanize());

    /// <summary>
    /// Tests the humanization of minutes based on the number of minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes to humanize.</param>
    /// <param name="expected">The expected humanized string representation of the minutes.</param>
    [Theory]
    [InlineData(1, "1 خولەک")]
    [InlineData(11, "11 خولەک")]
    public void Minutes(int minutes, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(minutes).Humanize());

    /// <summary>
    /// Tests the humanization of seconds based on the number of seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to humanize.</param>
    /// <param name="expected">The expected humanized string representation of the seconds.</param>
    [Theory]
    [InlineData(1, "1 چرکە")]
    [InlineData(11, "11 چرکە")]
    public void Seconds(int seconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromSeconds(seconds).Humanize());

    /// <summary>
    /// Tests the humanization of milliseconds based on the number of milliseconds.
    /// </summary>
    /// <param name="milliseconds">The number of milliseconds to humanize.</param>
    /// <param name="expected">The expected humanized string representation of the milliseconds.</param>
    [Theory]
    [InlineData(1, "1 میلیچرکە")]
    [InlineData(11, "11 میلیچرکە")]
    public void Milliseconds(int milliseconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMilliseconds(milliseconds).Humanize());

    /// <summary>
    /// Tests the humanization of zero time span.
    /// </summary>
    [Fact]
    public void NoTime() =>
        Assert.Equal("0 میلیچرکە", TimeSpan.Zero.Humanize());

    /// <summary>
    /// Tests the humanization of zero time span to words.
    /// </summary>
    [Fact]
    public void NoTimeToWords() =>
        Assert.Equal("ئێستا", TimeSpan.Zero.Humanize(toWords: true));
}