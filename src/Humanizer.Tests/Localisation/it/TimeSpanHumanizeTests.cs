namespace it;

/// <summary>
/// Contains tests for humanizing time spans in Italian.
/// </summary>
[UseCulture("it")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of time spans in years.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized string.</param>
    /// <param name="toWords">Indicates whether to convert the output to words.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(366, "1 anno")]
    [InlineData(366, "un anno", true)]
    [InlineData(731, "2 anni")]
    [InlineData(1096, "3 anni")]
    [InlineData(4018, "11 anni")]
    public void Years(int days, string expected, bool toWords = false) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year, toWords: toWords));

    /// <summary>
    /// Tests the humanization of time spans in months.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized string.</param>
    /// <param name="toWords">Indicates whether to convert the output to words.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(31, "1 mese")]
    [InlineData(31, "un mese", true)]
    [InlineData(61, "2 mesi")]
    [InlineData(92, "3 mesi")]
    [InlineData(335, "11 mesi")]
    public void Months(int days, string expected, bool toWords = false) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year, toWords: toWords));

    /// <summary>
    /// Tests the humanization of time spans in weeks.
    /// </summary>
    /// <param name="days">The number of days to convert to weeks.</param>
    /// <param name="expected">The expected humanized string.</param>
    /// <param name="toWords">Indicates whether to convert the output to words.</param>
    [Theory]
    [InlineData(7, "1 settimana")]
    [InlineData(7, "una settimana", true)]
    [InlineData(14, "2 settimane")]
    public void Weeks(int days, string expected, bool toWords = false) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(toWords: toWords));

    /// <summary>
    /// Tests the humanization of time spans in days.
    /// </summary>
    /// <param name="days">The number of days to convert to days.</param>
    /// <param name="expected">The expected humanized string.</param>
    /// <param name="toWords">Indicates whether to convert the output to words.</param>
    [Theory]
    [InlineData(1, "1 giorno")]
    [InlineData(1, "un giorno", true)]
    [InlineData(2, "2 giorni")]
    public void Days(int days, string expected, bool toWords = false) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(toWords: toWords));

    /// <summary>
    /// Tests the humanization of time spans in hours.
    /// </summary>
    /// <param name="hours">The number of hours to convert to hours.</param>
    /// <param name="expected">The expected humanized string.</param>
    /// <param name="toWords">Indicates whether to convert the output to words.</param>
    [Theory]
    [InlineData(1, "1 ora")]
    [InlineData(1, "una ora", true)]
    [InlineData(2, "2 ore")]
    public void Hours(int hours, string expected, bool toWords = false) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).Humanize(toWords: toWords));

    /// <summary>
    /// Tests the humanization of time spans in minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes to convert to minutes.</param>
    /// <param name="expected">The expected humanized string.</param>
    /// <param name="toWords">Indicates whether to convert the output to words.</param>
    [Theory]
    [InlineData(1, "1 minuto")]
    [InlineData(1, "un minuto", true)]
    [InlineData(2, "2 minuti")]
    public void Minutes(int minutes, string expected, bool toWords = false) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(minutes).Humanize(toWords: toWords));

    /// <summary>
    /// Tests the humanization of time spans in seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to convert to seconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    /// <param name="toWords">Indicates whether to convert the output to words.</param>
    [Theory]
    [InlineData(1, "1 secondo")]
    [InlineData(1, "un secondo", true)]
    [InlineData(2, "2 secondi")]
    public void Seconds(int seconds, string expected, bool toWords = false) =>
        Assert.Equal(expected, TimeSpan.FromSeconds(seconds).Humanize(toWords: toWords));

    /// <summary>
    /// Tests the humanization of time spans in milliseconds.
    /// </summary>
    /// <param name="milliseconds">The number of milliseconds to convert to milliseconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    /// <param name="toWords">Indicates whether to convert the output to words.</param>
    [Theory]
    [InlineData(1, "1 millisecondo")]
    [InlineData(1, "un millisecondo", true)]
    [InlineData(2, "2 millisecondi")]
    public void Milliseconds(int milliseconds, string expected, bool toWords = false) =>
        Assert.Equal(expected, TimeSpan.FromMilliseconds(milliseconds).Humanize(toWords: toWords));

    /// <summary>
    /// Tests the humanization of zero time span.
    /// </summary>
    [Fact]
    public void NoTime() =>
        Assert.Equal("0 millisecondi", TimeSpan.Zero.Humanize());

    /// <summary>
    /// Tests the humanization of zero time span to words.
    /// </summary>
    [Fact]
    public void NoTimeToWords() =>
        // This does not make much sense in italian, anyway
        Assert.Equal("0 secondi", TimeSpan.Zero.Humanize(toWords: true));
}