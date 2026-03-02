namespace @is;

/// <summary>
/// Contains unit tests for the DateHumanize functionality in the Icelandic culture.
/// </summary>
[UseCulture("is")]
public class DateHumanizeTests
{
    /// <summary>
    /// Tests the humanization of days ago in Icelandic.
    /// </summary>
    /// <param name="days">The number of days ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "fyrir 2 dögum")]
    [InlineData(1, "í gær")]
    public void DaysAgo(int days, string expected) =>
        DateHumanize.Verify(expected, days, TimeUnit.Day, Tense.Past);

    /// <summary>
    /// Tests the humanization of days from now in Icelandic.
    /// </summary>
    /// <param name="days">The number of days from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "eftir 2 daga")]
    [InlineData(1, "á morgun")]
    public void DaysFromNow(int days, string expected) =>
        DateHumanize.Verify(expected, days, TimeUnit.Day, Tense.Future);

    /// <summary>
    /// Tests the humanization of hours ago in Icelandic.
    /// </summary>
    /// <param name="hours">The number of hours ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "fyrir 2 klukkustundum")]
    [InlineData(1, "fyrir einni klukkustund")]
    public void HoursAgo(int hours, string expected) =>
        DateHumanize.Verify(expected, hours, TimeUnit.Hour, Tense.Past);

    /// <summary>
    /// Tests the humanization of hours from now in Icelandic.
    /// </summary>
    /// <param name="hours">The number of hours from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "eftir 2 klukkustundir")]
    [InlineData(1, "eftir eina klukkustund")]
    public void HoursFromNow(int hours, string expected) =>
        DateHumanize.Verify(expected, hours, TimeUnit.Hour, Tense.Future);

    /// <summary>
    /// Tests the humanization of minutes ago in Icelandic.
    /// </summary>
    /// <param name="minutes">The number of minutes ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(-2, "fyrir 2 mínútum")]
    [InlineData(-1, "fyrir einni mínútu")]
    [InlineData(60, "fyrir einni klukkustund")]
    public void MinutesAgo(int minutes, string expected) =>
        DateHumanize.Verify(expected, minutes, TimeUnit.Minute, Tense.Past);

    /// <summary>
    /// Tests the humanization of minutes from now in Icelandic.
    /// </summary>
    /// <param name="minutes">The number of minutes from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "eftir 2 mínútur")]
    [InlineData(1, "eftir eina mínútu")]
    [InlineData(10, "eftir 10 mínútur")]
    [InlineData(59, "eftir 59 mínútur")]
    [InlineData(60, "eftir eina klukkustund")]
    public void MinutesFromNow(int minutes, string expected) =>
        DateHumanize.Verify(expected, minutes, TimeUnit.Minute, Tense.Future);

    /// <summary>
    /// Tests the humanization of months ago in Icelandic.
    /// </summary>
    /// <param name="months">The number of months ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "fyrir 2 mánuðum")]
    [InlineData(1, "fyrir einum mánuði")]
    public void MonthsAgo(int months, string expected) =>
        DateHumanize.Verify(expected, months, TimeUnit.Month, Tense.Past);

    /// <summary>
    /// Tests the humanization of months from now in Icelandic.
    /// </summary>
    /// <param name="months">The number of months from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "eftir 2 mánuði")]
    [InlineData(1, "eftir einn mánuð")]
    public void MonthsFromNow(int months, string expected) =>
        DateHumanize.Verify(expected, months, TimeUnit.Month, Tense.Future);

    /// <summary>
    /// Tests the humanization of seconds ago in Icelandic.
    /// </summary>
    /// <param name="seconds">The number of seconds ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "fyrir 2 sekúndum")]
    [InlineData(1, "fyrir einni sekúndu")]
    public void SecondsAgo(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Past);

    /// <summary>
    /// Tests the humanization of seconds from now in Icelandic.
    /// </summary>
    /// <param name="seconds">The number of seconds from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "eftir 2 sekúndur")]
    [InlineData(1, "eftir eina sekúndu")]
    public void SecondsFromNow(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Future);

    /// <summary>
    /// Tests the humanization of years ago in Icelandic.
    /// </summary>
    /// <param name="years">The number of years ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "fyrir 2 árum")]
    [InlineData(1, "fyrir einu ári")]
    [InlineData(20, "fyrir 20 árum")]
    [InlineData(30, "fyrir 30 árum")]
    public void YearsAgo(int years, string expected) =>
        DateHumanize.Verify(expected, years, TimeUnit.Year, Tense.Past);

    /// <summary>
    /// Tests the humanization of years from now in Icelandic.
    /// </summary>
    /// <param name="years">The number of years from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(2, "eftir 2 ár")]
    [InlineData(1, "eftir eitt ár")]
    public void YearsFromNow(int years, string expected) =>
        DateHumanize.Verify(expected, years, TimeUnit.Year, Tense.Future);

    /// <summary>
    /// Tests the humanization of the current moment in Icelandic.
    /// </summary>
    /// <param name="seconds">The number of seconds (should be 0 for now).</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(0, "núna")]
    public void RightNow(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Future);
}