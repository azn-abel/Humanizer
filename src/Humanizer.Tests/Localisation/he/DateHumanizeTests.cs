namespace he;

/// <summary>
/// Tests for the DateHumanize functionality in the Hebrew culture.
/// </summary>
[UseCulture("he")]
public class DateHumanizeTests
{
    /// <summary>
    /// Verifies the humanized string for days ago based on the number of days provided.
    /// </summary>
    /// <param name="days">The number of days ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "אתמול")]
    [InlineData(2, "לפני יומיים")]
    [InlineData(3, "לפני 3 ימים")]
    [InlineData(11, "לפני 11 יום")]
    public void DaysAgo(int days, string expected) =>
        DateHumanize.Verify(expected, days, TimeUnit.Day, Tense.Past);

    /// <summary>
    /// Verifies the humanized string for hours ago based on the number of hours provided.
    /// </summary>
    /// <param name="hours">The number of hours ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "לפני שעתיים")]
    [InlineData(1, "לפני שעה")]
    [InlineData(3, "לפני 3 שעות")]
    [InlineData(11, "לפני 11 שעות")]
    public void HoursAgo(int hours, string expected) =>
        DateHumanize.Verify(expected, hours, TimeUnit.Hour, Tense.Past);

    /// <summary>
    /// Verifies the humanized string for minutes ago based on the number of minutes provided.
    /// </summary>
    /// <param name="minutes">The number of minutes ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "לפני 2 דקות")]
    [InlineData(1, "לפני דקה")]
    [InlineData(3, "לפני 3 דקות")]
    [InlineData(11, "לפני 11 דקות")]
    [InlineData(60, "לפני שעה")]
    public void MinutesAgo(int minutes, string expected) =>
        DateHumanize.Verify(expected, minutes, TimeUnit.Minute, Tense.Past);

    /// <summary>
    /// Verifies the humanized string for months ago based on the number of months provided.
    /// </summary>
    /// <param name="months">The number of months ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "לפני חודשיים")]
    [InlineData(1, "לפני חודש")]
    [InlineData(3, "לפני 3 חודשים")]
    [InlineData(11, "לפני 11 חודשים")]
    public void MonthsAgo(int months, string expected) =>
        DateHumanize.Verify(expected, months, TimeUnit.Month, Tense.Past);

    /// <summary>
    /// Verifies the humanized string for seconds ago based on the number of seconds provided.
    /// </summary>
    /// <param name="seconds">The number of seconds ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "לפני 2 שניות")]
    [InlineData(1, "לפני שנייה")]
    [InlineData(3, "לפני 3 שניות")]
    [InlineData(11, "לפני 11 שניות")]
    public void SecondsAgo(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Past);

    /// <summary>
    /// Verifies the humanized string for years ago based on the number of years provided.
    /// </summary>
    /// <param name="years">The number of years ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "לפני שנתיים")]
    [InlineData(1, "לפני שנה")]
    [InlineData(3, "לפני 3 שנים")]
    [InlineData(11, "לפני 11 שנה")]
    public void YearsAgo(int years, string expected) =>
        DateHumanize.Verify(expected, years, TimeUnit.Year, Tense.Past);

    /// <summary>
    /// Verifies the humanized string for days from now based on the number of days provided.
    /// </summary>
    /// <param name="days">The number of days from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "בעוד יומיים")]
    [InlineData(1, "מחר")]
    [InlineData(3, "בעוד 3 ימים")]
    [InlineData(11, "בעוד 11 יום")]
    public void DaysFromNow(int days, string expected) =>
        DateHumanize.Verify(expected, days, TimeUnit.Day, Tense.Future);

    /// <summary>
    /// Verifies the humanized string for months from now based on the number of months provided.
    /// </summary>
    /// <param name="months">The number of months from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "בעוד חודשיים")]
    [InlineData(1, "בעוד חודש")]
    [InlineData(10, "בעוד 10 חודשים")]
    [InlineData(11, "בעוד 11 חודשים")]
    public void MonthsFromNow(int months, string expected) =>
        DateHumanize.Verify(expected, months, TimeUnit.Month, Tense.Future);

    /// <summary>
    /// Verifies the humanized string for years from now based on the number of years provided.
    /// </summary>
    /// <param name="years">The number of years from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "בעוד שנתיים")]
    [InlineData(1, "בעוד שנה")]
    [InlineData(3, "בעוד 3 שנים")]
    [InlineData(11, "בעוד 11 שנה")]
    public void YearsFromNow(int years, string expected) =>
        DateHumanize.Verify(expected, years, TimeUnit.Year, Tense.Future);

    /// <summary>
    /// Verifies the humanized string for hours from now based on the number of hours provided.
    /// </summary>
    /// <param name="hours">The number of hours from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "בעוד שעתיים")]
    [InlineData(1, "בעוד שעה")]
    [InlineData(3, "בעוד 3 שעות")]
    [InlineData(11, "בעוד 11 שעות")]
    public void HoursFromNow(int hours, string expected) =>
        DateHumanize.Verify(expected, hours, TimeUnit.Hour, Tense.Future);

    /// <summary>
    /// Verifies the humanized string for minutes from now based on the number of minutes provided.
    /// </summary>
    /// <param name="minutes">The number of minutes from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "בעוד 2 דקות")]
    [InlineData(1, "בעוד דקה")]
    [InlineData(3, "בעוד 3 דקות")]
    [InlineData(11, "בעוד 11 דקות")]
    public void MinutesFromNow(int minutes, string expected) =>
        DateHumanize.Verify(expected, minutes, TimeUnit.Minute, Tense.Future);

    /// <summary>
    /// Verifies the humanized string for seconds from now based on the number of seconds provided.
    /// </summary>
    /// <param name="seconds">The number of seconds from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "בעוד 2 שניות")]
    [InlineData(1, "בעוד שנייה")]
    [InlineData(3, "בעוד 3 שניות")]
    [InlineData(11, "בעוד 11 שניות")]
    public void SecondsFromNow(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Future);
}