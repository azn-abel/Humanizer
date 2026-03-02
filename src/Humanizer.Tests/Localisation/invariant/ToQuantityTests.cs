namespace invariant;

/// <summary>
/// Contains unit tests for the <see cref="ToQuantity"/> extension method.
/// </summary>
[UseCulture("")]
public class ToQuantityTests
{
    /// <summary>
    /// Tests the <see cref="ToQuantity(string, int)"/> method with various cases.
    /// </summary>
    /// <param name="word">The word to be pluralized.</param>
    /// <param name="quantity">The quantity of the word.</param>
    /// <param name="expected">The expected result after pluralization.</param>
    [Theory]
    [InlineData("case", 0, "0 cases")]
    [InlineData("case", 1, "1 case")]
    [InlineData("case", 5, "5 cases")]
    [InlineData("man", 0, "0 men")]
    [InlineData("man", 1, "1 man")]
    [InlineData("man", 2, "2 men")]
    [InlineData("men", 2, "2 men")]
    [InlineData("process", 2, "2 processes")]
    [InlineData("process", 1, "1 process")]
    [InlineData("processes", 2, "2 processes")]
    [InlineData("processes", 1, "1 process")]
    public void ToQuantity(string word, int quantity, string expected) =>
        Assert.Equal(expected, word.ToQuantity(quantity));

    /// <summary>
    /// Tests the <see cref="ToQuantity(string, int, ShowQuantityAs)"/> method without displaying the quantity.
    /// </summary>
    /// <param name="word">The word to be pluralized.</param>
    /// <param name="quantity">The quantity of the word.</param>
    /// <param name="expected">The expected result after pluralization.</param>
    [Theory]
    [InlineData("case", 0, "cases")]
    [InlineData("case", 1, "case")]
    [InlineData("case", 5, "cases")]
    [InlineData("man", 0, "men")]
    [InlineData("man", 1, "man")]
    [InlineData("man", 2, "men")]
    [InlineData("men", 2, "men")]
    [InlineData("process", 2, "processes")]
    [InlineData("process", 1, "process")]
    [InlineData("processes", 2, "processes")]
    [InlineData("processes", 1, "process")]
    public void ToQuantityWithNoQuantity(string word, int quantity, string expected) =>
        Assert.Equal(expected, word.ToQuantity(quantity, ShowQuantityAs.None));

    /// <summary>
    /// Tests the <see cref="ToQuantity(string, int, ShowQuantityAs)"/> method with numeric display of quantity.
    /// </summary>
    /// <param name="word">The word to be pluralized.</param>
    /// <param name="quantity">The quantity of the word.</param>
    /// <param name="expected">The expected result after pluralization.</param>
    [Theory]
    [InlineData("case", 0, "0 cases")]
    [InlineData("case", 1, "1 case")]
    [InlineData("case", 5, "5 cases")]
    [InlineData("man", 0, "0 men")]
    [InlineData("man", 1, "1 man")]
    [InlineData("man", 2, "2 men")]
    [InlineData("men", 2, "2 men")]
    [InlineData("process", 2, "2 processes")]
    [InlineData("process", 1, "1 process")]
    [InlineData("processes", 2, "2 processes")]
    [InlineData("processes", 1, "1 process")]
    public void ToQuantityNumeric(string word, int quantity, string expected) =>
        // ReSharper disable once RedundantArgumentDefaultValue
        Assert.Equal(expected, word.ToQuantity(quantity, ShowQuantityAs.Numeric));

    /// <summary>
    /// Tests the <see cref="ToQuantity(string, int, ShowQuantityAs)"/> method with words representation of quantity.
    /// </summary>
    /// <param name="word">The word to be pluralized.</param>
    /// <param name="quantity">The quantity of the word.</param>
    /// <param name="expected">The expected result after pluralization.</param>
    [Theory]
    [InlineData("case", 0, "zero cases")]
    [InlineData("case", 1, "one case")]
    [InlineData("case", 5, "five cases")]
    [InlineData("man", 0, "zero men")]
    [InlineData("man", 1, "one man")]
    [InlineData("man", 2, "two men")]
    [InlineData("men", 2, "two men")]
    [InlineData("process", 2, "two processes")]
    [InlineData("process", 1, "one process")]
    [InlineData("processes", 2, "two processes")]
    [InlineData("processes", 1200, "one thousand two hundred processes")]
    [InlineData("processes", 1, "one process")]
    public void ToQuantityWords(string word, int quantity, string expected) =>
        Assert.Equal(expected, word.ToQuantity(quantity, ShowQuantityAs.Words));
}