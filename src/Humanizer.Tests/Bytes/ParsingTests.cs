[UseCulture("en")]
/// <summary>
/// Contains tests for parsing byte sizes from strings.
/// </summary>
public class ParsingTests
{
    /// <summary>
    /// Tests parsing a byte size from a string representation in kilobytes.
    /// </summary>
    [Fact]
    public void Parse() =>
        Assert.Equal(ByteSize.FromKilobytes(1020), ByteSize.Parse("1020KB"));

    /// <summary>
    /// Tests that TryParse returns false for null or empty strings.
    /// </summary>
    [Fact]
    public void TryParseReturnsFalseOnNullOrEmpty()
    {
        string? stringNull = null; // Get rid of redundant cast error
        Assert.False(ByteSize.TryParse(stringNull, out var result));
        Assert.Equal(default, result);

        Assert.False(ByteSize.TryParse(string.Empty, out result));
        Assert.Equal(default, result);

        Assert.False(ByteSize.TryParse(" \r\n\t", out result));
        Assert.Equal(default, result);

        Assert.False(ByteSize.TryParse(" \r\n\t".AsSpan(), out result));
        Assert.Equal(default, result);
    }

    /// <summary>
    /// Tests the TryParse method for valid byte size strings.
    /// </summary>
    [Fact]
    public void TryParse()
    {
        var resultBool = ByteSize.TryParse("1020KB", out var resultByteSize);
        Assert.True(resultBool);
        Assert.Equal(ByteSize.FromKilobytes(1020), resultByteSize);

        resultBool = ByteSize.TryParse("1020KB".AsSpan(), out resultByteSize);
        Assert.True(resultBool);
        Assert.Equal(ByteSize.FromKilobytes(1020), resultByteSize);
    }

    /// <summary>
    /// Tests the TryParse method with different culture information.
    /// </summary>
    /// <param name="value">The byte size string to parse.</param>
    /// <param name="cultureName">The name of the culture to use for parsing.</param>
    [Theory]
    [InlineData("2000.01KB", "")] // Invariant
    [InlineData("2,000.01KB", "")]
    [InlineData("+2000.01KB", "")]
    [InlineData("2000.01KB", "en")]
    [InlineData("2,000.01KB", "en")]
    [InlineData("+2000.01KB", "en")]
    [InlineData("2000,01KB", "de")]
    [InlineData("2.000,01KB", "de")]
    [InlineData("+2000,01KB", "de")]
    public void TryParseWithCultureInfo(string value, string cultureName)
    {
        var culture = new CultureInfo(cultureName);

        Assert.True(ByteSize.TryParse(value, culture, out var resultByteSize));
        Assert.Equal(ByteSize.FromKilobytes(2000.01), resultByteSize);
        Assert.Equal(resultByteSize, ByteSize.Parse(value, culture));

        Assert.True(ByteSize.TryParse(value.AsSpan(), culture, out resultByteSize));
        Assert.Equal(ByteSize.FromKilobytes(2000.01), resultByteSize);
        Assert.Equal(resultByteSize, ByteSize.Parse(value, culture));
    }

    /// <summary>
    /// Tests the TryParse method with a custom NumberFormatInfo.
    /// </summary>
    [Fact]
    public void TryParseWithNumberFormatInfo()
    {
        var numberFormat = new NumberFormatInfo
        {
            NumberDecimalSeparator = "_",
            NumberGroupSeparator = ";",
            NegativeSign = "−", // proper minus, not hyphen-minus
        };

        var value = "−2;000_01KB";

        Assert.True(ByteSize.TryParse(value, numberFormat, out var resultByteSize));
        Assert.Equal(ByteSize.FromKilobytes(-2000.01), resultByteSize);
        Assert.Equal(resultByteSize, ByteSize.Parse(value, numberFormat));

        Assert.True(ByteSize.TryParse(value.AsSpan(), numberFormat, out resultByteSize));
        Assert.Equal(ByteSize.FromKilobytes(-2000.01), resultByteSize);
        Assert.Equal(resultByteSize, ByteSize.Parse(value, numberFormat));
    }

    /// <summary>
    /// Tests the TryParse method with Arabic culture.
    /// </summary>
    [Fact]
    public void TryParseWithArabicCulture()
    {
        var arabic = new CultureInfo("ar");

        Assert.True(ByteSize.TryParse("0 b", arabic, out var resultByteSize));
        Assert.Equal(ByteSize.FromBits(0), resultByteSize);

        Assert.True(ByteSize.TryParse("100KB", arabic, out resultByteSize));
        Assert.Equal(ByteSize.FromKilobytes(100), resultByteSize);

        Assert.True(ByteSize.TryParse("0 b".AsSpan(), arabic, out resultByteSize));
        Assert.Equal(ByteSize.FromBits(0), resultByteSize);
    }

    /// <summary>
    /// Tests parsing a decimal byte size in megabytes.
    /// </summary>
    [Fact]
    public void ParseDecimalMegabytes() =>
        Assert.Equal(ByteSize.FromMegabytes(100.5), ByteSize.Parse("100.5MB"));

    /// <summary>
    /// Tests that TryParse returns false for invalid input values.
    /// </summary>
    /// <param name="input">The input string to parse.</param>
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    [InlineData("Unexpected Value")]
    [InlineData("1000")]
    [InlineData(" 1000 ")]
    [InlineData("KB")]
    [InlineData("1000.5b")] // Partial bits
    [InlineData("1000KBB")] // Bad suffix
    public void TryParseReturnsFalseOnBadValue(string input)
    {
        var resultBool = ByteSize.TryParse(input, out var resultByteSize);
        Assert.False(resultBool);
        Assert.Equal(new(), resultByteSize);

        resultBool = ByteSize.TryParse(input.AsSpan(), out resultByteSize);
        Assert.False(resultBool);
        Assert.Equal(new(), resultByteSize);

        Assert.Throws<FormatException>(() => ByteSize.Parse(input));
    }

    /// <summary>
    /// Tests parsing a byte size with lots of spaces.
    /// </summary>
    [Fact]
    public void TryParseWorksWithLotsOfSpaces() =>
        Assert.Equal(ByteSize.FromKilobytes(100), ByteSize.Parse(" 100 KB "));

    /// <summary>
    /// Tests that Parse throws an ArgumentNullException for null input.
    /// </summary>
    [Fact]
    public void ParseThrowsOnNull() =>
        Assert.Throws<ArgumentNullException>(() => ByteSize.Parse(null!));

    /// <summary>
    /// Tests parsing a byte size in bits.
    /// </summary>
    [Fact]
    public void ParseBits() =>
        Assert.Equal(ByteSize.FromBits(1), ByteSize.Parse("1b"));

    /// <summary>
    /// Tests parsing a byte size in bytes.
    /// </summary>
    [Fact]
    public void ParseBytes() =>
        Assert.Equal(ByteSize.FromBytes(1), ByteSize.Parse("1B"));

    /// <summary>
    /// Tests parsing a byte size in kilobytes.
    /// </summary>
    [Fact]
    public void ParseKilobytes() =>
        Assert.Equal(ByteSize.FromKilobytes(1020), ByteSize.Parse("1020KB"));

    /// <summary>
    /// Tests parsing a byte size in megabytes.
    /// </summary>
    [Fact]
    public void ParseMegabytes() =>
        Assert.Equal(ByteSize.FromMegabytes(1000), ByteSize.Parse("1000MB"));

    /// <summary>
    /// Tests parsing a byte size in gigabytes.
    /// </summary>
    [Fact]
    public void ParseGigabytes() =>
        Assert.Equal(ByteSize.FromGigabytes(805), ByteSize.Parse("805GB"));

    /// <summary>
    /// Tests parsing a byte size in terabytes.
    /// </summary>
    [Fact]
    public void ParseTerabytes() =>
        Assert.Equal(ByteSize.FromTerabytes(100), ByteSize.Parse("100TB"));
}