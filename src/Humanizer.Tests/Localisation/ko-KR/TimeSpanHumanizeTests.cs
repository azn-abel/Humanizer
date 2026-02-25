namespace koKR;

/// <summary>
/// Tests for humanizing TimeSpan values in the Korean culture.
/// </summary>
[UseCulture("ko-KR")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of years from days.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(366, "1년")]
    [InlineData(731, "2년")]
    [InlineData(1096, "3년")]
    [InlineData(4018, "11년")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of months from days.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(31, "1개월")]
    [InlineData(61, "2개월")]
    [InlineData(92, "3개월")]
    [InlineData(335, "11개월")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of weeks from days.
    /// </summary>
    /// <param name="days">The number of days to convert to weeks.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(7, "1주")]
    [InlineData(14, "2주")]
    public void Weeks(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of days.
    /// </summary>
    /// <param name="days">The number of days to humanize.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(1, "1일")]
    [InlineData(2, "2일")]
    public void Days(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of hours.
    /// </summary>
    /// <param name="hours">The number of hours to humanize.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(1, "1시간")]
    [InlineData(2, "2시간")]
    public void Hours(int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).Humanize());

    /// <summary>
    /// Tests the humanization of minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes to humanize.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(1, "1분")]
    [InlineData(2, "2분")]
    public void Minutes(int minutes, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(minutes).Humanize());

    /// <summary>
    /// Tests the humanization of seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to humanize.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(1, "1초")]
    [InlineData(2, "2초")]
    public void Seconds(int seconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromSeconds(seconds).Humanize());

    /// <summary>
    /// Tests the humanization of milliseconds.
    /// </summary>
    /// <param name="milliseconds">The number of milliseconds to humanize.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(1, "1밀리초")]
    [InlineData(2, "2밀리초")]
    public void Milliseconds(int milliseconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMilliseconds(milliseconds).Humanize());

    /// <summary>
    /// Tests the humanization of zero time.
    /// </summary>
    [Fact]
    [Trait("Translation", "Google")]
    public void NoTime() =>
        Assert.Equal("0밀리초", TimeSpan.Zero.Humanize());

    /// <summary>
    /// Tests the humanization of zero time to words.
    /// </summary>
    [Fact]
    public void NoTimeToWords() =>
        Assert.Equal("방금", TimeSpan.Zero.Humanize(toWords: true));
}