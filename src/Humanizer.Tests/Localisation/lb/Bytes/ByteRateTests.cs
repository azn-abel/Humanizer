namespace lb.Bytes;

/// <summary>
/// Contains tests for humanizing byte rates.
/// </summary>
[UseCulture("lb-LU")]
public class ByteRateTests
{
    /// <summary>
    /// Tests the humanization of byte rates based on input bytes and time interval.
    /// </summary>
    /// <param name="inputBytes">The number of bytes to convert.</param>
    /// <param name="perSeconds">The time interval in seconds.</param>
    /// <param name="expectedValue">The expected humanized rate string.</param>
    [Theory]
    [InlineData(400, 1, "400 B/s")]
    [InlineData(4 * 1024, 1, "4 KB/s")]
    [InlineData(4 * 1024 * 1024, 1, "4 MB/s")]
    [InlineData(4 * 2 * 1024 * 1024, 2, "4 MB/s")]
    [InlineData(4 * 1024, 0.1, "40 KB/s")]
    [InlineData(15 * 60 * 1024 * 1024, 60, "15 MB/s")]
    public void HumanizesRates(long inputBytes, double perSeconds, string expectedValue)
    {
        var size = new ByteSize(inputBytes);
        var interval = TimeSpan.FromSeconds(perSeconds);

        var rate = size
            .Per(interval)
            .Humanize();

        Assert.Equal(expectedValue, rate);
    }

    /// <summary>
    /// Tests the humanization of byte rates with different time units.
    /// </summary>
    /// <param name="megabytes">The number of megabytes to convert.</param>
    /// <param name="measurementIntervalSeconds">The measurement interval in seconds.</param>
    /// <param name="displayInterval">The time unit to display the rate in.</param>
    /// <param name="expectedValue">The expected humanized rate string.</param>
    [Theory]
    [InlineData(1, 1, TimeUnit.Second, "1 MB/s")]
    [InlineData(1, 60, TimeUnit.Minute, "1 MB/min")]
    [InlineData(1, 60 * 60, TimeUnit.Hour, "1 MB/h")]
    [InlineData(10, 1, TimeUnit.Second, "10 MB/s")]
    [InlineData(10, 60, TimeUnit.Minute, "10 MB/min")]
    [InlineData(10, 60 * 60, TimeUnit.Hour, "10 MB/h")]
    [InlineData(1, 10 * 1, TimeUnit.Second, "102,4 KB/s")]
    [InlineData(1, 10 * 60, TimeUnit.Minute, "102,4 KB/min")]
    [InlineData(1, 10 * 60 * 60, TimeUnit.Hour, "102,4 KB/h")]
    public void TimeUnitTests(long megabytes, double measurementIntervalSeconds, TimeUnit displayInterval, string expectedValue)
    {
        var size = ByteSize.FromMegabytes(megabytes);
        var measurementInterval = TimeSpan.FromSeconds(measurementIntervalSeconds);

        var rate = size.Per(measurementInterval);
        var text = rate.Humanize(displayInterval);

        Assert.Equal(expectedValue, text);
    }

    /// <summary>
    /// Tests the humanization of byte rates with formatted time units.
    /// </summary>
    /// <param name="bytes">The number of bytes to convert.</param>
    /// <param name="measurementIntervalSeconds">The measurement interval in seconds.</param>
    /// <param name="displayInterval">The time unit to display the rate in.</param>
    /// <param name="format">The format string for the output.</param>
    /// <param name="expectedValue">The expected humanized rate string.</param>
    [Theory]
    [InlineData(19854651984, 1, TimeUnit.Second, null, "18,49 GB/s")]
    [InlineData(19854651984, 1, TimeUnit.Second, "#.##", "18,49 GB/s")]
    public void FormattedTimeUnitTests(long bytes, int measurementIntervalSeconds, TimeUnit displayInterval, string? format, string expectedValue)
    {
        var size = ByteSize.FromBytes(bytes);
        var measurementInterval = TimeSpan.FromSeconds(measurementIntervalSeconds);
        var rate = size.Per(measurementInterval);
        var text = rate.Humanize(format, displayInterval);

        Assert.Equal(expectedValue, text);
    }

    /// <summary>
    /// Tests that an exception is thrown for unsupported time units.
    /// </summary>
    /// <param name="units">The time unit to test.</param>
    [Theory]
    [InlineData(TimeUnit.Millisecond)]
    [InlineData(TimeUnit.Day)]
    [InlineData(TimeUnit.Month)]
    [InlineData(TimeUnit.Week)]
    [InlineData(TimeUnit.Year)]
    public void ThrowsOnUnsupportedData(TimeUnit units)
    {
        var dummyRate = ByteSize
            .FromBits(1)
            .Per(TimeSpan.FromSeconds(1));

        Assert.Throws<NotSupportedException>(() => dummyRate.Humanize(units));
    }
}