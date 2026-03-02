namespace lb;

/// <summary>
/// Contains unit tests for the <see cref="DateTime"/> and <see cref="DateOnly"/> ordinal word conversion.
/// </summary>
[UseCulture("lb-LU")]
public class DateToOrdinalWordsTests
{
    /// <summary>
    /// Tests the conversion of a <see cref="DateTime"/> to its ordinal words representation.
    /// </summary>
    [Fact]
    public void OrdinalizeString() =>
        Assert.Equal("1. Abrëll 2015", new DateTime(2015, 4, 1).ToOrdinalWords());

#if NET6_0_OR_GREATER
    /// <summary>
    /// Tests the conversion of a <see cref="DateOnly"/> to its ordinal words representation.
    /// </summary>
    [Fact]
    public void OrdinalizeDateOnlyString() =>
        Assert.Equal("1. Abrëll 2015", new DateOnly(2015, 4, 1).ToOrdinalWords());
#endif
}