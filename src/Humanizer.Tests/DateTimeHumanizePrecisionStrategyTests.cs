[UseCulture("en-US")]
/// <summary>
/// Tests for the <see cref="DateHumanize"/> class, specifically for the precision strategy of humanizing date and time.
/// </summary>
public class DateTimeHumanizePrecisionStrategyTests
{
    /// <summary>
    /// The default precision used for humanizing time.
    /// </summary>
    const double DefaultPrecision = .75;

    /// <summary>
    /// Tests the humanization of milliseconds ago.
    /// </summary>
    /// <param name="milliseconds">The number of milliseconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "now")]
    [InlineData(749, "now")]
    [InlineData(750, "one second ago")]
    [InlineData(1000, "one second ago")]
    [InlineData(1749, "one second ago")]
    [InlineData(1750, "2 seconds ago")]
    public void MillisecondsAgo(int milliseconds, string expected) =>
        DateHumanize.Verify(expected, milliseconds, TimeUnit.Millisecond, Tense.Past, DefaultPrecision);

    /// <summary>
    /// Tests the humanization of milliseconds from now.
    /// </summary>
    /// <param name="milliseconds">The number of milliseconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "now")]
    [InlineData(749, "now")]
    [InlineData(750, "one second from now")]
    [InlineData(1000, "one second from now")]
    [InlineData(1749, "one second from now")]
    [InlineData(1750, "2 seconds from now")]
    public void MillisecondsFromNow(int milliseconds, string expected) =>
        DateHumanize.Verify(expected, milliseconds, TimeUnit.Millisecond, Tense.Future, DefaultPrecision);

    /// <summary>
    /// Tests the humanization of seconds ago.
    /// </summary>
    /// <param name="seconds">The number of seconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "one second ago")]
    [InlineData(10, "10 seconds ago")]
    [InlineData(44, "44 seconds ago")]
    [InlineData(45, "a minute ago")]
    [InlineData(60, "a minute ago")]
    [InlineData(104, "a minute ago")]
    [InlineData(105, "2 minutes ago")]
    [InlineData(120, "2 minutes ago")]
    public void SecondsAgo(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Past, DefaultPrecision);

    /// <summary>
    /// Tests the humanization of seconds from now.
    /// </summary>
    /// <param name="seconds">The number of seconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "one second from now")]
    [InlineData(10, "10 seconds from now")]
    [InlineData(44, "44 seconds from now")]
    [InlineData(45, "a minute from now")]
    [InlineData(60, "a minute from now")]
    [InlineData(104, "a minute from now")]
    [InlineData(105, "2 minutes from now")]
    [InlineData(120, "2 minutes from now")]
    public void SecondsFromNow(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Future, DefaultPrecision);

    /// <summary>
    /// Tests the humanization of minutes ago.
    /// </summary>
    /// <param name="minutes">The number of minutes.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "a minute ago")]
    [InlineData(10, "10 minutes ago")]
    [InlineData(44, "44 minutes ago")]
    [InlineData(45, "an hour ago")]
    [InlineData(60, "an hour ago")]
    [InlineData(104, "an hour ago")]
    [InlineData(105, "2 hours ago")]
    [InlineData(120, "2 hours ago")]
    public void MinutesAgo(int minutes, string expected) =>
        DateHumanize.Verify(expected, minutes, TimeUnit.Minute, Tense.Past, DefaultPrecision);

    /// <summary>
    /// Tests the humanization of minutes from now.
    /// </summary>
    /// <param name="minutes">The number of minutes.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "a minute from now")]
    [InlineData(10, "10 minutes from now")]
    [InlineData(44, "44 minutes from now")]
    [InlineData(45, "an hour from now")]
    [InlineData(60, "an hour from now")]
    [InlineData(104, "an hour from now")]
    [InlineData(105, "2 hours from now")]
    [InlineData(120, "2 hours from now")]
    public void MinutesFromNow(int minutes, string expected) =>
        DateHumanize.Verify(expected, minutes, TimeUnit.Minute, Tense.Future, DefaultPrecision);

    /// <summary>
    /// Tests the humanization of hours ago.
    /// </summary>
    /// <param name="hours">The number of hours.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "an hour ago")]
    [InlineData(10, "10 hours ago")]
    [InlineData(17, "17 hours ago")]
    [InlineData(18, "yesterday")]
    [InlineData(24, "yesterday")]
    [InlineData(41, "yesterday")]
    [InlineData(42, "2 days ago")]
    [InlineData(48, "2 days ago")]
    [InlineData(60, "2 days ago")]
    public void HoursAgo(int hours, string expected) =>
        DateHumanize.Verify(expected, hours, TimeUnit.Hour, Tense.Past, DefaultPrecision);

    /// <summary>
    /// Tests the humanization of hours from now.
    /// </summary>
    /// <param name="hours">The number of hours.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "an hour from now")]
    [InlineData(10, "10 hours from now")]
    [InlineData(18, "tomorrow")]
    [InlineData(24, "tomorrow")]
    [InlineData(41, "tomorrow")]
    [InlineData(42, "2 days from now")]
    [InlineData(48, "2 days from now")]
    [InlineData(60, "2 days from now")]
    public void HoursFromNow(int hours, string expected) =>
        DateHumanize.Verify(expected, hours, TimeUnit.Hour, Tense.Future, DefaultPrecision);

    /// <summary>
    /// Tests the humanization of days ago.
    /// </summary>
    /// <param name="days">The number of days.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "yesterday")]
    [InlineData(10, "10 days ago")]
    [InlineData(20, "20 days ago")]
    [InlineData(22, "22 days ago")]
    [InlineData(23, "one month ago")]
    [InlineData(31, "one month ago")]
    [InlineData(43, "one month ago")]
    [InlineData(53, "2 months ago")]
    public void DaysAgo(int days, string expected) =>
        DateHumanize.Verify(expected, days, TimeUnit.Day, Tense.Past, DefaultPrecision);

    /// <summary>
    /// Tests the humanization of days from now.
    /// </summary>
    /// <param name="days">The number of days.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "tomorrow")]
    [InlineData(10, "10 days from now")]
    [InlineData(20, "20 days from now")]
    [InlineData(22, "22 days from now")]
    [InlineData(23, "one month from now")]
    [InlineData(31, "one month from now")]
    [InlineData(43, "one month from now")]
    [InlineData(53, "2 months from now")]
    public void DaysFromNow(int days, string expected) =>
        DateHumanize.Verify(expected, days, TimeUnit.Day, Tense.Future, DefaultPrecision);

    /// <summary>
    /// Tests the humanization of months ago.
    /// </summary>
    /// <param name="months">The number of months.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "one month ago")]
    [InlineData(8, "8 months ago")]
    [InlineData(9, "one year ago")]
    [InlineData(12, "one year ago")]
    [InlineData(19, "one year ago")]
    [InlineData(21, "2 years ago")]
    [InlineData(24, "2 years ago")]
    public void MonthsAgo(int months, string expected) =>
        DateHumanize.Verify(expected, months, TimeUnit.Month, Tense.Past, DefaultPrecision);

    /// <summary>
    /// Tests the humanization of months from now.
    /// </summary>
    /// <param name="months">The number of months.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "one month from now")]
    [InlineData(8, "8 months from now")]
    [InlineData(9, "one year from now")]
    [InlineData(12, "one year from now")]
    [InlineData(19, "one year from now")]
    [InlineData(21, "2 years from now")]
    [InlineData(24, "2 years from now")]
    public void MonthsFromNow(int months, string expected) =>
        DateHumanize.Verify(expected, months, TimeUnit.Month, Tense.Future, DefaultPrecision);

    /// <summary>
    /// Tests the humanization of years ago.
    /// </summary>
    /// <param name="years">The number of years.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "one year ago")]
    [InlineData(2, "2 years ago")]
    public void YearsAgo(int years, string expected) =>
        DateHumanize.Verify(expected, years, TimeUnit.Year, Tense.Past, DefaultPrecision);

    /// <summary>
    /// Tests the humanization of years from now.
    /// </summary>
    /// <param name="years">The number of years.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "one year from now")]
    [InlineData(2, "2 years from now")]
    public void YearsFromNow(int years, string expected) =>
        DateHumanize.Verify(expected, years, TimeUnit.Year, Tense.Future, DefaultPrecision);
}