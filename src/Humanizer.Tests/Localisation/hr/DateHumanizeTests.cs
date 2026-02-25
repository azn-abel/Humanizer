namespace hr;

/// <summary>
/// Contains tests for humanizing date and time in the Croatian language.
/// </summary>
[UseCulture("hr-HR")]
public class DateHumanizeTests
{
    /// <summary>
    /// Tests the humanization of years ago in Croatian.
    /// </summary>
    /// <param name="years">The number of years ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(-22, "prije 22 godine")]
    [InlineData(-5, "prije 5 godina")]
    [InlineData(-4, "prije 4 godine")]
    [InlineData(-2, "prije 2 godine")]
    [InlineData(-1, "prije godinu dana")]
    public void YearsAgo(int years, string expected) =>
        DateHumanize.Verify(expected, years, TimeUnit.Year, Tense.Past);

    /// <summary>
    /// Tests the humanization of years from now in Croatian.
    /// </summary>
    /// <param name="years">The number of years from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(5, "za 5 godina")]
    [InlineData(4, "za 4 godine")]
    [InlineData(3, "za 3 godine")]
    [InlineData(2, "za 2 godine")]
    [InlineData(1, "za godinu dana")]
    public void YearsFromNow(int years, string expected) =>
        DateHumanize.Verify(expected, years, TimeUnit.Year, Tense.Future);

    /// <summary>
    /// Tests the humanization of months ago in Croatian.
    /// </summary>
    /// <param name="months">The number of months ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(-8, "prije 8 mjeseci")]
    [InlineData(-5, "prije 5 mjeseci")]
    [InlineData(-4, "prije 4 mjeseca")]
    [InlineData(-3, "prije 3 mjeseca")]
    [InlineData(-2, "prije 2 mjeseca")]
    [InlineData(-1, "prije mjesec dana")]
    public void MonthsAgo(int months, string expected) =>
        DateHumanize.Verify(expected, months, TimeUnit.Month, Tense.Past);

    /// <summary>
    /// Tests the humanization of months from now in Croatian.
    /// </summary>
    /// <param name="months">The number of months from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(5, "za 5 mjeseci")]
    [InlineData(4, "za 4 mjeseca")]
    [InlineData(2, "za 2 mjeseca")]
    [InlineData(1, "za mjesec dana")]
    public void MonthsFromNow(int months, string expected) =>
        DateHumanize.Verify(expected, months, TimeUnit.Month, Tense.Future);

    /// <summary>
    /// Tests the humanization of days ago in Croatian.
    /// </summary>
    /// <param name="days">The number of days ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(-24, "prije 24 dana")]
    [InlineData(-22, "prije 22 dana")]
    [InlineData(-10, "prije 10 dana")]
    [InlineData(-5, "prije 5 dana")]
    [InlineData(-4, "prije 4 dana")]
    [InlineData(-3, "prije 3 dana")]
    [InlineData(-2, "prije 2 dana")]
    [InlineData(-1, "jučer")]
    public void DaysAgo(int days, string expected) =>
        DateHumanize.Verify(expected, days, TimeUnit.Day, Tense.Past);

    /// <summary>
    /// Tests the humanization of days from now in Croatian.
    /// </summary>
    /// <param name="days">The number of days from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(10, "za 10 dana")]
    [InlineData(5, "za 5 dana")]
    [InlineData(1, "sutra")]
    public void DaysFromNow(int days, string expected) =>
        DateHumanize.Verify(expected, days, TimeUnit.Day, Tense.Future);

    /// <summary>
    /// Tests the humanization of hours ago in Croatian.
    /// </summary>
    /// <param name="hours">The number of hours ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(-10, "prije 10 sati")]
    [InlineData(-5, "prije 5 sati")]
    [InlineData(-4, "prije 4 sata")]
    [InlineData(-3, "prije 3 sata")]
    [InlineData(-2, "prije 2 sata")]
    [InlineData(-1, "prije sat vremena")]
    public void HoursAgo(int hours, string expected) =>
        DateHumanize.Verify(expected, hours, TimeUnit.Hour, Tense.Past);

    /// <summary>
    /// Tests the humanization of hours from now in Croatian.
    /// </summary>
    /// <param name="hours">The number of hours from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(5, "za 5 sati")]
    [InlineData(4, "za 4 sata")]
    [InlineData(3, "za 3 sata")]
    [InlineData(2, "za 2 sata")]
    [InlineData(1, "za sat vremena")]
    public void HoursFromNow(int hours, string expected) =>
        DateHumanize.Verify(expected, hours, TimeUnit.Hour, Tense.Future);

    /// <summary>
    /// Tests the humanization of minutes ago in Croatian.
    /// </summary>
    /// <param name="minutes">The number of minutes ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(-10, "prije 10 minuta")]
    [InlineData(-5, "prije 5 minuta")]
    [InlineData(-4, "prije 4 minute")]
    [InlineData(-3, "prije 3 minute")]
    [InlineData(-2, "prije 2 minute")]
    [InlineData(-1, "prije jedne minute")]
    public void MinutesAgo(int minutes, string expected) =>
        DateHumanize.Verify(expected, minutes, TimeUnit.Minute, Tense.Past);

    /// <summary>
    /// Tests the humanization of minutes from now in Croatian.
    /// </summary>
    /// <param name="minutes">The number of minutes from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(5, "za 5 minuta")]
    [InlineData(4, "za 4 minute")]
    [InlineData(3, "za 3 minute")]
    [InlineData(2, "za 2 minute")]
    [InlineData(1, "za jednu minutu")]
    public void MinutesFromNow(int minutes, string expected) =>
        DateHumanize.Verify(expected, minutes, TimeUnit.Minute, Tense.Future);

    /// <summary>
    /// Tests the humanization of seconds ago in Croatian.
    /// </summary>
    /// <param name="seconds">The number of seconds ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(-10, "prije 10 sekundi")]
    [InlineData(-5, "prije 5 sekundi")]
    [InlineData(-4, "prije 4 sekunde")]
    [InlineData(-3, "prije 3 sekunde")]
    [InlineData(-2, "prije 2 sekunde")]
    [InlineData(-1, "prije jedne sekunde")]
    public void SecondsAgo(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Past);

    /// <summary>
    /// Tests the humanization of seconds from now in Croatian.
    /// </summary>
    /// <param name="seconds">The number of seconds from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(10, "za 10 sekundi")]
    [InlineData(5, "za 5 sekundi")]
    [InlineData(4, "za 4 sekunde")]
    [InlineData(3, "za 3 sekunde")]
    [InlineData(2, "za 2 sekunde")]
    [InlineData(1, "za jednu sekundu")]
    public void SecondsFromNow(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Future);
}