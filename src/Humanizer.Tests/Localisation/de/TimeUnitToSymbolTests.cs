namespace de;

/// <summary>
/// Contains tests for converting time units to their corresponding symbols.
/// </summary>
[UseCulture("de-DE")]
public class TimeUnitToSymbolTests
{
    /// <summary>
    /// Tests the <see cref="TimeUnit.ToSymbol"/> method to ensure it returns the correct symbol for each time unit.
    /// </summary>
    /// <param name="unit">The time unit to convert to a symbol.</param>
    /// <param name="expected">The expected symbol for the given time unit.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(TimeUnit.Millisecond, "ms")]
    [InlineData(TimeUnit.Second, "s")]
    [InlineData(TimeUnit.Minute, "min")]
    [InlineData(TimeUnit.Hour, "h")]
    [InlineData(TimeUnit.Day, "d")]
    [InlineData(TimeUnit.Week, "Woche")]
    [InlineData(TimeUnit.Month, "M")]
    [InlineData(TimeUnit.Year, "a")]
    public void ToSymbol(TimeUnit unit, string expected) =>
        Assert.Equal(expected, unit.ToSymbol());
}