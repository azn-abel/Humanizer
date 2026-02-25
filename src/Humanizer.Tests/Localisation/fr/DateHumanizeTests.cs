namespace fr;

/// <summary>
/// Tests for humanizing date and time in French.
/// </summary>
[UseCulture("fr")]
public class DateHumanizeTests
{
    /// <summary>
    /// Verifies the humanized string for seconds ago.
    /// </summary>
    /// <param name="seconds">The number of seconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "il y a une seconde")]
    [InlineData(2, "il y a 2 secondes")]
    [InlineData(10, "il y a 10 secondes")]
    public void SecondsAgo(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Past);

    /// <summary>
    /// Verifies the humanized string for seconds from now.
    /// </summary>
    /// <param name="seconds">The number of seconds.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "dans une seconde")]
    [InlineData(2, "dans 2 secondes")]
    [InlineData(10, "dans 10 secondes")]
    public void SecondsFromNow(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Future);

    /// <summary>
    /// Verifies the humanized string for minutes ago.
    /// </summary>
    /// <param name="minutes">The number of minutes.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "il y a une minute")]
    [InlineData(2, "il y a 2 minutes")]
    [InlineData(10, "il y a 10 minutes")]
    [InlineData(60, "il y a une heure")]
    public void MinutesAgo(int minutes, string expected) =>
        DateHumanize.Verify(expected, minutes, TimeUnit.Minute, Tense.Past);

    /// <summary>
    /// Verifies the humanized string for minutes from now.
    /// </summary>
    /// <param name="minutes">The number of minutes.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "dans une minute")]
    [InlineData(2, "dans 2 minutes")]
    [InlineData(10, "dans 10 minutes")]
    public void MinutesFromNow(int minutes, string expected) =>
        DateHumanize.Verify(expected, minutes, TimeUnit.Minute, Tense.Future);

    /// <summary>
    /// Verifies the humanized string for hours ago.
    /// </summary>
    /// <param name="hours">The number of hours.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "il y a une heure")]
    [InlineData(2, "il y a 2 heures")]
    [InlineData(10, "il y a 10 heures")]
    public void HoursAgo(int hours, string expected) =>
        DateHumanize.Verify(expected, hours, TimeUnit.Hour, Tense.Past);

    /// <summary>
    /// Verifies the humanized string for hours from now.
    /// </summary>
    /// <param name="hours">The number of hours.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "dans une heure")]
    [InlineData(2, "dans 2 heures")]
    [InlineData(10, "dans 10 heures")]
    public void HoursFromNow(int hours, string expected) =>
        DateHumanize.Verify(expected, hours, TimeUnit.Hour, Tense.Future);

    /// <summary>
    /// Verifies the humanized string for days ago.
    /// </summary>
    /// <param name="days">The number of days.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "hier")]
    [InlineData(2, "avant-hier")]
    [InlineData(10, "il y a 10 jours")]
    public void DaysAgo(int days, string expected) =>
        DateHumanize.Verify(expected, days, TimeUnit.Day, Tense.Past);

    /// <summary>
    /// Verifies the humanized string for days from now.
    /// </summary>
    /// <param name="days">The number of days.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "demain")]
    [InlineData(2, "après-demain")]
    [InlineData(10, "dans 10 jours")]
    public void DaysFromNow(int days, string expected) =>
        DateHumanize.Verify(expected, days, TimeUnit.Day, Tense.Future);

    /// <summary>
    /// Verifies the humanized string for months ago.
    /// </summary>
    /// <param name="months">The number of months.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "il y a un mois")]
    [InlineData(2, "il y a 2 mois")]
    [InlineData(10, "il y a 10 mois")]
    public void MonthsAgo(int months, string expected) =>
        DateHumanize.Verify(expected, months, TimeUnit.Month, Tense.Past);

    /// <summary>
    /// Verifies the humanized string for months from now.
    /// </summary>
    /// <param name="months">The number of months.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "dans un mois")]
    [InlineData(2, "dans 2 mois")]
    [InlineData(10, "dans 10 mois")]
    public void MonthsFromNow(int months, string expected) =>
        DateHumanize.Verify(expected, months, TimeUnit.Month, Tense.Future);

    /// <summary>
    /// Verifies the humanized string for years ago.
    /// </summary>
    /// <param name="years">The number of years.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "il y a un an")]
    [InlineData(2, "il y a 2 ans")]
    public void YearsAgo(int years, string expected) =>
        DateHumanize.Verify(expected, years, TimeUnit.Year, Tense.Past);

    /// <summary>
    /// Verifies the humanized string for years from now.
    /// </summary>
    /// <param name="years">The number of years.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "dans un an")]
    [InlineData(2, "dans 2 ans")]
    public void YearsFromNow(int years, string expected) =>
        DateHumanize.Verify(expected, years, TimeUnit.Year, Tense.Future);
}