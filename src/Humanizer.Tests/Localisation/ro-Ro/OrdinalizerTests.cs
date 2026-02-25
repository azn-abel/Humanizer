namespace roRO;

/// <summary>
/// Contains tests for the ordinalization of numbers and text in Romanian.
/// </summary>
[UseCulture("ro-RO")]
public class OrdinalizerTests
{
    /// <summary>
    /// Tests the ordinalization of genderless numbers.
    /// </summary>
    /// <param name="number">The number to be ordinalized.</param>
    /// <param name="expected">The expected ordinalized string.</param>
    [Theory]
    [InlineData(0, "0")]  // No ordinal for 0 (zero) in Romanian.
    [InlineData(1, "primul")]
    [InlineData(2, "al 2-lea")]
    [InlineData(3, "al 3-lea")]
    [InlineData(10, "al 10-lea")]
    public void GenderlessNumber(int number, string expected) =>
        Assert.Equal(expected, number.Ordinalize());

    /// <summary>
    /// Tests the ordinalization of genderless text representations of numbers.
    /// </summary>
    /// <param name="number">The text representation of the number to be ordinalized.</param>
    /// <param name="expected">The expected ordinalized string.</param>
    [Theory]
    [InlineData("0", "0")]  // No ordinal for 0 (zero) in Romanian.
    [InlineData("1", "primul")]
    [InlineData("2", "al 2-lea")]
    [InlineData("3", "al 3-lea")]
    [InlineData("10", "al 10-lea")]
    public void GenderlessText(string number, string expected) =>
        Assert.Equal(expected, number.Ordinalize());

    /// <summary>
    /// Tests the ordinalization of masculine numbers.
    /// </summary>
    /// <param name="number">The number to be ordinalized.</param>
    /// <param name="expected">The expected ordinalized string.</param>
    [Theory]
    [InlineData(0, "0")]  // No ordinal for 0 (zero) in Romanian.
    [InlineData(1, "primul")]
    [InlineData(2, "al 2-lea")]
    [InlineData(3, "al 3-lea")]
    [InlineData(10, "al 10-lea")]
    public void MasculineNumber(int number, string expected) =>
        Assert.Equal(expected, number.Ordinalize(GrammaticalGender.Masculine));

    /// <summary>
    /// Tests the ordinalization of masculine text representations of numbers.
    /// </summary>
    /// <param name="number">The text representation of the number to be ordinalized.</param>
    /// <param name="expected">The expected ordinalized string.</param>
    [Theory]
    [InlineData("0", "0")]  // No ordinal for 0 (zero) in Romanian.
    [InlineData("1", "primul")]
    [InlineData("2", "al 2-lea")]
    [InlineData("3", "al 3-lea")]
    [InlineData("10", "al 10-lea")]
    public void MasculineText(string number, string expected) =>
        Assert.Equal(expected, number.Ordinalize(GrammaticalGender.Masculine));

    /// <summary>
    /// Tests the ordinalization of feminine numbers.
    /// </summary>
    /// <param name="number">The number to be ordinalized.</param>
    /// <param name="expected">The expected ordinalized string.</param>
    [Theory]
    [InlineData(0, "0")]  // No ordinal for 0 (zero) in Romanian.
    [InlineData(1, "prima")]
    [InlineData(2, "a 2-a")]
    [InlineData(10, "a 10-a")]
    public void FeminineNumber(int number, string expected) =>
        Assert.Equal(expected, number.Ordinalize(GrammaticalGender.Feminine));

    /// <summary>
    /// Tests the ordinalization of feminine text representations of numbers.
    /// </summary>
    /// <param name="number">The text representation of the number to be ordinalized.</param>
    /// <param name="expected">The expected ordinalized string.</param>
    [Theory]
    [InlineData("0", "0")]  // No ordinal for 0 (zero) in Romanian.
    [InlineData("1", "prima")]
    [InlineData("2", "a 2-a")]
    [InlineData("10", "a 10-a")]
    public void FeminineText(string number, string expected) =>
        Assert.Equal(expected, number.Ordinalize(GrammaticalGender.Feminine));
}