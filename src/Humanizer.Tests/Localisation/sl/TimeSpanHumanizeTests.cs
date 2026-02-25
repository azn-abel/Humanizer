namespace sl;

/// <summary>
/// Contains unit tests for the TimeSpan humanization functionality in the Slovenian culture.
/// </summary>
[UseCulture("sl-SI")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of time spans in years.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(366, "1 leto")]
    [InlineData(731, "2 leti")]
    [InlineData(1096, "3 leta")]
    [InlineData(4018, "11 let")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of time spans in months.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(31, "1 mesec")]
    [InlineData(61, "2 meseca")]
    [InlineData(92, "3 mesece")]
    [InlineData(335, "11 mesecev")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of time spans in weeks.
    /// </summary>
    /// <param name="days">The number of days to convert to weeks.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(7, "1 teden")]
    [InlineData(14, "2 tedna")]
    [InlineData(21, "3 tedne")]
    [InlineData(28, "4 tedne")]
    [InlineData(35, "5 tednov")]
    [InlineData(77, "11 tednov")]
    public void Weeks(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of time spans in days.
    /// </summary>
    /// <param name="days">The number of days to convert to days.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 dan")]
    [InlineData(2, "2 dneva")]
    [InlineData(3, "3 dni")]
    [InlineData(4, "4 dni")]
    [InlineData(5, "5 dni")]
    public void Days(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());

    /// <summary>
    /// Tests the humanization of time spans in hours.
    /// </summary>
    /// <param name="hours">The number of hours to convert to hours.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 ura")]
    [InlineData(2, "2 uri")]
    [InlineData(3, "3 ure")]
    [InlineData(4, "4 ure")]
    [InlineData(5, "5 ur")]
    public void Hours(int hours, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).Humanize());

    /// <summary>
    /// Tests the humanization of time spans in minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes to convert to minutes.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 minuta")]
    [InlineData(2, "2 minuti")]
    [InlineData(3, "3 minute")]
    [InlineData(4, "4 minute")]
    [InlineData(5, "5 minut")]
    public void Minutes(int minutes, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(minutes).Humanize());

    /// <summary>
    /// Tests the humanization of time spans in seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to convert to seconds.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 sekunda")]
    [InlineData(2, "2 sekundi")]
    [InlineData(3, "3 sekunde")]
    [InlineData(4, "4 sekunde")]
    [InlineData(5, "5 sekund")]
    public void Seconds(int seconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromSeconds(seconds).Humanize());

    /// <summary>
    /// Tests the humanization of time spans in milliseconds.
    /// </summary>
    /// <param name="milliseconds">The number of milliseconds to convert to milliseconds.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 milisekunda")]
    [InlineData(2, "2 milisekundi")]
    [InlineData(3, "3 milisekunde")]
    [InlineData(4, "4 milisekunde")]
    [InlineData(5, "5 milisekund")]
    public void Milliseconds(int milliseconds, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMilliseconds(milliseconds).Humanize());

    /// <summary>
    /// Tests the humanization of a zero time span.
    /// </summary>
    [Fact]
    public void NoTime() =>
        Assert.Equal("0 milisekund", TimeSpan.Zero.Humanize());

    /// <summary>
    /// Tests the humanization of a zero time span to words.
    /// </summary>
    [Fact]
    public void NoTimeToWords() =>
        Assert.Equal("nič časa", TimeSpan.Zero.Humanize(toWords: true));
}