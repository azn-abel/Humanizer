namespace @is;

/// <summary>
/// Contains tests for humanizing time spans in Icelandic.
/// </summary>
[UseCulture("is")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of years from days.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(366, "1 ár")]
    [InlineData(731, "2 ár")]
    [InlineData(1096, "3 ár")]
    [InlineData(4018, "11 ár")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of years to words from days.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized string representation in words.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(366, "eitt ár")]
    [InlineData(731, "tvö ár")]
    [InlineData(1096, "þrjú ár")]
    [InlineData(4018, "ellefu ár")]
    public void YearsToWords(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year, toWords: true));

    /// <summary>
    /// Tests the humanization of months from days.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(31, "1 mánuður")]
    [InlineData(61, "2 mánuðir")]
    [InlineData(92, "3 mánuðir")]
    [InlineData(335, "11 mánuðir")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of months to words from days.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized string representation in words.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(31, "einn mánuður")]
    [InlineData(61, "tveir mánuðir")]
    [InlineData(92, "þrír mánuðir")]
    [InlineData(335, "ellefu mánuðir")]
    public void MonthsToWords(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year, toWords: true));

    /// <summary>
    /// Tests the humanization of weeks from days.
    /// </summary>
    /// <param name="days">The number of days to convert to weeks.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(7, "ein vika")]
    [InlineData(14, "2 vikur")]
    [InlineData(21, "3 vikur")]
    [InlineData(77, "11 vikur")]
    public void Weeks(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of weeks to words from days.
    /// </summary>
    /// <param name="days">The number of days to convert to weeks.</param>
    /// <param name="expected">The expected humanized string representation in words.</param>
    [Theory]
    [InlineData(7, "ein vika")]
    [InlineData(14, "tvær vikur")]
    [InlineData(21, "þrjár vikur")]
    [InlineData(77, "ellefu vikur")]
    public void WeeksToWords(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(toWords: true));

    /// <summary>
    /// Tests the humanization of days from days.
    /// </summary>
    /// <param name="days">The number of days to humanize.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "einn dagur")]
    [InlineData(2, "2 dagar")]
    public void Days(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of days to words from days.
    /// </summary>
    /// <param name="days">The number of days to humanize.</param>
    /// <param name="expected">The expected humanized string representation in words.</param>
    [Theory]
    [InlineData(1, "einn dagur")]
    [InlineData(2, "tveir dagar")]
    public void DaysToWords(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(toWords: true));

    /// <summary>
    /// Tests the humanization of hours from hours.
    /// </summary>
    /// <param name="hours">The number of hours to humanize.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "ein klukkustund")]
    [InlineData(2, "2 klukkustundir")]
    public void Hours(int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).Humanize());

    /// <summary>
    /// Tests the humanization of hours to words from hours.
    /// </summary>
    /// <param name="hours">The number of hours to humanize.</param>
    /// <param name="expected">The expected humanized string representation in words.</param>
    [Theory]
    [InlineData(1, "ein klukkustund")]
    [InlineData(2, "tvær klukkustundir")]
    public void HoursToWords(int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).Humanize(toWords: true));

    /// <summary>
    /// Tests the humanization of minutes from minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes to humanize.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "ein mínúta")]
    [InlineData(2, "2 mínútur")]
    public void Minutes(int minutes, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(minutes).Humanize());

    /// <summary>
    /// Tests the humanization of minutes to words from minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes to humanize.</param>
    /// <param name="expected">The expected humanized string representation in words.</param>
    [Theory]
    [InlineData(1, "ein mínúta")]
    [InlineData(2, "tvær mínútur")]
    public void MinutesToWords(int minutes, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(minutes).Humanize(toWords: true));

    /// <summary>
    /// Tests the humanization of seconds from seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to humanize.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "ein sekúnda")]
    [InlineData(2, "2 sekúndur")]
    public void Seconds(int seconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromSeconds(seconds).Humanize());

    /// <summary>
    /// Tests the humanization of seconds to words from seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to humanize.</param>
    /// <param name="expected">The expected humanized string representation in words.</param>
    [Theory]
    [InlineData(1, "ein sekúnda")]
    [InlineData(2, "tvær sekúndur")]
    public void SecondsToWords(int seconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromSeconds(seconds).Humanize(toWords: true));

    /// <summary>
    /// Tests the humanization of milliseconds from milliseconds.
    /// </summary>
    /// <param name="milliseconds">The number of milliseconds to humanize.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "ein millisekúnda")]
    [InlineData(2, "2 millisekúndur")]
    public void Milliseconds(int milliseconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMilliseconds(milliseconds).Humanize());

    /// <summary>
    /// Tests the humanization of milliseconds to words from milliseconds.
    /// </summary>
    /// <param name="milliseconds">The number of milliseconds to humanize.</param>
    /// <param name="expected">The expected humanized string representation in words.</param>
    [Theory]
    [InlineData(1, "ein millisekúnda")]
    [InlineData(2, "tvær millisekúndur")]
    public void MillisecondsToWords(int milliseconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMilliseconds(milliseconds).Humanize(toWords: true));

    /// <summary>
    /// Tests the humanization of zero time.
    /// </summary>
    [Fact]
    public void NoTime() =>
        Assert.Equal("0 millisekúndur", TimeSpan.Zero.Humanize());

    /// <summary>
    /// Tests the humanization of zero time to words.
    /// </summary>
    [Fact]
    public void NoTimeToWords() =>
        // This one doesn't make a lot of sense but ... w/e
        Assert.Equal("engin stund", TimeSpan.Zero.Humanize(toWords: true));

    /// <summary>
    /// Tests the humanization of a time span with numbers converted to words.
    /// </summary>
    /// <param name="milliseconds">The time span in milliseconds.</param>
    /// <param name="precision">The precision for the humanization.</param>
    /// <param name="expected">The expected humanized string representation in words.</param>
    [Theory]
    [InlineData(1299630020, 5, "tvær vikur, einn dagur, ein klukkustund, þrjátíu sekúndur, tuttugu millisekúndur")]
    public void TimeSpanWithNumbersConvertedToWords(int milliseconds, int precision, string expected)
    {
        var actual = TimeSpan.FromMilliseconds(milliseconds).Humanize(precision, toWords: true);
        Assert.Equal(expected, actual);
    }
}