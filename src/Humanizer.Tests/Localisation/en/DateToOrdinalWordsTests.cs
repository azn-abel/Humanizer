namespace en;

/// <summary>
/// Contains tests for converting dates to ordinal words in different cultures.
/// </summary>
public class DateToOrdinalWordsTests
{
    /// <summary>
    /// Tests the ordinalization of a date string in the GB culture.
    /// </summary>
    [UseCulture("en-GB")]
    [Fact]
    public void OrdinalizeStringGb() =>
        Assert.Equal("1st January 2015", new DateTime(2015, 1, 1).ToOrdinalWords());

    /// <summary>
    /// Tests the ordinalization of a date string in the US culture.
    /// </summary>
    [UseCulture("en-US")]
    [Fact]
    public void OrdinalizeStringUs() =>
        Assert.Equal("January 1st, 2015", new DateTime(2015, 1, 1).ToOrdinalWords());

#if NET6_0_OR_GREATER
    /// <summary>
    /// Tests the ordinalization of a DateOnly string in the GB culture.
    /// </summary>
    [UseCulture("en-GB")]
    [Fact]
    public void OrdinalizeDateOnlyStringGb() =>
        Assert.Equal("1st January 2015", new DateOnly(2015, 1, 1).ToOrdinalWords());

    /// <summary>
    /// Tests the ordinalization of a DateOnly string in the US culture.
    /// </summary>
    [UseCulture("en-US")]
    [Fact]
    public void OrdinalizeDateOnlyStringUs() =>
        Assert.Equal("January 1st, 2015", new DateOnly(2015, 1, 1).ToOrdinalWords());
#endif
}