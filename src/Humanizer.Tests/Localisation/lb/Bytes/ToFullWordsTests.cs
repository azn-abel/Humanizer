namespace lb.Bytes;

/// <summary>
/// Contains unit tests for the <see cref="ByteSize"/> class, specifically testing the 
/// <see cref="ByteSize.ToFullWords"/> method for various byte sizes.
/// </summary>
[UseCulture("lb-LU")]
public class ToFullWordsTests
{
    /// <summary>
    /// Tests that the method returns the correct singular form for 1 Bit.
    /// </summary>
    [Fact]
    public void ReturnsSingularBit() =>
        Assert.Equal("1 Bit", ByteSize.FromBits(1).ToFullWords());

    /// <summary>
    /// Tests that the method returns the correct plural form for 2 Bits.
    /// </summary>
    [Fact]
    public void ReturnsPluralBits() =>
        Assert.Equal("2 Bit", ByteSize.FromBits(2).ToFullWords());

    /// <summary>
    /// Tests that the method returns the correct singular form for 1 Byte.
    /// </summary>
    [Fact]
    public void ReturnsSingularByte() =>
        Assert.Equal("1 Byte", ByteSize.FromBytes(1).ToFullWords());

    /// <summary>
    /// Tests that the method returns the correct plural form for 10 Bytes.
    /// </summary>
    [Fact]
    public void ReturnsPluralBytes() =>
        Assert.Equal("10 Byte", ByteSize.FromBytes(10).ToFullWords());

    /// <summary>
    /// Tests that the method returns the correct singular form for 1 Kilobyte.
    /// </summary>
    [Fact]
    public void ReturnsSingularKiloByte() =>
        Assert.Equal("1 Kilobyte", ByteSize.FromKilobytes(1).ToFullWords());

    /// <summary>
    /// Tests that the method returns the correct plural form for 10 Kilobytes.
    /// </summary>
    [Fact]
    public void ReturnsPluralKilobytes() =>
        Assert.Equal("10 Kilobyte", ByteSize.FromKilobytes(10).ToFullWords());

    /// <summary>
    /// Tests that the method returns the correct singular form for 1 Megabyte.
    /// </summary>
    [Fact]
    public void ReturnsSingularMegabyte() =>
        Assert.Equal("1 Megabyte", ByteSize.FromMegabytes(1).ToFullWords());

    /// <summary>
    /// Tests that the method returns the correct plural form for 10 Megabytes.
    /// </summary>
    [Fact]
    public void ReturnsPluralMegabytes() =>
        Assert.Equal("10 Megabyte", ByteSize.FromMegabytes(10).ToFullWords());

    /// <summary>
    /// Tests that the method returns the correct singular form for 1 Gigabyte.
    /// </summary>
    [Fact]
    public void ReturnsSingularGigabyte() =>
        Assert.Equal("1 Gigabyte", ByteSize.FromGigabytes(1).ToFullWords());

    /// <summary>
    /// Tests that the method returns the correct plural form for 10 Gigabytes.
    /// </summary>
    [Fact]
    public void ReturnsPluralGigabytes() =>
        Assert.Equal("10 Gigabyte", ByteSize.FromGigabytes(10).ToFullWords());

    /// <summary>
    /// Tests that the method returns the correct singular form for 1 Terabyte.
    /// </summary>
    [Fact]
    public void ReturnsSingularTerabyte() =>
        Assert.Equal("1 Terabyte", ByteSize.FromTerabytes(1).ToFullWords());

    /// <summary>
    /// Tests that the method returns the correct plural form for 10 Terabytes.
    /// </summary>
    [Fact]
    public void ReturnsPluralTerabytes() =>
        Assert.Equal("10 Terabyte", ByteSize.FromTerabytes(10).ToFullWords());

    /// <summary>
    /// Tests the <see cref="ByteSize.ToFullWords(string)"/> method with formatted output.
    /// </summary>
    /// <param name="input">The input byte size as a double.</param>
    /// <param name="format">The format string to apply.</param>
    /// <param name="expectedValue">The expected formatted output string.</param>
    [Theory]
    [InlineData(229376, "B", "229376 Byte")]
    [InlineData(229376, "# KB", "224 Kilobyte")]
    public void ToFullWordsFormatted(double input, string format, string expectedValue) =>
        Assert.Equal(expectedValue, ByteSize.FromBytes(input).ToFullWords(format));
}