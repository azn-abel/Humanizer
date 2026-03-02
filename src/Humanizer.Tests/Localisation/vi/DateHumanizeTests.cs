namespace vi;

/// <summary>
/// Tests for humanizing date and time in Vietnamese.
/// </summary>
[UseCulture("vi")]
public class DateHumanizeTests
{
    /// <summary>
    /// Verifies the humanized string for seconds ago.
    /// </summary>
    /// <param name="seconds">The number of seconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "cách đây một giây")]
    [InlineData(10, "cách đây 10 giây")]
    public void SecondsAgo(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Past);

    /// <summary>
    /// Verifies the humanized string for seconds from now.
    /// </summary>
    /// <param name="seconds">The number of seconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "một giây nữa")]
    [InlineData(10, "10 giây nữa")]
    public void SecondsFromNow(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Future);

    /// <summary>
    /// Verifies the humanized string for minutes ago.
    /// </summary>
    /// <param name="minutes">The number of minutes.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "cách đây một phút")]
    [InlineData(10, "cách đây 10 phút")]
    public void MinutesAgo(int minutes, string expected) =>
        DateHumanize.Verify(expected, minutes, TimeUnit.Minute, Tense.Past);

    /// <summary>
    /// Verifies the humanized string for minutes from now.
    /// </summary>
    /// <param name="minutes">The number of minutes.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "một phút nữa")]
    [InlineData(10, "10 phút nữa")]
    public void MinutesFromNow(int minutes, string expected) =>
        DateHumanize.Verify(expected, minutes, TimeUnit.Minute, Tense.Future);

    /// <summary>
    /// Verifies the humanized string for hours ago.
    /// </summary>
    /// <param name="hours">The number of hours.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "cách đây một tiếng")]
    [InlineData(10, "cách đây 10 tiếng")]
    public void HoursAgo(int hours, string expected) =>
        DateHumanize.Verify(expected, hours, TimeUnit.Hour, Tense.Past);

    /// <summary>
    /// Verifies the humanized string for hours from now.
    /// </summary>
    /// <param name="hours">The number of hours.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "một tiếng nữa")]
    [InlineData(10, "10 tiếng nữa")]
    public void HoursFromNow(int hours, string expected) =>
        DateHumanize.Verify(expected, hours, TimeUnit.Hour, Tense.Future);

    /// <summary>
    /// Verifies the humanized string for days ago.
    /// </summary>
    /// <param name="days">The number of days.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "hôm qua")]
    [InlineData(10, "cách đây 10 ngày")]
    public void DaysAgo(int days, string expected) =>
        DateHumanize.Verify(expected, days, TimeUnit.Day, Tense.Past);

    /// <summary>
    /// Verifies the humanized string for days from now.
    /// </summary>
    /// <param name="days">The number of days.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "ngày mai")]
    [InlineData(10, "10 ngày nữa")]
    public void DaysFromNow(int days, string expected) =>
        DateHumanize.Verify(expected, days, TimeUnit.Day, Tense.Future);

    /// <summary>
    /// Verifies the humanized string for months ago.
    /// </summary>
    /// <param name="months">The number of months.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "cách đây một tháng")]
    [InlineData(10, "cách đây 10 tháng")]
    public void MonthsAgo(int months, string expected) =>
        DateHumanize.Verify(expected, months, TimeUnit.Month, Tense.Past);

    /// <summary>
    /// Verifies the humanized string for months from now.
    /// </summary>
    /// <param name="months">The number of months.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "một tháng nữa")]
    [InlineData(10, "10 tháng nữa")]
    public void MonthsFromNow(int months, string expected) =>
        DateHumanize.Verify(expected, months, TimeUnit.Month, Tense.Future);

    /// <summary>
    /// Verifies the humanized string for years ago.
    /// </summary>
    /// <param name="years">The number of years.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "cách đây một năm")]
    [InlineData(2, "cách đây 2 năm")]
    public void YearsAgo(int years, string expected) =>
        DateHumanize.Verify(expected, years, TimeUnit.Year, Tense.Past);

    /// <summary>
    /// Verifies the humanized string for years from now.
    /// </summary>
    /// <param name="years">The number of years.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "một năm nữa")]
    [InlineData(2, "2 năm nữa")]
    public void YearsFromNow(int years, string expected) =>
        DateHumanize.Verify(expected, years, TimeUnit.Year, Tense.Future);
}