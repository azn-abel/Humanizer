namespace nl;

/// <summary>
/// Contains unit tests for the TimeSpan humanization in Dutch.
/// </summary>
[UseCulture("nl-NL")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of time spans representing years.
    /// </summary>
    /// <param name="days">The number of days to convert into years.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(366, "1 jaar")]
    [InlineData(731, "2 jaar")]
    [InlineData(1096, "3 jaar")]
    [InlineData(4018, "11 jaar")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of time spans representing months.
    /// </summary>
    /// <param name="days">The number of days to convert into months.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(31, "1 maand")]
    [InlineData(61, "2 maanden")]
    [InlineData(92, "3 maanden")]
    [InlineData(335, "11 maanden")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of a time span representing two weeks.
    /// </summary>
    [Fact]
    public void TwoWeeks() =>
        Assert.Equal("2 weken", TimeSpan.FromDays(14).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing one week.
    /// </summary>
    [Fact]
    public void OneWeek() =>
        Assert.Equal("1 week", TimeSpan.FromDays(7).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing six days.
    /// </summary>
    [Fact]
    public void SixDays() =>
        Assert.Equal("6 dagen", TimeSpan.FromDays(6).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing two days.
    /// </summary>
    [Fact]
    public void TwoDays() =>
        Assert.Equal("2 dagen", TimeSpan.FromDays(2).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing one day.
    /// </summary>
    [Fact]
    public void OneDay() =>
        Assert.Equal("1 dag", TimeSpan.FromDays(1).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing two hours.
    /// </summary>
    [Fact]
    public void TwoHours() =>
        Assert.Equal("2 uur", TimeSpan.FromHours(2).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing one hour.
    /// </summary>
    [Fact]
    public void OneHour() =>
        Assert.Equal("1 uur", TimeSpan.FromHours(1).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing two minutes.
    /// </summary>
    [Fact]
    public void TwoMinutes() =>
        Assert.Equal("2 minuten", TimeSpan.FromMinutes(2).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing one minute.
    /// </summary>
    [Fact]
    public void OneMinute() =>
        Assert.Equal("1 minuut", TimeSpan.FromMinutes(1).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing two seconds.
    /// </summary>
    [Fact]
    public void TwoSeconds() =>
        Assert.Equal("2 seconden", TimeSpan.FromSeconds(2).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing one second.
    /// </summary>
    [Fact]
    public void OneSecond() =>
        Assert.Equal("1 seconde", TimeSpan.FromSeconds(1).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing two milliseconds.
    /// </summary>
    [Fact]
    public void TwoMilliseconds() =>
        Assert.Equal("2 milliseconden", TimeSpan.FromMilliseconds(2).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing one millisecond.
    /// </summary>
    [Fact]
    public void OneMillisecond() =>
        Assert.Equal("1 milliseconde", TimeSpan.FromMilliseconds(1).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing zero time.
    /// </summary>
    [Fact]
    public void NoTime() =>
        Assert.Equal("0 milliseconden", TimeSpan.Zero.Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing zero time to words.
    /// </summary>
    [Fact]
    public void NoTimeToWords() =>
        Assert.Equal("geen tijd", TimeSpan.Zero.Humanize(toWords: true));
}