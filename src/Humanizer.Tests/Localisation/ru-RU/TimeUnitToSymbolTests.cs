namespace ruRU;

/// <summary>
/// Contains tests for converting time units to their corresponding symbols in Russian.
/// </summary>
[UseCulture("ru-RU")]
public class TimeUnitToSymbolTests
{
    /// <summary>
    /// Tests the <see cref="TimeUnit.ToSymbol"/> method to ensure it returns the correct symbol for each time unit.
    /// </summary>
    /// <param name="unit">The time unit to convert to a symbol.</param>
    /// <param name="expected">The expected symbol for the given time unit.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(TimeUnit.Millisecond, "мс.")]
    [InlineData(TimeUnit.Second, "сек.")]
    [InlineData(TimeUnit.Minute, "мин.")]
    [InlineData(TimeUnit.Hour, "ч.")]
    [InlineData(TimeUnit.Day, "д.")]
    [InlineData(TimeUnit.Week, "нед.")]
    [InlineData(TimeUnit.Month, "мес.")]
    [InlineData(TimeUnit.Year, "г.")]
    public void ToSymbol(TimeUnit unit, string expected) =>
        Assert.Equal(expected, unit.ToSymbol());
}