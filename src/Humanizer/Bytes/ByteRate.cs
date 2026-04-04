namespace Humanizer;

/// <summary>
/// Class to hold a ByteSize and a measurement interval, for the purpose of calculating the rate of transfer.
/// </summary>
/// <remarks>
/// Create a ByteRate with given quantity of bytes across an interval.
/// </remarks>
public class ByteRate
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ByteRate"/> class.
    /// </summary>
    /// <param name="size">The quantity of bytes.</param>
    /// <param name="interval">The time interval over which the bytes were transferred.</param>
    public ByteRate(ByteSize size, TimeSpan interval)
    {
        Size = size;
        Interval = interval;
    }

    /// <summary>
    /// Quantity of bytes.
    /// </summary>
    public ByteSize Size { get; } 

    /// <summary>
    /// Interval that bytes were transferred in.
    /// </summary>
    public TimeSpan Interval { get; } 

    /// <summary>
    /// Calculate rate for the quantity of bytes and interval defined by this instance.
    /// </summary>
    /// <param name="timeUnit">Unit of time to calculate rate for (defaults is per second).</param>
    /// <returns>A human-readable string representing the byte rate.</returns>
    public string Humanize(TimeUnit timeUnit = TimeUnit.Second) =>
        Humanize(null, timeUnit);

    /// <summary>
    /// Calculate rate for the quantity of bytes and interval defined by this instance.
    /// </summary>
    /// <param name="format">The string format to use for the number of bytes.</param>
    /// <param name="timeUnit">Unit of time to calculate rate for (defaults is per second).</param>
    /// <param name="culture">Culture to use. If null, current thread's UI culture is used.</param>
    /// <returns>A human-readable string representing the byte rate.</returns>
    /// <exception cref="NotSupportedException">Thrown when the specified time unit is not supported.</exception>
    public string Humanize(string? format, TimeUnit timeUnit = TimeUnit.Second, CultureInfo? culture = null)
    {
        var displayInterval = timeUnit switch
        {
            TimeUnit.Second => TimeSpan.FromSeconds(1),
            TimeUnit.Minute => TimeSpan.FromMinutes(1),
            TimeUnit.Hour => TimeSpan.FromHours(1),
            _ => throw new NotSupportedException("timeUnit must be Second, Minute, or Hour"),
        };
        return new ByteSize(Size.Bytes / Interval.TotalSeconds * displayInterval.TotalSeconds)
            .Humanize(format, culture) + '/' + timeUnit.ToSymbol(culture);
    }
}