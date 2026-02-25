[UseCulture("en-US")]
/// <summary>
/// Tests for the default strategy of humanizing date and time.
/// </summary>
public class DateHumanizeDefaultStrategyTests
{
    /// <summary>
    /// Tests the humanization of seconds ago.
    /// </summary>
    /// <param name="seconds">The number of seconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "one second ago")]
    [InlineData(10, "10 seconds ago")]
    [InlineData(59, "59 seconds ago")]
    [InlineData(60, "a minute ago")]
    public void SecondsAgo(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Past);

    /// <summary>
    /// Tests the humanization of seconds from now.
    /// </summary>
    /// <param name="seconds">The number of seconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "one second from now")]
    [InlineData(10, "10 seconds from now")]
    [InlineData(59, "59 seconds from now")]
    [InlineData(60, "a minute from now")]
    public void SecondsFromNow(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Future);

    /// <summary>
    /// Tests the humanization of minutes ago.
    /// </summary>
    /// <param name="minutes">The number of minutes.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "a minute ago")]
    [InlineData(10, "10 minutes ago")]
    [InlineData(44, "44 minutes ago")]
    [InlineData(45, "45 minutes ago")]
    [InlineData(59, "59 minutes ago")]
    [InlineData(60, "an hour ago")]
    [InlineData(119, "an hour ago")]
    [InlineData(120, "2 hours ago")]
    public void MinutesAgo(int minutes, string expected) =>
        DateHumanize.Verify(expected, minutes, TimeUnit.Minute, Tense.Past);

    /// <summary>
    /// Tests the humanization of minutes from now.
    /// </summary>
    /// <param name="minutes">The number of minutes.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "a minute from now")]
    [InlineData(10, "10 minutes from now")]
    [InlineData(44, "44 minutes from now")]
    [InlineData(45, "45 minutes from now")]
    [InlineData(119, "an hour from now")]
    [InlineData(120, "2 hours from now")]
    public void MinutesFromNow(int minutes, string expected) =>
        DateHumanize.Verify(expected, minutes, TimeUnit.Minute, Tense.Future);

    /// <summary>
    /// Tests the humanization of hours ago.
    /// </summary>
    /// <param name="hours">The number of hours.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "an hour ago")]
    [InlineData(10, "10 hours ago")]
    [InlineData(23, "23 hours ago")]
    [InlineData(24, "yesterday")]
    public void HoursAgo(int hours, string expected) =>
        DateHumanize.Verify(expected, hours, TimeUnit.Hour, Tense.Past);

    /// <summary>
    /// Tests the humanization of hours from now.
    /// </summary>
    /// <param name="hours">The number of hours.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "an hour from now")]
    [InlineData(10, "10 hours from now")]
    [InlineData(23, "23 hours from now")]
    [InlineData(24, "tomorrow")]
    public void HoursFromNow(int hours, string expected) =>
        DateHumanize.Verify(expected, hours, TimeUnit.Hour, Tense.Future);

    /// <summary>
    /// Tests the humanization of hours from now when not tomorrow.
    /// </summary>
    /// <param name="hours">The number of hours.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(38, "tomorrow")]
    [InlineData(40, "2 days from now")]
    public void HoursFromNowNotTomorrow(int hours, string expected)
    {
        //Only test with injected date, as results are dependent on time of day
        var utcNow = new DateTime(2014, 6, 28, 9, 58, 22, DateTimeKind.Utc);
        var now = new DateTime(2014, 6, 28, 9, 58, 22, DateTimeKind.Local);

        DateHumanize.Verify(expected, hours, TimeUnit.Hour, Tense.Future, null, null, now, utcNow);
    }

    /// <summary>
    /// Tests the humanization of days ago.
    /// </summary>
    /// <param name="days">The number of days.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "yesterday")]
    [InlineData(10, "10 days ago")]
    [InlineData(27, "27 days ago")]
    [InlineData(32, "one month ago")]
    public void DaysAgo(int days, string expected) =>
        DateHumanize.Verify(expected, days, TimeUnit.Day, Tense.Past);

    /// <summary>
    /// Tests the humanization of days from now.
    /// </summary>
    /// <param name="days">The number of days.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "tomorrow")]
    [InlineData(10, "10 days from now")]
    [InlineData(27, "27 days from now")]
    [InlineData(32, "one month from now")]
    public void DaysFromNow(int days, string expected) =>
        DateHumanize.Verify(expected, days, TimeUnit.Day, Tense.Future);

    /// <summary>
    /// Tests the humanization of months ago.
    /// </summary>
    /// <param name="months">The number of months.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "one month ago")]
    [InlineData(10, "10 months ago")]
    [InlineData(11, "11 months ago")]
    [InlineData(12, "one year ago")]
    public void MonthsAgo(int months, string expected) =>
        DateHumanize.Verify(expected, months, TimeUnit.Month, Tense.Past);

    /// <summary>
    /// Tests the humanization of months from now.
    /// </summary>
    /// <param name="months">The number of months.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "one month from now")]
    [InlineData(10, "10 months from now")]
    [InlineData(11, "11 months from now")]
    [InlineData(12, "one year from now")]
    public void MonthsFromNow(int months, string expected) =>
        DateHumanize.Verify(expected, months, TimeUnit.Month, Tense.Future);

    /// <summary>
    /// Tests the humanization of years ago.
    /// </summary>
    /// <param name="years">The number of years.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "one year ago")]
    [InlineData(2, "2 years ago")]
    public void YearsAgo(int years, string expected) =>
        DateHumanize.Verify(expected, years, TimeUnit.Year, Tense.Past);

    /// <summary>
    /// Tests the humanization of years from now.
    /// </summary>
    /// <param name="years">The number of years.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "one year from now")]
    [InlineData(2, "2 years from now")]
    public void YearsFromNow(int years, string expected) =>
        DateHumanize.Verify(expected, years, TimeUnit.Year, Tense.Future);

    /// <summary>
    /// Tests the humanization of "now".
    /// </summary>
    [Fact]
    public void Now() =>
        DateHumanize.Verify("now", 0, TimeUnit.Year, Tense.Future);

    /// <summary>
    /// Tests the humanization of a null DateTime.
    /// </summary>
    public void Never()
    {
        DateTime? never = null;
        Assert.Equal("never", never.Humanize());
    }

    /// <summary>
    /// Tests the humanization of a nullable DateTime.
    /// </summary>
    public void Nullable_ExpectSame()
    {
        DateTime? never = new DateTime(2015, 12, 7, 9, 0, 0);

        Assert.Equal(never.Value.Humanize(), never.Humanize());
    }

    /// <summary>
    /// Tests the ability to specify culture explicitly for humanization.
    /// </summary>
    /// <param name="unit">The time unit value.</param>
    /// <param name="timeUnit">The time unit type.</param>
    /// <param name="tense">The tense of the time.</param>
    /// <param name="culture">The culture to use for humanization.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, TimeUnit.Year, Tense.Future, "en-US", "one year from now")]
    [InlineData(40, TimeUnit.Second, Tense.Past, "ru-RU", "40 секунд назад")]
    [InlineData(2, TimeUnit.Day, Tense.Past, "sv-SE", "för 2 dagar sedan")]
    public void CanSpecifyCultureExplicitly(int unit, TimeUnit timeUnit, Tense tense, string culture, string expected) =>
        DateHumanize.Verify(expected, unit, timeUnit, tense, culture: new(culture));
}