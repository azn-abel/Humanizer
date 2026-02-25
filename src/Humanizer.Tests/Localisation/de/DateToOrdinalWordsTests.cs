namespace de;

/// <summary>
/// Contains unit tests for the <see cref="DateTime"/> and <see cref="DateOnly"/> ordinalization methods.
/// </summary>
[UseCulture("de")]
public class DateToOrdinalWordsTests
{
    /// <summary>
    /// Tests the ordinalization of a <see cref="DateTime"/> to a string representation.
/// </summary>
    [Fact]
    public void OrdinalizeString() =>
        Assert.Equal("1. Januar 2015", new DateTime(2015, 1, 1).ToOrdinalWords());

#if NET6_0_OR_GREATER
    /// <summary>
    /// Tests the ordinalization of a <see cref="DateOnly"/> to a string representation.
/// </summary>
    [Fact]
    public void OrdinalizeDateOnlyString() =>
        Assert.Equal("1. Januar 2015", new DateOnly(2015, 1, 1).ToOrdinalWords());
#endif
}