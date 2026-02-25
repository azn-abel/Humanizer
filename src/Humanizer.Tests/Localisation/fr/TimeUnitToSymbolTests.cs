namespace fr;

/// <summary>
/// Tests for converting time units to their corresponding symbols in French.
/// </summary>
[UseCulture("fr")]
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
    [InlineData(TimeUnit.Day, "j")]
    [InlineData(TimeUnit.Week, "semaine")]
    [InlineData(TimeUnit.Month, "mois")]
    [InlineData(TimeUnit.Year, "a")]
    public void ToSymbol(TimeUnit unit, string expected) =>
        Assert.Equal(expected, unit.ToSymbol());
}