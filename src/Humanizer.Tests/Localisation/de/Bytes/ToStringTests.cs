namespace de.Bytes;

/// <summary>
/// Contains unit tests for the <see cref="ByteSize"/> class, specifically testing the 
/// <see cref="ToString"/> method for various byte size formats.
/// </summary>
[UseCulture("de-DE")]
public class ToStringTests
{
    /// <summary>
    /// Tests that the <see cref="ByteSize.ToString"/> method returns the largest metric suffix.
    /// </summary>
    [Fact]
    public void ReturnsLargestMetricSuffix() =>
        Assert.Equal("10,5 kB", ByteSize.FromKilobytes(10.5).ToString());

    /// <summary>
    /// Tests that the <see cref="ByteSize.ToString"/> method returns the default number format.
    /// </summary>
    [Fact]
    public void ReturnsDefaultNumberFormat() =>
        Assert.Equal("10,5 kB", ByteSize.FromKilobytes(10.5).ToString("KB"));

    /// <summary>
    /// Tests that the <see cref="ByteSize.ToString"/> method returns the provided number format.
    /// </summary>
    /// <remarks>
    /// This test checks the formatting with a custom numeric format string.
    /// </remarks>
    [Fact]
    public void ReturnsProvidedNumberFormat() =>
        Assert.Equal("10,1234 kB", ByteSize.FromKilobytes(10.1234).ToString("#.#### KB"));

    /// <summary>
    /// Tests that the <see cref="ByteSize.ToString"/> method returns the correct format for bits.
    /// </summary>
    [Fact]
    public void ReturnsBits() =>
        Assert.Equal("10 bit", ByteSize.FromBits(10).ToString("##.#### b"));

    /// <summary>
    /// Tests that the <see cref="ByteSize.ToString"/> method returns the correct format for bytes.
    /// </summary>
    [Fact]
    public void ReturnsBytes() =>
        Assert.Equal("10 B", ByteSize.FromBytes(10).ToString("##.#### B"));

    /// <summary>
    /// Tests that the <see cref="ByteSize.ToString"/> method returns the correct format for kilobytes.
    /// </summary>
    [Fact]
    public void ReturnsKilobytes() =>
        Assert.Equal("10 kB", ByteSize.FromKilobytes(10).ToString("##.#### KB"));

    /// <summary>
    /// Tests that the <see cref="ByteSize.ToString"/> method returns the correct format for megabytes.
    /// </summary>
    [Fact]
    public void ReturnsMegabytes() =>
        Assert.Equal("10 MB", ByteSize.FromMegabytes(10).ToString("##.#### MB"));

    /// <summary>
    /// Tests that the <see cref="ByteSize.ToString"/> method returns the correct format for gigabytes.
    /// </summary>
    [Fact]
    public void ReturnsGigabytes() =>
        Assert.Equal("10 GB", ByteSize.FromGigabytes(10).ToString("##.#### GB"));

    /// <summary>
    /// Tests that the <see cref="ByteSize.ToString"/> method returns the correct format for terabytes.
    /// </summary>
    [Fact]
    public void ReturnsTerabytes() =>
        Assert.Equal("10 TB", ByteSize.FromTerabytes(10).ToString("##.#### TB"));

    /// <summary>
    /// Tests that the <see cref="ByteSize.ToString"/> method returns the selected format for terabytes.
    /// </summary>
    [Fact]
    public void ReturnsSelectedFormat() =>
        Assert.Equal("10,0 TB", ByteSize.FromTerabytes(10).ToString("0.0 TB"));

    /// <summary>
    /// Tests that the <see cref="ByteSize.ToString"/> method returns the largest metric prefix larger than zero.
    /// </summary>
    [Fact]
    public void ReturnsLargestMetricPrefixLargerThanZero() =>
        Assert.Equal("512 kB", ByteSize.FromMegabytes(.5).ToString("#.#"));

    /// <summary>
    /// Tests that the <see cref="ByteSize.ToString"/> method returns the largest metric prefix larger than zero for negative values.
    /// </summary>
    [Fact]
    public void ReturnsLargestMetricPrefixLargerThanZeroForNegativeValues() =>
        Assert.Equal("-512 kB", ByteSize.FromMegabytes(-.5).ToString("#.#"));

    /// <summary>
    /// Tests that the <see cref="ByteSize.ToString"/> method returns bytes via general format.
    /// </summary>
    [Fact]
    public void ReturnsBytesViaGeneralFormat() =>
        Assert.Equal("10 B", $"{ByteSize.FromBytes(10)}");
}