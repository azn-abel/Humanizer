namespace tr;

/// <summary>
/// Contains tests for the ordinalization of numbers in Turkish culture.
/// </summary>
[UseCulture("tr")]
public class OrdinalizeTests
{
    /// <summary>
    /// Tests the ordinalization of string representations of numbers.
    /// </summary>
    /// <param name="number">The string representation of the number to be ordinalized.</param>
    /// <param name="ordinalized">The expected ordinalized string representation of the number.</param>
    [Theory]
    [InlineData("0", "0.")]
    [InlineData("1", "1.")]
    [InlineData("2", "2.")]
    [InlineData("3", "3.")]
    [InlineData("4", "4.")]
    [InlineData("5", "5.")]
    [InlineData("6", "6.")]
    [InlineData("23", "23.")]
    [InlineData("100", "100.")]
    [InlineData("101", "101.")]
    [InlineData("102", "102.")]
    [InlineData("103", "103.")]
    [InlineData("1001", "1001.")]
    public void OrdinalizeString(string number, string ordinalized) =>
        Assert.Equal(number.Ordinalize(), ordinalized);

    /// <summary>
    /// Tests the ordinalization of integer representations of numbers.
    /// </summary>
    /// <param name="number">The integer representation of the number to be ordinalized.</param>
    /// <param name="ordinalized">The expected ordinalized string representation of the number.</param>
    [Theory]
    [InlineData(0, "0.")]
    [InlineData(1, "1.")]
    [InlineData(2, "2.")]
    [InlineData(3, "3.")]
    [InlineData(4, "4.")]
    [InlineData(5, "5.")]
    [InlineData(6, "6.")]
    [InlineData(10, "10.")]
    [InlineData(23, "23.")]
    [InlineData(100, "100.")]
    [InlineData(101, "101.")]
    [InlineData(102, "102.")]
    [InlineData(103, "103.")]
    [InlineData(1001, "1001.")]
    public void OrdinalizeNumber(int number, string ordinalized) =>
        Assert.Equal(number.Ordinalize(), ordinalized);
}