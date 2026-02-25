namespace hr;

/// <summary>
/// Contains unit tests for humanizing time spans in the Croatian language.
/// </summary>
[UseCulture("hr-HR")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of time spans in years.
    /// </summary>
    /// <param name="days">The number of days to convert into years.</param>
    /// <param name="expected">The expected humanized string representation of the time span.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(366, "1 godina")]
    [InlineData(731, "2 godine")]
    [InlineData(1096, "3 godine")]
    [InlineData(4018, "11 godina")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of time spans in months.
    /// </summary>
    /// <param name="days">The number of days to convert into months.</param>
    /// <param name="expected">The expected humanized string representation of the time span.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(31, "1 mjesec")]
    [InlineData(61, "2 mjeseca")]
    [InlineData(92, "3 mjeseca")]
    [InlineData(335, "11 mjeseci")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of time spans in days.
    /// </summary>
    /// <param name="days">The number of days to convert into days.</param>
    /// <param name="expected">The expected humanized string representation of the time span.</param>
    [Theory]
    [InlineData(1, "1 dan")]
    [InlineData(2, "2 dana")]
    [InlineData(3, "3 dana")]
    [InlineData(4, "4 dana")]
    [InlineData(5, "5 dana")]
    [InlineData(7, "1 tjedan")]
    [InlineData(14, "2 tjedna")]
    public void Days(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize());
}