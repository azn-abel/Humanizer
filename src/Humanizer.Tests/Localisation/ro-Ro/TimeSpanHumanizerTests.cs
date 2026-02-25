namespace roRO;

/// <summary>
/// Test that for values bigger than 19 "de" is added between the numeral
/// and the time unit: http://ebooks.unibuc.ro/filologie/NForascu-DGLR/numerale.htm.
/// There is no test for months since there are only 12 of them in a year.
/// </summary>
[UseCulture("ro-RO")]
public class TimeSpanHumanizerTests
{
    /// <summary>
    /// Tests the humanization of milliseconds.
    /// </summary>
    /// <param name="milliseconds">The number of milliseconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "1 milisecundă")]
    [InlineData(14, "14 milisecunde")]
    [InlineData(21, "21 de milisecunde")]
    [InlineData(3000, "3 secunde")]
    public void Milliseconds(int milliseconds, string expected)
    {
        var actual = TimeSpan.FromMilliseconds(milliseconds).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    /// <param name="toWords">Indicates whether to convert to words.</param>
    [Theory]
    [InlineData(0, "0 secunde", true)]
    [InlineData(0, "0 de secunde")]
    [InlineData(1, "1 secundă")]
    [InlineData(14, "14 secunde")]
    [InlineData(21, "21 de secunde")]
    [InlineData(156, "2 minute")]
    public void Seconds(int seconds, string expected, bool toWords = false)
    {
        var actual = TimeSpan.FromSeconds(seconds).Humanize(minUnit: TimeUnit.Second,
            toWords: toWords);
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "1 minut")]
    [InlineData(14, "14 minute")]
    [InlineData(21, "21 de minute")]
    [InlineData(156, "2 ore")]
    public void Minutes(int minutes, string expected)
    {
        var actual = TimeSpan.FromMinutes(minutes).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of hours.
    /// </summary>
    /// <param name="hours">The number of hours.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "1 oră")]
    [InlineData(14, "14 ore")]
    [InlineData(21, "21 de ore")]
    [InlineData(48, "2 zile")]
    public void Hours(int hours, string expected)
    {
        var actual = TimeSpan.FromHours(hours).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of days.
    /// </summary>
    /// <param name="days">The number of days.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "1 zi")]
    [InlineData(6, "6 zile")]
    [InlineData(7, "1 săptămână")]
    [InlineData(14, "2 săptămâni")]
    [InlineData(21, "3 săptămâni")]
    public void Days(int days, string expected)
    {
        var actual = TimeSpan.FromDays(days).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of weeks.
    /// </summary>
    /// <param name="weeks">The number of weeks.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "1 săptămână")]
    [InlineData(14, "14 săptămâni")]
    [InlineData(21, "21 de săptămâni")]
    public void Weeks(int weeks, string expected)
    {
        var actual = TimeSpan.FromDays(7 * weeks).Humanize();
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of months.
    /// </summary>
    /// <param name="days">The number of days representing months.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(31, "1 lună")]
    [InlineData(61, "2 luni")]
    [InlineData(92, "3 luni")]
    [InlineData(335, "11 luni")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of years.
    /// </summary>
    /// <param name="days">The number of days representing years.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(366, "1 an")]
    [InlineData(731, "2 ani")]
    [InlineData(1096, "3 ani")]
    [InlineData(4018, "11 ani")]
    [InlineData(7500, "20 de ani")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of zero time.
    /// </summary>
    [Fact]
    public void NoTime() =>
        Assert.Equal("0 de milisecunde", TimeSpan.Zero.Humanize());

    /// <summary>
    /// Tests the humanization of zero time to words.
    /// </summary>
    /// <remarks>
    /// Usage in Romanian: "Timp execuție: 0 secunde."
    /// Should be equivalent with TimeSpan.FromSeconds(0).Humanize()
    /// </remarks>
    [Fact, CustomDescription("The name of this test is confusing because has no sense. Instead should be read as an interval with duration zero and not the absence of time.")]
    public void NoTimeToWords() =>
        Assert.Equal("0 secunde", TimeSpan.Zero.Humanize(toWords: true));
}