namespace ruRU.Bytes;

/// <summary>
/// Contains unit tests for the <see cref="ByteSize"/> class, specifically testing the 
/// <see cref="ToFullWords"/> method for various byte sizes in the Russian language.
/// </summary>
[UseCulture("ru-RU")]
public class ToFullWordsTests
{
    /// <summary>
    /// Tests that the <see cref="ToFullWords"/> method returns the correct singular 
    /// representation for 1 bit.
    /// </summary>
    [Fact]
    public void ReturnsSingularBit() =>
        Assert.Equal("1 бит", ByteSize.FromBits(1).ToFullWords());

    /// <summary>
    /// Tests that the <see cref="ToFullWords"/> method returns the correct plural 
    /// representation for 2 bits.
    /// </summary>
    [Fact]
    public void ReturnsPluralBits() =>
        Assert.Equal("2 бит", ByteSize.FromBits(2).ToFullWords());

    /// <summary>
    /// Tests that the <see cref="ToFullWords"/> method returns the correct singular 
    /// representation for 1 byte.
    /// </summary>
    [Fact]
    public void ReturnsSingularByte() =>
        Assert.Equal("1 байт", ByteSize.FromBytes(1).ToFullWords());

    /// <summary>
    /// Tests that the <see cref="ToFullWords"/> method returns the correct plural 
    /// representation for 10 bytes.
    /// </summary>
    [Fact]
    public void ReturnsPluralBytes() =>
        Assert.Equal("10 байт", ByteSize.FromBytes(10).ToFullWords());

    /// <summary>
    /// Tests that the <see cref="ToFullWords"/> method returns the correct singular 
    /// representation for 1 kilobyte.
    /// </summary>
    [Fact]
    public void ReturnsSingularKiloByte() =>
        Assert.Equal("1 килобайт", ByteSize.FromKilobytes(1).ToFullWords());

    /// <summary>
    /// Tests that the <see cref="ToFullWords"/> method returns the correct plural 
    /// representation for 10 kilobytes.
    /// </summary>
    [Fact]
    public void ReturnsPluralKilobytes() =>
        Assert.Equal("10 килобайт", ByteSize.FromKilobytes(10).ToFullWords());

    /// <summary>
    /// Tests that the <see cref="ToFullWords"/> method returns the correct singular 
    /// representation for 1 megabyte.
    /// </summary>
    [Fact]
    public void ReturnsSingularMegabyte() =>
        Assert.Equal("1 мегабайт", ByteSize.FromMegabytes(1).ToFullWords());

    /// <summary>
    /// Tests that the <see cref="ToFullWords"/> method returns the correct plural 
    /// representation for 10 megabytes.
    /// </summary>
    [Fact]
    public void ReturnsPluralMegabytes() =>
        Assert.Equal("10 мегабайт", ByteSize.FromMegabytes(10).ToFullWords());

    /// <summary>
    /// Tests that the <see cref="ToFullWords"/> method returns the correct singular 
    /// representation for 1 gigabyte.
    /// </summary>
    [Fact]
    public void ReturnsSingularGigabyte() =>
        Assert.Equal("1 гигабайт", ByteSize.FromGigabytes(1).ToFullWords());

    /// <summary>
    /// Tests that the <see cref="ToFullWords"/> method returns the correct plural 
    /// representation for 10 gigabytes.
    /// </summary>
    [Fact]
    public void ReturnsPluralGigabytes() =>
        Assert.Equal("10 гигабайт", ByteSize.FromGigabytes(10).ToFullWords());

    /// <summary>
    /// Tests that the <see cref="ToFullWords"/> method returns the correct singular 
    /// representation for 1 terabyte.
    /// </summary>
    [Fact]
    public void ReturnsSingularTerabyte() =>
        Assert.Equal("1 терабайт", ByteSize.FromTerabytes(1).ToFullWords());

    /// <summary>
    /// Tests that the <see cref="ToFullWords"/> method returns the correct plural 
    /// representation for 10 terabytes.
    /// </summary>
    [Fact]
    public void ReturnsPluralTerabytes() =>
        Assert.Equal("10 терабайт", ByteSize.FromTerabytes(10).ToFullWords());

    /// <summary>
    /// Tests the <see cref="ToFullWords"/> method with formatted output for various 
    /// input values.
    /// </summary>
    /// <param name="input">The input byte size as a double.</param>
    /// <param name="format">The format string to apply.</param>
    /// <param name="expectedValue">The expected formatted output string.</param>
    [Theory]
    [InlineData(229376, "B", "229376 байт")]
    [InlineData(229376, "# KB", "224 килобайт")]
    public void ToFullWordsFormatted(double input, string format, string expectedValue) =>
        Assert.Equal(expectedValue, ByteSize.FromBytes(input).ToFullWords(format));
}