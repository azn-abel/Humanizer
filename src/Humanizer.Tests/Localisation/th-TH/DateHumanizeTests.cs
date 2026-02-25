namespace thTH;

/// <summary>
/// Contains tests for humanizing date and time in the Thai culture.
/// </summary>
[UseCulture("th-TH")]
public class DateHumanizeTests
{
    /// <summary>
    /// Tests the humanization of seconds ago in Thai culture.
    /// </summary>
    /// <param name="seconds">The number of seconds to humanize.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "หนึ่งวินาทีที่แล้ว")]
    [InlineData(10, "10 วินาทีที่แล้ว")]
    [InlineData(59, "59 วินาทีที่แล้ว")]
    [InlineData(60, "หนึ่งนาทีที่แล้ว")]
    public void SecondsAgo(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Past);
}