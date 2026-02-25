namespace sk;

/// <summary>
/// Contains tests for humanizing time spans in the Slovak language.
/// </summary>
[UseCulture("sk-SK")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of time spans in years.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(366, "1 rok")]
    [InlineData(731, "2 roky")]
    [InlineData(1096, "3 roky")]
    [InlineData(4018, "11 rokov")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of time spans in months.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(31, "1 mesiac")]
    [InlineData(61, "2 mesiace")]
    [InlineData(92, "3 mesiace")]
    [InlineData(335, "11 mesiacov")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of time spans in milliseconds.
    /// </summary>
    /// <param name="number">The number of milliseconds to convert.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 milisekunda")]
    [InlineData(2, "2 milisekundy")]
    [InlineData(3, "3 milisekundy")]
    [InlineData(4, "4 milisekundy")]
    [InlineData(5, "5 milisekúnd")]
    [InlineData(6, "6 milisekúnd")]
    [InlineData(10, "10 milisekúnd")]
    public void Milliseconds(int number, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMilliseconds(number).Humanize());

    /// <summary>
    /// Tests the humanization of time spans in seconds.
    /// </summary>
    /// <param name="number">The number of seconds to convert.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 sekunda")]
    [InlineData(2, "2 sekundy")]
    [InlineData(3, "3 sekundy")]
    [InlineData(4, "4 sekundy")]
    [InlineData(5, "5 sekúnd")]
    [InlineData(6, "6 sekúnd")]
    [InlineData(10, "10 sekúnd")]
    public void Seconds(int number, string expected) =>
        Assert.Equal(expected, TimeSpan.FromSeconds(number).Humanize());

    /// <summary>
    /// Tests the humanization of time spans in minutes.
    /// </summary>
    /// <param name="number">The number of minutes to convert.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 minúta")]
    [InlineData(2, "2 minúty")]
    [InlineData(3, "3 minúty")]
    [InlineData(4, "4 minúty")]
    [InlineData(5, "5 minút")]
    [InlineData(6, "6 minút")]
    [InlineData(10, "10 minút")]
    public void Minutes(int number, string expected) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(number).Humanize());

    /// <summary>
    /// Tests the humanization of time spans in hours.
    /// </summary>
    /// <param name="number">The number of hours to convert.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 hodina")]
    [InlineData(2, "2 hodiny")]
    [InlineData(3, "3 hodiny")]
    [InlineData(4, "4 hodiny")]
    [InlineData(5, "5 hodín")]
    [InlineData(6, "6 hodín")]
    [InlineData(10, "10 hodín")]
    public void Hours(int number, string expected) =>
        Assert.Equal(expected, TimeSpan.FromHours(number).Humanize());

    /// <summary>
    /// Tests the humanization of time spans in days.
    /// </summary>
    /// <param name="number">The number of days to convert.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 deň")]
    [InlineData(2, "2 dni")]
    [InlineData(3, "3 dni")]
    [InlineData(4, "4 dni")]
    [InlineData(5, "5 dní")]
    [InlineData(6, "6 dní")]
    public void Days(int number, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(number).Humanize());

    /// <summary>
    /// Tests the humanization of time spans in weeks.
    /// </summary>
    /// <param name="number">The number of weeks to convert.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [InlineData(1, "1 týždeň")]
    [InlineData(2, "2 týždne")]
    [InlineData(3, "3 týždne")]
    [InlineData(4, "4 týždne")]
    [InlineData(5, "5 týždňov")]
    [InlineData(6, "6 týždňov")]
    public void Weeks(int number, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(number * 7).Humanize());
}