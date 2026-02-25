namespace de.Bytes;

/// <summary>
/// Unit tests for the <see cref="ByteSizeExtensions"/> class.
/// </summary>
[UseCulture("de-DE")]
public class ByteSizeExtensionsTests
{
    /// <summary>
    /// Tests the <see cref="Humanize(double, string?)"/> method for terabytes.
    /// </summary>
    /// <param name="input">The input value in terabytes.</param>
    /// <param name="format">The format string to use for humanization.</param>
    /// <param name="expectedValue">The expected humanized string value.</param>
    [Theory]
    [InlineData(2, null, "2 TB")]
    [InlineData(2, "GB", "2048 GB")]
    [InlineData(2.123, "#.#", "2,1 TB")]
    public void HumanizesTerabytes(double input, string? format, string expectedValue) =>
        Assert.Equal(expectedValue, input.Terabytes().Humanize(format));

    /// <summary>
    /// Tests the <see cref="Humanize(double, string?)"/> method for gigabytes.
    /// </summary>
    /// <param name="input">The input value in gigabytes.</param>
    /// <param name="format">The format string to use for humanization.</param>
    /// <param name="expectedValue">The expected humanized string value.</param>
    [Theory]
    [InlineData(0, null, "0 bit")]
    [InlineData(0, "GB", "0 GB")]
    [InlineData(2, null, "2 GB")]
    [InlineData(2, "MB", "2048 MB")]
    [InlineData(2.123, "#.##", "2,12 GB")]
    public void HumanizesGigabytes(double input, string? format, string expectedValue) =>
        Assert.Equal(expectedValue, input.Gigabytes().Humanize(format));

    /// <summary>
    /// Tests the <see cref="Humanize(double, string?)"/> method for megabytes.
    /// </summary>
    /// <param name="input">The input value in megabytes.</param>
    /// <param name="format">The format string to use for humanization.</param>
    /// <param name="expectedValue">The expected humanized string value.</param>
    [Theory]
    [InlineData(0, null, "0 bit")]
    [InlineData(0, "MB", "0 MB")]
    [InlineData(2, null, "2 MB")]
    [InlineData(2, "KB", "2048 kB")]
    [InlineData(2.123, "#", "2 MB")]
    public void HumanizesMegabytes(double input, string? format, string expectedValue) =>
        Assert.Equal(expectedValue, input.Megabytes().Humanize(format));

    /// <summary>
    /// Tests the <see cref="Humanize(double, string?)"/> method for kilobytes.
    /// </summary>
    /// <param name="input">The input value in kilobytes.</param>
    /// <param name="format">The format string to use for humanization.</param>
    /// <param name="expectedValue">The expected humanized string value.</param>
    [Theory]
    [InlineData(0, null, "0 bit")]
    [InlineData(0, "KB", "0 kB")]
    [InlineData(2, null, "2 kB")]
    [InlineData(2, "B", "2048 B")]
    [InlineData(2.123, "#.####", "2,123 kB")]
    public void HumanizesKilobytes(double input, string? format, string expectedValue) =>
        Assert.Equal(expectedValue, input.Kilobytes().Humanize(format));

    /// <summary>
    /// Tests the <see cref="Humanize(double, string?)"/> method for bytes.
    /// </summary>
    /// <param name="input">The input value in bytes.</param>
    /// <param name="format">The format string to use for humanization.</param>
    /// <param name="expectedValue">The expected humanized string value.</param>
    [Theory]
    [InlineData(0, null, "0 bit")]
    [InlineData(0, "#.##", "0 bit")]
    [InlineData(0, "#.## B", "0 B")]
    [InlineData(0, "B", "0 B")]
    [InlineData(2, null, "2 B")]
    [InlineData(2000, "KB", "1,95 kB")]
    [InlineData(2123, "#.##", "2,07 kB")]
    [InlineData(10000000, "KB", "9765,63 kB")]
    [InlineData(10000000, "#,##0 KB", "9.766 kB")]
    [InlineData(10000000, "#,##0.# KB", "9.765,6 kB")]
    public void HumanizesBytes(double input, string? format, string expectedValue) =>
        Assert.Equal(expectedValue, input.Bytes().Humanize(format));

    /// <summary>
    /// Tests the <see cref="Humanize(long, string?)"/> method for bits.
    /// </summary>
    /// <param name="input">The input value in bits.</param>
    /// <param name="format">The format string to use for humanization.</param>
    /// <param name="expectedValue">The expected humanized string value.</param>
    [Theory]
    [InlineData(0, null, "0 bit")]
    [InlineData(0, "b", "0 bit")]
    [InlineData(2, null, "2 bit")]
    [InlineData(12, "B", "1,5 B")]
    [InlineData(10000, "#.# KB", "1,2 kB")]
    public void HumanizesBits(long input, string? format, string expectedValue) =>
        Assert.Equal(expectedValue, input.Bits().Humanize(format));
}