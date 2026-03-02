namespace he;

/// <summary>
/// Tests for humanizing time spans in Hebrew.
/// </summary>
[UseCulture("he")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of years from days.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(366, "שנה")]
    [InlineData(731, "שנתיים")]
    [InlineData(1096, "3 שנים")]
    [InlineData(4018, "11 שנים")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of months from days.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(31, "חודש")]
    [InlineData(61, "חודשיים")]
    [InlineData(92, "3 חודשים")]
    [InlineData(335, "11 חודשים")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of weeks from days.
    /// </summary>
    /// <param name="days">The number of days to convert to weeks.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(7, "שבוע")]
    [InlineData(14, "שבועיים")]
    [InlineData(21, "3 שבועות")]
    [InlineData(77, "11 שבועות")]
    public void Weeks(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of days.
    /// </summary>
    /// <param name="days">The number of days to humanize.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "יום")]
    [InlineData(2, "יומיים")]
    [InlineData(3, "3 ימים")]
    public void Days(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of hours.
    /// </summary>
    /// <param name="hours">The number of hours to humanize.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "שעה")]
    [InlineData(2, "שעתיים")]
    [InlineData(3, "3 שעות")]
    [InlineData(11, "11 שעות")]
    public void Hours(int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).Humanize());

    /// <summary>
    /// Tests the humanization of minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes to humanize.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "דקה")]
    [InlineData(2, "שתי דקות")]
    [InlineData(3, "3 דקות")]
    [InlineData(11, "11 דקות")]
    public void Minutes(int minutes, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(minutes).Humanize());

    /// <summary>
    /// Tests the humanization of seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to humanize.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "שנייה")]
    [InlineData(2, "שתי שניות")]
    [InlineData(3, "3 שניות")]
    [InlineData(11, "11 שניות")]
    public void Seconds(int seconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromSeconds(seconds).Humanize());

    /// <summary>
    /// Tests the humanization of milliseconds.
    /// </summary>
    /// <param name="milliseconds">The number of milliseconds to humanize.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "אלפית שנייה")]
    [InlineData(2, "שתי אלפיות שנייה")]
    [InlineData(3, "3 אלפיות שנייה")]
    [InlineData(11, "11 אלפיות שנייה")]
    public void Milliseconds(int milliseconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMilliseconds(milliseconds).Humanize());

    /// <summary>
    /// Tests the humanization of zero time.
    /// </summary>
    [Fact]
    public void NoTime() =>
        Assert.Equal("0 אלפיות שנייה", TimeSpan.Zero.Humanize());

    /// <summary>
    /// Tests the humanization of zero time to words.
    /// </summary>
    [Fact]
    public void NoTimeToWords() =>
        Assert.Equal("אין זמן", TimeSpan.Zero.Humanize(toWords: true));
}