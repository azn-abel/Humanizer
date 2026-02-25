namespace tr;

/// <summary>
/// Tests for the TimeSpan humanization in Turkish.
/// </summary>
[UseCulture("tr")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of years from days.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(366, "1 yıl")]
    [InlineData(731, "2 yıl")]
    [InlineData(1096, "3 yıl")]
    [InlineData(4018, "11 yıl")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of months from days.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(31, "1 ay")]
    [InlineData(61, "2 ay")]
    [InlineData(92, "3 ay")]
    [InlineData(335, "11 ay")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of weeks from days.
    /// </summary>
    /// <param name="days">The number of days to convert to weeks.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(14, "2 hafta")]
    [InlineData(7, "1 hafta")]
    public void Weeks(int days, string expected)
    {
        var actual = TimeSpan.FromDays(days).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of days from days.
    /// </summary>
    /// <param name="days">The number of days to convert to days.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(6, "6 gün")]
    [InlineData(2, "2 gün")]
    public void Days(int days, string expected)
    {
        var actual = TimeSpan.FromDays(days).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of hours from hours.
    /// </summary>
    /// <param name="hours">The number of hours to convert to hours.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "2 saat")]
    [InlineData(1, "1 saat")]
    public void Hours(int hours, string expected)
    {
        var actual = TimeSpan.FromHours(hours).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of minutes from minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes to convert to minutes.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "2 dakika")]
    [InlineData(1, "1 dakika")]
    public void Minutes(int minutes, string expected)
    {
        var actual = TimeSpan.FromMinutes(minutes).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of seconds from seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to convert to seconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "2 saniye")]
    [InlineData(1, "1 saniye")]
    public void Seconds(int seconds, string expected)
    {
        var actual = TimeSpan.FromSeconds(seconds).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of milliseconds from milliseconds.
    /// </summary>
    /// <param name="ms">The number of milliseconds to convert to milliseconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "2 milisaniye")]
    [InlineData(1, "1 milisaniye")]
    public void Milliseconds(int ms, string expected)
    {
        var actual = TimeSpan.FromMilliseconds(ms).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of zero time.
    /// </summary>
    [Fact]
    public void NoTime()
    {
        var noTime = TimeSpan.Zero;
        var actual = noTime.Humanize();
        Assert.Equal("0 milisaniye", actual);
    }

    /// <summary>
    /// Tests the humanization of zero time to words.
    /// </summary>
    [Fact]
    public void NoTimeToWords()
    {
        var noTime = TimeSpan.Zero;
        var actual = noTime.Humanize(toWords: true);
        Assert.Equal("zaman farkı yok", actual);
    }
}