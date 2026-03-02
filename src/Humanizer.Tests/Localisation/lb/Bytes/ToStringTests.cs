namespace lb.Bytes;

/// <summary>
/// Contains unit tests for the <see cref="ByteSize"/> class, specifically testing the 
/// <see cref="ToString"/> method for various byte size conversions.
/// </summary>
[UseCulture("lb-LU")]
public class ToStringTests
{
    /// <summary>
    /// Tests that the largest metric suffix is returned correctly.
    /// </summary>
    [Fact]
    public void ReturnsLargestMetricSuffix() =>
        Assert.Equal("10,5 KB", ByteSize.FromKilobytes(10.5).ToString());

    /// <summary>
    /// Tests that the default number format is returned correctly.
    /// </summary>
    [Fact]
    public void ReturnsDefaultNumberFormat() =>
        Assert.Equal("10,5 KB", ByteSize.FromKilobytes(10.5).ToString("KB"));

    /// <summary>
    /// Tests that a provided number format is returned correctly.
    /// </summary>
    /// <remarks>
    /// This test checks the formatting of the byte size with a custom format string.
    /// </remarks>
    [Fact]
    public void ReturnsProvidedNumberFormat() =>
        Assert.Equal("10,1234 KB", ByteSize.FromKilobytes(10.1234).ToString("#.#### KB"));

    /// <summary>
    /// Tests that the byte size in bits is returned correctly.
    /// </summary>
    [Fact]
    public void ReturnsBits() =>
        Assert.Equal("10 bit", ByteSize.FromBits(10).ToString("##.#### b"));

    /// <summary>
    /// Tests that the byte size in bytes is returned correctly.
    /// </summary>
    [Fact]
    public void ReturnsBytes() =>
        Assert.Equal("10 B", ByteSize.FromBytes(10).ToString("##.#### B"));

    /// <summary>
    /// Tests that the byte size in kilobytes is returned correctly.
    /// </summary>
    [Fact]
    public void ReturnsKilobytes() =>
        Assert.Equal("10 KB", ByteSize.FromKilobytes(10).ToString("##.#### KB"));

    /// <summary>
    /// Tests that the byte size in megabytes is returned correctly.
    /// </summary>
    [Fact]
    public void ReturnsMegabytes() =>
        Assert.Equal("10 MB", ByteSize.FromMegabytes(10).ToString("##.#### MB"));

    /// <summary>
    /// Tests that the byte size in gigabytes is returned correctly.
    /// </summary>
    [Fact]
    public void ReturnsGigabytes() =>
        Assert.Equal("10 GB", ByteSize.FromGigabytes(10).ToString("##.#### GB"));

    /// <summary>
    /// Tests that the byte size in terabytes is returned correctly.
    /// </summary>
    [Fact]
    public void ReturnsTerabytes() =>
        Assert.Equal("10 TB", ByteSize.FromTerabytes(10).ToString("##.#### TB"));

    /// <summary>
    /// Tests that the selected format for terabytes is returned correctly.
    /// </summary>
    [Fact]
    public void ReturnsSelectedFormat() =>
        Assert.Equal("10,0 TB", ByteSize.FromTerabytes(10).ToString("0.0 TB"));

    /// <summary>
    /// Tests that the largest metric prefix larger than zero is returned correctly.
    /// </summary>
    [Fact]
    public void ReturnsLargestMetricPrefixLargerThanZero() =>
        Assert.Equal("512 KB", ByteSize.FromMegabytes(.5).ToString("#.#"));

    /// <summary>
    /// Tests that the largest metric prefix larger than zero is returned correctly for negative values.
    /// </summary>
    [Fact]
    public void ReturnsLargestMetricPrefixLargerThanZeroForNegativeValues() =>
        Assert.Equal("-512 KB", ByteSize.FromMegabytes(-.5).ToString("#.#"));

    /// <summary>
    /// Tests that bytes can be returned via general format.
    /// </summary>
    [Fact]
    public void ReturnsBytesViaGeneralFormat() =>
        Assert.Equal("10 B", $"{ByteSize.FromBytes(10)}");
}