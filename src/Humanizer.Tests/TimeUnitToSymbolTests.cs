[UseCulture("en-US")]
/// <summary>
/// Unit tests for converting time units to their corresponding symbols.
/// </summary>
public class TimeUnitToSymbolTests
{
    /// <summary>
    /// Tests the <see cref="TimeUnit.ToSymbol"/> method to ensure it returns the correct symbol for each time unit.
    /// </summary>
    /// <param name="unit">The time unit to convert to a symbol.</param>
    /// <param name="expected">The expected symbol for the given time unit.</param>
    [Theory]
    [InlineData(TimeUnit.Millisecond, "ms")]
    [InlineData(TimeUnit.Second, "s")]
    [InlineData(TimeUnit.Minute, "min")]
    [InlineData(TimeUnit.Hour, "h")]
    [InlineData(TimeUnit.Day, "d")]
    [InlineData(TimeUnit.Week, "week")]
    [InlineData(TimeUnit.Month, "mo")]
    [InlineData(TimeUnit.Year, "y")]
    public void ToSymbol(TimeUnit unit, string expected) =>
        Assert.Equal(expected, unit.ToSymbol());
}