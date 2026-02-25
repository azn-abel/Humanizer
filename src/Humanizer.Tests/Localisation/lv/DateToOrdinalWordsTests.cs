namespace lv;

/// <summary>
/// Contains unit tests for the <see cref="DateTime"/> ordinal word conversion in the Latvian culture.
/// </summary>
[UseCulture("lv")]
public class DateToOrdinalWordsTests
{
    /// <summary>
    /// Tests the conversion of a <see cref="DateTime"/> to its ordinal words representation.
    /// </summary>
    [Fact]
    public void OrdinalizeString() =>
        Assert.Equal("1 janvāris 2015", new DateTime(2015, 1, 1).ToOrdinalWords());
}