namespace tr;

/// <summary>
/// Tests for the DateHumanize functionality in Turkish localization.
/// </summary>
[UseCulture("tr")]
public class DateHumanizeTests
{
    /// <summary>
    /// Tests the humanization of seconds ago.
    /// </summary>
    /// <param name="seconds">The number of seconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "bir saniye önce")]
    [InlineData(10, "10 saniye önce")]
    public void SecondsAgo(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Past);

    /// <summary>
    /// Tests the humanization of seconds from now.
    /// </summary>
    /// <param name="seconds">The number of seconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "bir saniye sonra")]
    [InlineData(10, "10 saniye sonra")]
    public void SecondsFromNow(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Future);

    /// <summary>
    /// Tests the humanization of minutes ago.
    /// </summary>
    /// <param name="minutes">The number of minutes.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "bir dakika önce")]
    [InlineData(10, "10 dakika önce")]
    [InlineData(60, "bir saat önce")]
    public void MinutesAgo(int minutes, string expected) =>
        DateHumanize.Verify(expected, minutes, TimeUnit.Minute, Tense.Past);

    /// <summary>
    /// Tests the humanization of minutes from now.
    /// </summary>
    /// <param name="minutes">The number of minutes.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "bir dakika sonra")]
    [InlineData(10, "10 dakika sonra")]
    public void MinutesFromNow(int minutes, string expected) =>
        DateHumanize.Verify(expected, minutes, TimeUnit.Minute, Tense.Future);

    /// <summary>
    /// Tests the humanization of hours ago.
    /// </summary>
    /// <param name="hours">The number of hours.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "bir saat önce")]
    [InlineData(10, "10 saat önce")]
    public void HoursAgo(int hours, string expected) =>
        DateHumanize.Verify(expected, hours, TimeUnit.Hour, Tense.Past);

    /// <summary>
    /// Tests the humanization of hours from now.
    /// </summary>
    /// <param name="hours">The number of hours.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "bir saat sonra")]
    [InlineData(10, "10 saat sonra")]
    public void HoursFromNow(int hours, string expected) =>
        DateHumanize.Verify(expected, hours, TimeUnit.Hour, Tense.Future);

    /// <summary>
    /// Tests the humanization of days ago.
    /// </summary>
    /// <param name="days">The number of days.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "dün")]
    [InlineData(10, "10 gün önce")]
    public void DaysAgo(int days, string expected) =>
        DateHumanize.Verify(expected, days, TimeUnit.Day, Tense.Past);

    /// <summary>
    /// Tests the humanization of days from now.
    /// </summary>
    /// <param name="days">The number of days.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "yarın")]
    [InlineData(10, "10 gün sonra")]
    public void DaysFromNow(int days, string expected) =>
        DateHumanize.Verify(expected, days, TimeUnit.Day, Tense.Future);

    /// <summary>
    /// Tests the humanization of months ago.
    /// </summary>
    /// <param name="months">The number of months.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "bir ay önce")]
    [InlineData(10, "10 ay önce")]
    public void MonthsAgo(int months, string expected) =>
        DateHumanize.Verify(expected, months, TimeUnit.Month, Tense.Past);

    /// <summary>
    /// Tests the humanization of months from now.
    /// </summary>
    /// <param name="months">The number of months.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "bir ay sonra")]
    [InlineData(10, "10 ay sonra")]
    public void MonthsFromNow(int months, string expected) =>
        DateHumanize.Verify(expected, months, TimeUnit.Month, Tense.Future);

    /// <summary>
    /// Tests the humanization of years ago.
    /// </summary>
    /// <param name="years">The number of years.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "bir yıl önce")]
    [InlineData(2, "2 yıl önce")]
    public void YearsAgo(int years, string expected) =>
        DateHumanize.Verify(expected, years, TimeUnit.Year, Tense.Past);

    /// <summary>
    /// Tests the humanization of years from now.
    /// </summary>
    /// <param name="years">The number of years.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "bir yıl sonra")]
    [InlineData(2, "2 yıl sonra")]
    public void YearsFromNow(int years, string expected) =>
        DateHumanize.Verify(expected, years, TimeUnit.Year, Tense.Future);

    /// <summary>
    /// Tests the humanization of the current time.
    /// </summary>
    [Fact]
    public void Now() =>
        DateHumanize.Verify("şimdi", 0, TimeUnit.Year, Tense.Future);
}