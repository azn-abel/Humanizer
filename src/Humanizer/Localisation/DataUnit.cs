namespace Humanizer;

/// <summary>
/// Represents the various data units used in data measurement.
/// </summary>
public enum DataUnit
{
    /// <summary>
    /// Represents a single bit of data.
    /// </summary>
    Bit,

    /// <summary>
    /// Represents a byte, which is 8 bits of data.
    /// </summary>
    Byte,

    /// <summary>
    /// Represents a kilobyte, which is 1024 bytes of data.
    /// </summary>
    Kilobyte,

    /// <summary>
    /// Represents a megabyte, which is 1024 kilobytes of data.
    /// </summary>
    Megabyte,

    /// <summary>
    /// Represents a gigabyte, which is 1024 megabytes of data.
    /// </summary>
    Gigabyte,

    /// <summary>
    /// Represents a terabyte, which is 1024 gigabytes of data.
    /// </summary>
    Terabyte
}