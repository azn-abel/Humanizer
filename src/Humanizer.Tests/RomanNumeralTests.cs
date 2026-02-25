public class RomanNumeralTests
{
    /// <summary>
    /// Tests the conversion of an integer to its Roman numeral representation.
    /// </summary>
    /// <param name="input">The integer value to convert to a Roman numeral.</param>
    /// <param name="expected">The expected Roman numeral representation of the input.</param>
    [Theory]
    [InlineData(1, "I")]
    [InlineData(2, "II")]
    [InlineData(3, "III")]
    [InlineData(4, "IV")]
    [InlineData(5, "V")]
    [InlineData(6, "VI")]
    [InlineData(7, "VII")]
    [InlineData(8, "VIII")]
    [InlineData(9, "IX")]
    [InlineData(10, "X")]
    [InlineData(11, "XI")]
    [InlineData(12, "XII")]
    [InlineData(40, "XL")]
    [InlineData(50, "L")]
    [InlineData(90, "XC")]
    [InlineData(100, "C")]
    [InlineData(400, "CD")]
    [InlineData(500, "D")]
    [InlineData(3999, "MMMCMXCIX")]
    public void ToRoman(int input, string expected) =>
        Assert.Equal(expected, input.ToRoman());

    /// <summary>
    /// Tests the conversion of a Roman numeral to its integer representation.
    /// </summary>
    /// <param name="expected">The expected integer value of the input Roman numeral.</param>
    /// <param name="input">The Roman numeral to convert to an integer.</param>
    [Theory]
    [InlineData(1, "I")]
    [InlineData(2, "II")]
    [InlineData(3, "III")]
    [InlineData(4, "IV")]
    [InlineData(5, "V")]
    [InlineData(6, "VI")]
    [InlineData(7, "VII")]
    [InlineData(8, "VIII")]
    [InlineData(9, "IX")]
    [InlineData(10, "X")]
    [InlineData(11, "XI")]
    [InlineData(12, "XII")]
    [InlineData(40, "XL")]
    [InlineData(50, "L")]
    [InlineData(90, "XC")]
    [InlineData(100, "C")]
    [InlineData(400, "CD")]
    [InlineData(500, "D")]
    [InlineData(3999, "MMMCMXCIX")]
    public void FromRoman(int expected, string input) =>
        Assert.Equal(expected, input.FromRoman());
}