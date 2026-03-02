namespace mt;

/// <summary>
/// Contains tests for humanizing date and time in Maltese.
/// </summary>
[UseCulture("mt")]
public class DateHumanizeTests
{
    /// <summary>
    /// Tests the humanization of days ago in Maltese.
    /// </summary>
    /// <param name="days">The number of days ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(-3, "3 jiem ilu")]
    [InlineData(-2, "jumejn ilu")]
    [InlineData(-1, "il-bieraħ")]
    public void DaysAgo(int days, string expected) =>
        DateHumanize.Verify(expected, days, TimeUnit.Day, Tense.Past);

    /// <summary>
    /// Tests the humanization of days from now in Maltese.
    /// </summary>
    /// <param name="days">The number of days from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(3, "3 jiem oħra")]
    [InlineData(2, "pitgħada")]
    [InlineData(1, "għada")]
    public void DaysFromNow(int days, string expected) =>
        DateHumanize.Verify(expected, days, TimeUnit.Day, Tense.Future);

    /// <summary>
    /// Tests the humanization of hours ago in Maltese.
    /// </summary>
    /// <param name="hours">The number of hours ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(-3, "3 siegħat ilu")]
    [InlineData(-2, "sagħtejn ilu")]
    [InlineData(-1, "siegħa ilu")]
    public void HoursAgo(int hours, string expected) =>
        DateHumanize.Verify(expected, hours, TimeUnit.Hour, Tense.Past);

    /// <summary>
    /// Tests the humanization of hours from now in Maltese.
    /// </summary>
    /// <param name="hours">The number of hours from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(3, "3 siegħat oħra")]
    [InlineData(2, "sagħtejn oħra")]
    [InlineData(1, "siegħa oħra")]
    public void HoursFromNow(int hours, string expected) =>
        DateHumanize.Verify(expected, hours, TimeUnit.Hour, Tense.Future);

    /// <summary>
    /// Tests the humanization of minutes ago in Maltese.
    /// </summary>
    /// <param name="minutes">The number of minutes ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(-3, "3 minuti ilu")]
    [InlineData(-2, "2 minuti ilu")]
    [InlineData(-1, "minuta ilu")]
    [InlineData(60, "siegħa ilu")]
    public void MinutesAgo(int minutes, string expected) =>
        DateHumanize.Verify(expected, minutes, TimeUnit.Minute, Tense.Past);

    /// <summary>
    /// Tests the humanization of minutes from now in Maltese.
    /// </summary>
    /// <param name="minutes">The number of minutes from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "2 minuti oħra")]
    [InlineData(1, "minuta oħra")]
    public void MinutesFromNow(int minutes, string expected) =>
        DateHumanize.Verify(expected, minutes, TimeUnit.Minute, Tense.Future);

    /// <summary>
    /// Tests the humanization of months ago in Maltese.
    /// </summary>
    /// <param name="months">The number of months ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(-3, "3 xhur ilu")]
    [InlineData(-2, "xahrejn ilu")]
    [InlineData(-1, "xahar ilu")]
    public void MonthsAgo(int months, string expected) =>
        DateHumanize.Verify(expected, months, TimeUnit.Month, Tense.Past);

    /// <summary>
    /// Tests the humanization of months from now in Maltese.
    /// </summary>
    /// <param name="months">The number of months from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(3, "3 xhur oħra")]
    [InlineData(2, "xahrejn oħra")]
    [InlineData(1, "xahar ieħor")]
    public void MonthsFromNow(int months, string expected) =>
        DateHumanize.Verify(expected, months, TimeUnit.Month, Tense.Future);

    /// <summary>
    /// Tests the humanization of seconds ago in Maltese.
    /// </summary>
    /// <param name="seconds">The number of seconds ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(-3, "3 sekondi ilu")]
    [InlineData(-1, "sekonda ilu")]
    public void SecondsAgo(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Past);

    /// <summary>
    /// Tests the humanization of seconds from now in Maltese.
    /// </summary>
    /// <param name="seconds">The number of seconds from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "2 sekondi oħra")]
    [InlineData(1, "sekonda oħra")]
    public void SecondsFromNow(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Future);

    /// <summary>
    /// Tests the humanization of years ago in Maltese.
    /// </summary>
    /// <param name="years">The number of years ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(-3, "3 snin ilu")]
    [InlineData(-2, "sentejn ilu")]
    [InlineData(-1, "sena ilu")]
    public void YearsAgo(int years, string expected) =>
        DateHumanize.Verify(expected, years, TimeUnit.Year, Tense.Past);

    /// <summary>
    /// Tests the humanization of years from now in Maltese.
    /// </summary>
    /// <param name="years">The number of years from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(3, "3 snin oħra")]
    [InlineData(2, "sentejn oħra")]
    [InlineData(1, "sena oħra")]
    public void YearsFromNow(int years, string expected) =>
        DateHumanize.Verify(expected, years, TimeUnit.Year, Tense.Future);

    /// <summary>
    /// Tests the humanization of the current time in Maltese.
    /// </summary>
    /// <param name="years">The number of years (should be 0 for now).</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(0, "issa")]
    public void Now(int years, string expected) =>
        DateHumanize.Verify(expected, years, TimeUnit.Year, Tense.Future);
}