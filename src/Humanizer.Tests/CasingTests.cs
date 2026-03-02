public class CasingTests
{
    /// <summary>
    /// Tests the <see cref="ApplyCase(LetterCasing)"/> method for Title Casing.
    /// </summary>
    /// <param name="input">The input string to be converted to title case.</param>
    /// <param name="expectedOutput">The expected output string after applying title case.</param>
    [Theory]
    [InlineData("lower case statement", "Lower Case Statement")]
    [InlineData("Sentence casing", "Sentence Casing")]
    [InlineData("honors UPPER case", "Honors UPPER Case")]
    [InlineData("Title Case", "Title Case")]
    [InlineData("title case (with parenthesis)", "Title Case (With Parenthesis)")]
    public void ApplyCaseTitle(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.ApplyCase(LetterCasing.Title));

    /// <summary>
    /// Tests the <see cref="ApplyCase(LetterCasing)"/> method for Lower Casing.
    /// </summary>
    /// <param name="input">The input string to be converted to lower case.</param>
    /// <param name="expectedOutput">The expected output string after applying lower case.</param>
    [Theory]
    [InlineData("lower case statement", "lower case statement")]
    [InlineData("Sentence casing", "sentence casing")]
    [InlineData("No honor for UPPER case", "no honor for upper case")]
    [InlineData("Title Case", "title case")]
    public void ApplyCaseLower(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.ApplyCase(LetterCasing.LowerCase));

    /// <summary>
    /// Tests the <see cref="ApplyCase(LetterCasing)"/> method for Sentence Casing.
    /// </summary>
    /// <param name="input">The input string to be converted to sentence case.</param>
    /// <param name="expectedOutput">The expected output string after applying sentence case.</param>
    [Theory]
    [InlineData("lower case statement", "Lower case statement")]
    [InlineData("Sentence casing", "Sentence casing")]
    [InlineData("honors UPPER case", "Honors UPPER case")]
    public void ApplyCaseSentence(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.ApplyCase(LetterCasing.Sentence));

    /// <summary>
    /// Tests the <see cref="ApplyCase(LetterCasing)"/> method for All Caps.
    /// </summary>
    /// <param name="input">The input string to be converted to all caps.</param>
    /// <param name="expectedOutput">The expected output string after applying all caps.</param>
    [Theory]
    [InlineData("lower case statement", "LOWER CASE STATEMENT")]
    [InlineData("Sentence casing", "SENTENCE CASING")]
    [InlineData("Title Case", "TITLE CASE")]
    public void ApplyCaseAllCaps(string input, string expectedOutput) =>
        Assert.Equal(expectedOutput, input.ApplyCase(LetterCasing.AllCaps));
}