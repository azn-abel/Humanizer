namespace bg;

/// <summary>
/// Contains tests for humanizing time spans in Bulgarian.
/// </summary>
[UseCulture("bg-BG")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of years from days.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(366, "1 година")]
    [InlineData(731, "2 години")]
    [InlineData(1096, "3 години")]
    [InlineData(4018, "11 години")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of years from days to words.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized string in words.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(366, "една година")]
    [InlineData(731, "две години")]
    [InlineData(1096, "три години")]
    [InlineData(4018, "единадесет години")]
    // [InlineData(7671, "двадесет и една година")]
    public void YearsToWords(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year, toWords: true));

    /// <summary>
    /// Tests the humanization of months from days.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(31, "1 месец")]
    [InlineData(61, "2 месеца")]
    [InlineData(92, "3 месеца")]
    [InlineData(335, "11 месеца")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of months from days to words.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized string in words.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(31, "един месец")]
    [InlineData(61, "два месеца")]
    [InlineData(92, "три месеца")]
    [InlineData(335, "единадесет месеца")]
    public void MonthsToWords(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Month, toWords: true));

    /// <summary>
    /// Tests the humanization of weeks from days.
    /// </summary>
    /// <param name="days">The number of days to convert to weeks.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(7, "1 седмица")]
    [InlineData(14, "2 седмици")]
    public void Weeks(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of weeks from days to words.
    /// </summary>
    /// <param name="days">The number of days to convert to weeks.</param>
    /// <param name="expected">The expected humanized string in words.</param>
    [Theory]
    [InlineData(7, "една седмица")]
    [InlineData(14, "две седмици")]
    public void WeeksToWords(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(toWords: true));

    /// <summary>
    /// Tests the humanization of days from days.
    /// </summary>
    /// <param name="days">The number of days.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "1 ден")]
    [InlineData(2, "2 дена")]
    public void Days(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of days from days to words.
    /// </summary>
    /// <param name="days">The number of days.</param>
    /// <param name="expected">The expected humanized string in words.</param>
    [Theory]
    [InlineData(1, "един ден")]
    [InlineData(2, "две дена")]
    public void DaysToWords(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(toWords: true));

    /// <summary>
    /// Tests the humanization of hours from hours.
    /// </summary>
    /// <param name="hours">The number of hours.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "1 час")]
    [InlineData(2, "2 часа")]
    public void Hours(int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).Humanize());

    /// <summary>
    /// Tests the humanization of hours from hours to words.
    /// </summary>
    /// <param name="hours">The number of hours.</param>
    /// <param name="expected">The expected humanized string in words.</param>
    [Theory]
    [InlineData(1, "един час")]
    [InlineData(2, "две часа")]
    public void HoursToWords(int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).Humanize(toWords: true));

    /// <summary>
    /// Tests the humanization of minutes from minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "1 минута")]
    [InlineData(2, "2 минути")]
    public void Minutes(int minutes, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(minutes).Humanize());

    /// <summary>
    /// Tests the humanization of minutes from minutes to words.
    /// </summary>
    /// <param name="minutes">The number of minutes.</param>
    /// <param name="expected">The expected humanized string in words.</param>
    [Theory]
    [InlineData(1, "една минута")]
    [InlineData(2, "две минути")]
    public void MinutesToWords(int minutes, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(minutes).Humanize(toWords: true));

    /// <summary>
    /// Tests the humanization of seconds from seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "1 секунда")]
    [InlineData(2, "2 секунди")]
    public void Seconds(int seconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromSeconds(seconds).Humanize());

    /// <summary>
    /// Tests the humanization of seconds from seconds to words.
    /// </summary>
    /// <param name="seconds">The number of seconds.</param>
    /// <param name="expected">The expected humanized string in words.</param>
    [Theory]
    [InlineData(1, "една секунда")]
    [InlineData(2, "две секунди")]
    public void SecondsToWords(int seconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromSeconds(seconds).Humanize(toWords: true));

    /// <summary>
    /// Tests the humanization of milliseconds from milliseconds.
    /// </summary>
    /// <param name="milliseconds">The number of milliseconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "1 милисекунда")]
    [InlineData(2, "2 милисекунди")]
    public void Milliseconds(int milliseconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMilliseconds(milliseconds).Humanize());

    /// <summary>
    /// Tests the humanization of milliseconds from milliseconds to words.
    /// </summary>
    /// <param name="milliseconds">The number of milliseconds.</param>
    /// <param name="expected">The expected humanized string in words.</param>
    [Theory]
    [InlineData(1, "една милисекунда")]
    [InlineData(2, "две милисекунди")]
    public void MillisecondsToWords(int milliseconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMilliseconds(milliseconds).Humanize(toWords: true));

    /// <summary>
    /// Tests the humanization of zero time.
    /// </summary>
    [Fact]
    public void NoTime() =>
        // This one doesn't make a lot of sense but ... w/e
        Assert.Equal("0 милисекунди", TimeSpan.Zero.Humanize());

    /// <summary>
    /// Tests the humanization of zero time to words.
    /// </summary>
    [Fact]
    public void NoTimeToWords() =>
        Assert.Equal("няма време", TimeSpan.Zero.Humanize(toWords: true));
}