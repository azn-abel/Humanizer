namespace @is.Bytes;

/// <summary>
/// Unit tests for the <see cref="ByteSize"/> class to verify the conversion of byte sizes to full words in Icelandic.
/// </summary>
[UseCulture("is")]
public class ToFullWordsTests
{
    /// <summary>
    /// Tests that a single bit is correctly converted to full words.
    /// </summary>
    [Fact]
    public void ReturnsSingularBit() =>
        Assert.Equal("1 biti", ByteSize.FromBits(1).ToFullWords());

    /// <summary>
    /// Tests that multiple bits are correctly converted to full words.
    /// </summary>
    [Fact]
    public void ReturnsPluralBits() =>
        Assert.Equal("2 biti", ByteSize.FromBits(2).ToFullWords());

    /// <summary>
    /// Tests that a single byte is correctly converted to full words.
    /// </summary>
    [Fact]
    public void ReturnsSingularByte() =>
        Assert.Equal("1 bæti", ByteSize.FromBytes(1).ToFullWords());

    /// <summary>
    /// Tests that multiple bytes are correctly converted to full words.
    /// </summary>
    [Fact]
    public void ReturnsPluralBytes() =>
        Assert.Equal("10 bæti", ByteSize.FromBytes(10).ToFullWords());

    /// <summary>
    /// Tests that a single kilobyte is correctly converted to full words.
    /// </summary>
    [Fact]
    public void ReturnsSingularKiloByte() =>
        Assert.Equal("1 kílóbæti", ByteSize.FromKilobytes(1).ToFullWords());

    /// <summary>
    /// Tests that multiple kilobytes are correctly converted to full words.
    /// </summary>
    [Fact]
    public void ReturnsPluralKilobytes() =>
        Assert.Equal("10 kílóbæti", ByteSize.FromKilobytes(10).ToFullWords());

    /// <summary>
    /// Tests that a single megabyte is correctly converted to full words.
    /// </summary>
    [Fact]
    public void ReturnsSingularMegabyte() =>
        Assert.Equal("1 megabæti", ByteSize.FromMegabytes(1).ToFullWords());

    /// <summary>
    /// Tests that multiple megabytes are correctly converted to full words.
    /// </summary>
    [Fact]
    public void ReturnsPluralMegabytes() =>
        Assert.Equal("10 megabæti", ByteSize.FromMegabytes(10).ToFullWords());

    /// <summary>
    /// Tests that a single gigabyte is correctly converted to full words.
    /// </summary>
    [Fact]
    public void ReturnsSingularGigabyte() =>
        Assert.Equal("1 gígabæti", ByteSize.FromGigabytes(1).ToFullWords());

    /// <summary>
    /// Tests that multiple gigabytes are correctly converted to full words.
    /// </summary>
    [Fact]
    public void ReturnsPluralGigabytes() =>
        Assert.Equal("10 gígabæti", ByteSize.FromGigabytes(10).ToFullWords());

    /// <summary>
    /// Tests that a single terabyte is correctly converted to full words.
    /// </summary>
    [Fact]
    public void ReturnsSingularTerabyte() =>
        Assert.Equal("1 terabæti", ByteSize.FromTerabytes(1).ToFullWords());

    /// <summary>
    /// Tests that multiple terabytes are correctly converted to full words.
    /// </summary>
    [Fact]
    public void ReturnsPluralTerabytes() =>
        Assert.Equal("10 terabæti", ByteSize.FromTerabytes(10).ToFullWords());

    /// <summary>
    /// Tests the formatted conversion of byte sizes to full words.
    /// </summary>
    /// <param name="input">The byte size input.</param>
    /// <param name="format">The format string to apply.</param>
    /// <param name="expectedValue">The expected full words output.</param>
    [Theory]
    [InlineData(229376, "B", "229376 bæti")]
    [InlineData(229376, "# KB", "224 kílóbæti")]
    public void ToFullWordsFormatted(double input, string format, string expectedValue) =>
        Assert.Equal(expectedValue, ByteSize.FromBytes(input).ToFullWords(format));
}