namespace nb;

/// <summary>
/// Contains unit tests for the TimeSpan humanization functionality in Norwegian.
/// </summary>
[UseCulture("nb")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of time spans in years.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(366, "1 år")]
    [InlineData(731, "2 år")]
    [InlineData(1096, "3 år")]
    [InlineData(4018, "11 år")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of time spans in months.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(31, "1 måned")]
    [InlineData(61, "2 måneder")]
    [InlineData(92, "3 måneder")]
    [InlineData(335, "11 måneder")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of time spans in weeks.
    /// </summary>
    /// <param name="days">The number of days to convert to weeks.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(7, "1 uke")]
    [InlineData(14, "2 uker")]
    public void Weeks(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of time spans in days.
    /// </summary>
    /// <param name="days">The number of days to convert to days.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 dag")]
    [InlineData(2, "2 dager")]
    public void Days(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of time spans in hours.
    /// </summary>
    /// <param name="hours">The number of hours to convert to hours.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 time")]
    [InlineData(2, "2 timer")]
    public void Hours(int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).Humanize());

    /// <summary>
    /// Tests the humanization of time spans in minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes to convert to minutes.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 minutt")]
    [InlineData(2, "2 minutter")]
    public void Minutes(int minutes, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(minutes).Humanize());

    /// <summary>
    /// Tests the humanization of time spans in seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to convert to seconds.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 sekund")]
    [InlineData(2, "2 sekunder")]
    public void Seconds(int seconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromSeconds(seconds).Humanize());

    /// <summary>
    /// Tests the humanization of time spans in milliseconds.
    /// </summary>
    /// <param name="milliseconds">The number of milliseconds to convert to milliseconds.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 millisekund")]
    [InlineData(2, "2 millisekunder")]
    public void Milliseconds(int milliseconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMilliseconds(milliseconds).Humanize());

    /// <summary>
    /// Tests the humanization of a zero time span.
    /// </summary>
    [Fact]
    public void NoTime() =>
        Assert.Equal("0 millisekunder", TimeSpan.Zero.Humanize());

    /// <summary>
    /// Tests the humanization of a zero time span to words.
    /// </summary>
    [Fact]
    public void NoTimeToWords() =>
        Assert.Equal("ingen tid", TimeSpan.Zero.Humanize(toWords: true));
}