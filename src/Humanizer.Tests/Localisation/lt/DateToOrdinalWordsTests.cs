namespace lt;

/// <summary>
/// Contains unit tests for the <see cref="DateToOrdinalWords"/> functionality.
/// </summary>
[UseCulture("lt")]
public class DateToOrdinalWordsTests
{
    /// <summary>
    /// Tests the <see cref="ToOrdinalWords"/> method for a DateTime instance.
/// </summary>
    [Fact]
    public void OrdinalizeString() =>
        Assert.Equal("2015 m. sausio 1 d.", new DateTime(2015, 1, 1).ToOrdinalWords());

#if NET6_0_OR_GREATER
    /// <summary>
    /// Tests the <see cref="ToOrdinalWords"/> method for a DateOnly instance.
/// </summary>
    [Fact]
    public void OrdinalizeDateOnlyString() =>
        Assert.Equal("2015 m. sausio 1 d.", new DateOnly(2015, 1, 1).ToOrdinalWords());
#endif
}