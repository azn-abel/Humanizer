namespace lt;

/// <summary>
/// Contains tests for the DateHumanize functionality in the Lithuanian culture.
/// </summary>
[UseCulture("lt")]
public class DateHumanizeTests
{
    /// <summary>
    /// Tests the humanization of the current date and time.
/// </summary>
    [Fact]
    public void Now() =>
        DateHumanize.Verify("dabar", 0, TimeUnit.Millisecond, Tense.Past);
}