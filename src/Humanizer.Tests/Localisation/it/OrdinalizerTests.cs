namespace it;

/// <summary>
/// Contains tests for the ordinalization of numbers and text in Italian.
/// </summary>
[UseCulture("it")]
public class OrdinalizerTests
{
    /// <summary>
    /// Tests the ordinalization of genderless numbers.
    /// </summary>
    /// <param name="number">The number to be ordinalized.</param>
    /// <param name="expected">The expected ordinalized string.</param>
    [Theory]
    [InlineData(0, "0")]  // No ordinal for 0 in italian (neologism apart)
    [InlineData(1, "1°")]
    [InlineData(11, "11°")]
    [InlineData(111, "111°")]
    public void GenderlessNumber(int number, string expected) =>
        Assert.Equal(expected, number.Ordinalize());

    /// <summary>
    /// Tests the ordinalization of genderless text.
    /// </summary>
    /// <param name="number">The text representation of the number to be ordinalized.</param>
    /// <param name="expected">The expected ordinalized string.</param>
    [Theory]
    [InlineData("0", "0")]  // No ordinal for 0 in italian (neologism apart)
    [InlineData("1", "1°")]
    [InlineData("11", "11°")]
    [InlineData("111", "111°")]
    public void GenderlessText(string number, string expected) =>
        Assert.Equal(expected, number.Ordinalize());

    /// <summary>
    /// Tests the ordinalization of masculine numbers.
    /// </summary>
    /// <param name="number">The number to be ordinalized.</param>
    /// <param name="expected">The expected ordinalized string.</param>
    [Theory]
    [InlineData(0, "0")]  // No ordinal for 0 in italian (neologism apart)
    [InlineData(1, "1°")]
    [InlineData(11, "11°")]
    [InlineData(111, "111°")]
    public void MasculineNumber(int number, string expected) =>
        Assert.Equal(expected, number.Ordinalize(GrammaticalGender.Masculine));

    /// <summary>
    /// Tests the ordinalization of masculine text.
    /// </summary>
    /// <param name="number">The text representation of the number to be ordinalized.</param>
    /// <param name="expected">The expected ordinalized string.</param>
    [Theory]
    [InlineData("0", "0")]  // No ordinal for 0 in italian (neologism apart)
    [InlineData("1", "1°")]
    [InlineData("11", "11°")]
    [InlineData("111", "111°")]
    public void MasculineText(string number, string expected) =>
        Assert.Equal(expected, number.Ordinalize(GrammaticalGender.Masculine));

    /// <summary>
    /// Tests the ordinalization of feminine numbers.
    /// </summary>
    /// <param name="number">The number to be ordinalized.</param>
    /// <param name="expected">The expected ordinalized string.</param>
    [Theory]
    [InlineData(0, "0")]  // No ordinal for 0 in italian (neologism apart)
    [InlineData(1, "1ª")]
    [InlineData(11, "11ª")]
    [InlineData(111, "111ª")]
    public void FeminineNumber(int number, string expected) =>
        Assert.Equal(expected, number.Ordinalize(GrammaticalGender.Feminine));

    /// <summary>
    /// Tests the ordinalization of feminine text.
    /// </summary>
    /// <param name="number">The text representation of the number to be ordinalized.</param>
    /// <param name="expected">The expected ordinalized string.</param>
    [Theory]
    [InlineData("0", "0")]  // No ordinal for 0 in italian (neologism apart)
    [InlineData("1", "1ª")]
    [InlineData("11", "11ª")]
    [InlineData("111", "111ª")]
    public void FeminineText(string number, string expected) =>
        Assert.Equal(expected, number.Ordinalize(GrammaticalGender.Feminine));
}