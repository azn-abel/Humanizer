// ReSharper disable IdentifierTypo
// ReSharper disable StringLiteralTypo

/// <summary>
/// Contains unit tests for the Tupleize functionality.
/// </summary>
public class TupleizeTests
{
    /// <summary>
    /// Tests the Tupleize method with various integer inputs to ensure it returns the correct named tuple representation.
    /// </summary>
    /// <param name="n">The integer input to be converted to a named tuple.</param>
    /// <param name="expected">The expected named tuple representation as a string.</param>
    [Theory]
    [InlineData(1, "single")]
    [InlineData(2, "double")]
    [InlineData(3, "triple")]
    [InlineData(4, "quadruple")]
    [InlineData(5, "quintuple")]
    [InlineData(6, "sextuple")]
    [InlineData(7, "septuple")]
    [InlineData(8, "octuple")]
    [InlineData(9, "nonuple")]
    [InlineData(10, "decuple")]
    [InlineData(100, "centuple")]
    [InlineData(1000, "milluple")]
    public void Given_int_with_named_tuple_gives_correct_result(int n, string expected) =>
        Assert.Equal(expected, n.Tupleize());

    /// <summary>
    /// Tests the Tupleize method with other integer inputs to ensure it returns the correct n-tuple representation.
    /// </summary>
    /// <param name="n">The integer input to be converted to an n-tuple.</param>
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public void Given_other_number_returns_n_tuple(int n) =>
        Assert.Equal($"{n}-tuple", n.Tupleize());
}