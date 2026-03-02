[UseCulture("en")]
/// <summary>
/// Unit tests for the <see cref="ByteSize"/> class to verify the conversion of byte sizes to full words.
/// </summary>
public class ToFullWordsTests
{
    /// <summary>
    /// Tests that a single bit is correctly converted to "1 bit".
    /// </summary>
    [Fact]
    public void ReturnsSingularBit() =>
        Assert.Equal("1 bit", ByteSize.FromBits(1).ToFullWords());

    /// <summary>
    /// Tests that multiple bits are correctly converted to "2 bits".
    /// </summary>
    [Fact]
    public void ReturnsPluralBits() =>
        Assert.Equal("2 bits", ByteSize.FromBits(2).ToFullWords());

    /// <summary>
    /// Tests that a single byte is correctly converted to "1 byte".
    /// </summary>
    [Fact]
    public void ReturnsSingularByte() =>
        Assert.Equal("1 byte", ByteSize.FromBytes(1).ToFullWords());

    /// <summary>
    /// Tests that multiple bytes are correctly converted to "10 bytes".
    /// </summary>
    [Fact]
    public void ReturnsPluralBytes() =>
        Assert.Equal("10 bytes", ByteSize.FromBytes(10).ToFullWords());

    /// <summary>
    /// Tests that a single kilobyte is correctly converted to "1 kilobyte".
    /// </summary>
    [Fact]
    public void ReturnsSingularKiloByte() =>
        Assert.Equal("1 kilobyte", ByteSize.FromKilobytes(1).ToFullWords());

    /// <summary>
    /// Tests that multiple kilobytes are correctly converted to "10 kilobytes".
    /// </summary>
    [Fact]
    public void ReturnsPluralKilobytes() =>
        Assert.Equal("10 kilobytes", ByteSize.FromKilobytes(10).ToFullWords());

    /// <summary>
    /// Tests that a single megabyte is correctly converted to "1 megabyte".
    /// </summary>
    [Fact]
    public void ReturnsSingularMegabyte() =>
        Assert.Equal("1 megabyte", ByteSize.FromMegabytes(1).ToFullWords());

    /// <summary>
    /// Tests that multiple megabytes are correctly converted to "10 megabytes".
    /// </summary>
    [Fact]
    public void ReturnsPluralMegabytes() =>
        Assert.Equal("10 megabytes", ByteSize.FromMegabytes(10).ToFullWords());

    /// <summary>
    /// Tests that a single gigabyte is correctly converted to "1 gigabyte".
    /// </summary>
    [Fact]
    public void ReturnsSingularGigabyte() =>
        Assert.Equal("1 gigabyte", ByteSize.FromGigabytes(1).ToFullWords());

    /// <summary>
    /// Tests that multiple gigabytes are correctly converted to "10 gigabytes".
    /// </summary>
    [Fact]
    public void ReturnsPluralGigabytes() =>
        Assert.Equal("10 gigabytes", ByteSize.FromGigabytes(10).ToFullWords());

    /// <summary>
    /// Tests that a single terabyte is correctly converted to "1 terabyte".
    /// </summary>
    [Fact]
    public void ReturnsSingularTerabyte() =>
        Assert.Equal("1 terabyte", ByteSize.FromTerabytes(1).ToFullWords());

    /// <summary>
    /// Tests that multiple terabytes are correctly converted to "10 terabytes".
    /// </summary>
    [Fact]
    public void ReturnsPluralTerabytes() =>
        Assert.Equal("10 terabytes", ByteSize.FromTerabytes(10).ToFullWords());

    /// <summary>
    /// Tests the formatted output of byte sizes in full words.
    /// </summary>
    /// <param name="input">The input byte size as a double.</param>
    /// <param name="format">The format string to apply.</param>
    /// <param name="expectedValue">The expected formatted output string.</param>
    [Theory]
    [InlineData(229376, "B", "229376 bytes")]
    [InlineData(229376, "# KB", "224 kilobytes")]
    public void ToFullWordsFormatted(double input, string format, string expectedValue) =>
        Assert.Equal(expectedValue, ByteSize.FromBytes(input).ToFullWords(format));
}