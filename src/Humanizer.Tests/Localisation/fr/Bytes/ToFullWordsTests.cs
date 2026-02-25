namespace fr.Bytes;

/// <summary>
/// Tests for converting byte sizes to full words in French.
/// </summary>
[UseCulture("fr-FR")]
public class ToFullWordsTests
{
    /// <summary>
    /// Tests that 1 bit is returned as "1 bit".
    /// </summary>
    [Fact]
    public void ReturnsSingularBit() =>
        Assert.Equal("1 bit", ByteSize.FromBits(1).ToFullWords());

    /// <summary>
    /// Tests that 2 bits are returned as "2 bits".
    /// </summary>
    [Fact]
    public void ReturnsPluralBits() =>
        Assert.Equal("2 bits", ByteSize.FromBits(2).ToFullWords());

    /// <summary>
    /// Tests that 1 byte is returned as "1 octet".
    /// </summary>
    [Fact]
    public void ReturnsSingularByte() =>
        Assert.Equal("1 octet", ByteSize.FromBytes(1).ToFullWords());

    /// <summary>
    /// Tests that 10 bytes are returned as "10 octets".
    /// </summary>
    [Fact]
    public void ReturnsPluralBytes() =>
        Assert.Equal("10 octets", ByteSize.FromBytes(10).ToFullWords());

    /// <summary>
    /// Tests that 1 kilobyte is returned as "1 kilooctet".
    /// </summary>
    [Fact]
    public void ReturnsSingularKiloByte() =>
        Assert.Equal("1 kilooctet", ByteSize.FromKilobytes(1).ToFullWords());

    /// <summary>
    /// Tests that 10 kilobytes are returned as "10 kilooctets".
    /// </summary>
    [Fact]
    public void ReturnsPluralKilobytes() =>
        Assert.Equal("10 kilooctets", ByteSize.FromKilobytes(10).ToFullWords());

    /// <summary>
    /// Tests that 1 megabyte is returned as "1 mégaoctet".
    /// </summary>
    [Fact]
    public void ReturnsSingularMegabyte() =>
        Assert.Equal("1 mégaoctet", ByteSize.FromMegabytes(1).ToFullWords());

    /// <summary>
    /// Tests that 10 megabytes are returned as "10 mégaoctets".
    /// </summary>
    [Fact]
    public void ReturnsPluralMegabytes() =>
        Assert.Equal("10 mégaoctets", ByteSize.FromMegabytes(10).ToFullWords());

    /// <summary>
    /// Tests that 1 gigabyte is returned as "1 gigaoctet".
    /// </summary>
    [Fact]
    public void ReturnsSingularGigabyte() =>
        Assert.Equal("1 gigaoctet", ByteSize.FromGigabytes(1).ToFullWords());

    /// <summary>
    /// Tests that 10 gigabytes are returned as "10 gigaoctets".
    /// </summary>
    [Fact]
    public void ReturnsPluralGigabytes() =>
        Assert.Equal("10 gigaoctets", ByteSize.FromGigabytes(10).ToFullWords());

    /// <summary>
    /// Tests that 1 terabyte is returned as "1 téraoctet".
    /// </summary>
    [Fact]
    public void ReturnsSingularTerabyte() =>
        Assert.Equal("1 téraoctet", ByteSize.FromTerabytes(1).ToFullWords());

    /// <summary>
    /// Tests that 10 terabytes are returned as "10 téraoctets".
    /// </summary>
    [Fact]
    public void ReturnsPluralTerabytes() =>
        Assert.Equal("10 téraoctets", ByteSize.FromTerabytes(10).ToFullWords());

    /// <summary>
    /// Tests the formatted output of byte sizes to full words.
    /// </summary>
    /// <param name="input">The input byte size as a double.</param>
    /// <param name="format">The format string.</param>
    /// <param name="expectedValue">The expected full words output.</param>
    [Theory]
    [InlineData(229376, "B", "229376 octets")]
    [InlineData(229376, "# KB", "224 kilooctets")]
    public void ToFullWordsFormatted(double input, string format, string expectedValue) =>
        Assert.Equal(expectedValue, ByteSize.FromBytes(input).ToFullWords(format));
}