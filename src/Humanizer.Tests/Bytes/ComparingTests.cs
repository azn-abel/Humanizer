public class ComparingTests
{
    /// <summary>
    /// Compares two <see cref="ByteSize"/> instances using strong typing.
    /// </summary>
    /// <param name="value">The first value to compare.</param>
    /// <param name="valueToCompareWith">The second value to compare with.</param>
    /// <param name="expectedResult">The expected comparison result: -1 if less than, 0 if equal, 1 if greater than.</param>
    [Theory]
    [InlineData(13, 23, -1)]
    [InlineData(23, 23, 0)]
    [InlineData(45, 23, 1)]
    public void CompareStrongTyped(double value, double valueToCompareWith, int expectedResult)
    {
        var valueSize = new ByteSize(value);
        var otherSize = new ByteSize(valueToCompareWith);
        var result = valueSize.CompareTo(otherSize);

        Assert.Equal(expectedResult, result);
    }

    /// <summary>
    /// Compares two <see cref="ByteSize"/> instances using untyped comparison.
    /// </summary>
    /// <param name="value">The first value to compare.</param>
    /// <param name="valueToCompareWith">The second value to compare with.</param>
    /// <param name="expectedResult">The expected comparison result: -1 if less than, 0 if equal, 1 if greater than.</param>
    [Theory]
    [InlineData(13, 23, -1)]
    [InlineData(23, 23, 0)]
    [InlineData(45, 23, 1)]
    public void CompareUntyped(double value, double valueToCompareWith, int expectedResult)
    {
        var valueSize = new ByteSize(value);
        object otherSize = new ByteSize(valueToCompareWith);
        var result = valueSize.CompareTo(otherSize);

        Assert.Equal(expectedResult, result);
    }

    /// <summary>
    /// Sorts a list of <see cref="ByteSize"/> values represented as strings.
    /// </summary>
    /// <param name="values">The list of string representations of byte sizes to sort.</param>
    /// <param name="expected">The expected sorted order of the byte sizes as strings.</param>
    [Theory]
    [InlineData(new[] { "1GB", "3KB", "5MB" }, new[] { "3KB", "5MB", "1GB" })]
    [InlineData(new[] { "1MB", "3KB", "5MB" }, new[] { "3KB", "1MB", "5MB" })]
    public void SortList(IEnumerable<string> values, IEnumerable<string> expected)
    {
        var list = values.Select(ByteSize.Parse).ToList();
        list.Sort();

        Assert.Equal(expected.Select(ByteSize.Parse), list);
    }
}