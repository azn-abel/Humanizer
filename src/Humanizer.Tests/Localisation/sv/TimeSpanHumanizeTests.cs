namespace sv;

/// <summary>
/// Contains unit tests for humanizing time spans in Swedish.
/// </summary>
[UseCulture("sv-SE")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of milliseconds.
    /// </summary>
    /// <param name="number">The number of milliseconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "1 millisekund")]
    [InlineData(2, "2 millisekunder")]
    public void Milliseconds(int number, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMilliseconds(number).Humanize());

    /// <summary>
    /// Tests the humanization of seconds.
    /// </summary>
    /// <param name="number">The number of seconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "1 sekund")]
    [InlineData(2, "2 sekunder")]
    public void Seconds(int number, string expected) =>
        Assert.Equal(expected, TimeSpan.FromSeconds(number).Humanize());

    /// <summary>
    /// Tests the humanization of minutes.
    /// </summary>
    /// <param name="number">The number of minutes.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "1 minut")]
    [InlineData(2, "2 minuter")]
    public void Minutes(int number, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(number).Humanize());

    /// <summary>
    /// Tests the humanization of hours.
    /// </summary>
    /// <param name="number">The number of hours.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "1 timma")]
    [InlineData(2, "2 timmar")]
    public void Hours(int number, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(number).Humanize());

    /// <summary>
    /// Tests the humanization of days.
    /// </summary>
    /// <param name="number">The number of days.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "1 dag")]
    [InlineData(2, "2 dagar")]
    public void Days(int number, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(number).Humanize());

    /// <summary>
    /// Tests the humanization of weeks.
    /// </summary>
    /// <param name="number">The number of weeks.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "1 vecka")]
    [InlineData(2, "2 veckor")]
    public void Weeks(int number, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(number * 7).Humanize());

    /// <summary>
    /// Tests the humanization of months.
    /// </summary>
    /// <param name="days">The number of days representing months.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(31, "en månad")]
    [InlineData(61, "2 månader")]
    [InlineData(92, "3 månader")]
    [InlineData(335, "11 månader")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of years.
    /// </summary>
    /// <param name="days">The number of days representing years.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(366, "ett år")]
    [InlineData(731, "2 år")]
    [InlineData(1096, "3 år")]
    [InlineData(4018, "11 år")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));
}