namespace ar;

/// <summary>
/// Contains tests for humanizing time spans in Arabic.
/// </summary>
[UseCulture("ar")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of years from days.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(366, "السنة 1")]
    [InlineData(731, "سنتين")]
    [InlineData(1096, "3 سنة")]
    [InlineData(4018, "11 سنة")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of months from days.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(31, "شهر 1")]
    [InlineData(61, "شهرين")]
    [InlineData(92, "3 أشهر")]
    [InlineData(335, "11 أشهر")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of weeks from days.
    /// </summary>
    /// <param name="days">The number of days to convert to weeks.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(7, "أسبوع واحد")]
    [InlineData(14, "أسبوعين")]
    [InlineData(21, "3 أسابيع")]
    [InlineData(77, "11 أسبوع")]
    public void Weeks(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of days.
    /// </summary>
    /// <param name="days">The number of days to humanize.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "يوم واحد")]
    [InlineData(2, "يومين")]
    [InlineData(3, "3 أيام")]
    public void Days(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of hours.
    /// </summary>
    /// <param name="hours">The number of hours to humanize.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "ساعة واحدة")]
    [InlineData(2, "ساعتين")]
    [InlineData(3, "3 ساعات")]
    [InlineData(11, "11 ساعة")]
    public void Hours(int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).Humanize());

    /// <summary>
    /// Tests the humanization of minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes to humanize.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "دقيقة واحدة")]
    [InlineData(2, "دقيقتين")]
    [InlineData(3, "3 دقائق")]
    [InlineData(11, "11 دقيقة")]
    public void Minutes(int minutes, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(minutes).Humanize());

    /// <summary>
    /// Tests the humanization of seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to humanize.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "ثانية واحدة")]
    [InlineData(2, "ثانيتين")]
    [InlineData(3, "3 ثوان")]
    [InlineData(11, "11 ثانية")]
    public void Seconds(int seconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromSeconds(seconds).Humanize());

    /// <summary>
    /// Tests the humanization of milliseconds.
    /// </summary>
    /// <param name="milliseconds">The number of milliseconds to humanize.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "جزء من الثانية")]
    [InlineData(2, "جزئين من الثانية")]
    [InlineData(3, "3 أجزاء من الثانية")]
    [InlineData(11, "11 جزء من الثانية")]
    public void Milliseconds(int milliseconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMilliseconds(milliseconds).Humanize());

    /// <summary>
    /// Tests the humanization of zero time span.
    /// </summary>
    [Fact]
    public void NoTime() =>
        Assert.Equal("0 جزء من الثانية", TimeSpan.Zero.Humanize());

    /// <summary>
    /// Tests the humanization of zero time span to words.
    /// </summary>
    [Fact]
    public void NoTimeToWords() =>
        Assert.Equal("حالاً", TimeSpan.Zero.Humanize(toWords: true));
}