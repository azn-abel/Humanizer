namespace msMY;

/// <summary>
/// Contains unit tests for humanizing time spans in the Malay (ms-MY) culture.
/// </summary>
[UseCulture("ms-MY")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of time spans in years.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(366, "1 tahun")]
    [InlineData(731, "2 tahun")]
    [InlineData(1096, "3 tahun")]
    [InlineData(4018, "11 tahun")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of time spans in months.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(31, "1 bulan")]
    [InlineData(61, "2 bulan")]
    [InlineData(92, "3 bulan")]
    [InlineData(335, "11 bulan")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of time spans in weeks.
    /// </summary>
    /// <param name="days">The number of days to convert to weeks.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(7, "1 minggu")]
    [InlineData(14, "2 minggu")]
    public void Weeks(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of time spans in days.
    /// </summary>
    /// <param name="days">The number of days to convert to days.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(1, "1 hari")]
    [InlineData(2, "2 hari")]
    public void Days(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of time spans in hours.
    /// </summary>
    /// <param name="hours">The number of hours to convert to hours.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(1, "1 jam")]
    [InlineData(2, "2 jam")]
    public void Hours(int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).Humanize());

    /// <summary>
    /// Tests the humanization of time spans in minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes to convert to minutes.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(1, "1 minit")]
    [InlineData(2, "2 minit")]
    public void Minutes(int minutes, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(minutes).Humanize());

    /// <summary>
    /// Tests the humanization of time spans in seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to convert to seconds.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(1, "1 saat")]
    [InlineData(2, "2 saat")]
    public void Seconds(int seconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromSeconds(seconds).Humanize());

    /// <summary>
    /// Tests the humanization of time spans in milliseconds.
    /// </summary>
    /// <param name="milliseconds">The number of milliseconds to convert to milliseconds.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(1, "1 milisaat")]
    [InlineData(2, "2 milisaat")]
    public void Milliseconds(int milliseconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMilliseconds(milliseconds).Humanize());

    /// <summary>
    /// Tests the humanization of zero time span.
    /// </summary>
    [Fact]
    [Trait("Translation", "Google")]
    public void NoTime() =>
        Assert.Equal("0 milisaat", TimeSpan.Zero.Humanize());

    /// <summary>
    /// Tests the humanization of zero time span to words.
    /// </summary>
    [Fact]
    public void NoTimeToWords() =>
        Assert.Equal("tiada masa", TimeSpan.Zero.Humanize(toWords: true));
}