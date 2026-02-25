namespace hy;

/// <summary>
/// Contains unit tests for the ordinalization of numbers in Armenian.
/// </summary>
[UseCulture("hy")]
public class OrdinalizeTests
{
    /// <summary>
    /// Tests the ordinalization of a string representing a masculine number.
    /// </summary>
    /// <param name="number">The string representation of the number to be ordinalized.</param>
    /// <param name="ordinalized">The expected ordinalized string result.</param>
    [Theory]
    [InlineData("0", "0-րդ")]
    [InlineData("1", "1-ին")]
    [InlineData("2", "2-րդ")]
    [InlineData("103", "103-րդ")]
    [InlineData("1001", "1001-րդ")]
    public void OrdinalizeStringMasculine(string number, string ordinalized) =>
        Assert.Equal(number.Ordinalize(GrammaticalGender.Masculine), ordinalized);

    /// <summary>
    /// Tests the ordinalization of a string representing a feminine number.
    /// </summary>
    /// <param name="number">The string representation of the number to be ordinalized.</param>
    /// <param name="ordinalized">The expected ordinalized string result.</param>
    [Theory]
    [InlineData("0", "0-րդ")]
    [InlineData("1", "1-ին")]
    [InlineData("2", "2-րդ")]
    [InlineData("103", "103-րդ")]
    [InlineData("1001", "1001-րդ")]
    public void OrdinalizeStringFeminine(string number, string ordinalized) =>
        Assert.Equal(number.Ordinalize(GrammaticalGender.Feminine), ordinalized);

    /// <summary>
    /// Tests the ordinalization of a string representing a neuter number.
    /// </summary>
    /// <param name="number">The string representation of the number to be ordinalized.</param>
    /// <param name="ordinalized">The expected ordinalized string result.</param>
    [Theory]
    [InlineData("0", "0-րդ")]
    [InlineData("1", "1-ին")]
    [InlineData("2", "2-րդ")]
    [InlineData("103", "103-րդ")]
    [InlineData("1001", "1001-րդ")]
    public void OrdinalizeStringNeuter(string number, string ordinalized) =>
        Assert.Equal(number.Ordinalize(GrammaticalGender.Neuter), ordinalized);
}