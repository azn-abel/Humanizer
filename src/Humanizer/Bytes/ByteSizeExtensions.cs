// ReSharper disable once CheckNamespace
namespace Humanizer;

/// <summary>
/// Provides extension methods for <see cref="ByteSize"/>.
/// </summary>
public static class ByteSizeExtensions
{
    /// <summary>
    /// Considers input as bits and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The byte value representing bits.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in bits.</returns>
    public static ByteSize Bits(this byte input) =>
        ByteSize.FromBits(input);

    /// <summary>
    /// Considers input as bits and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The sbyte value representing bits.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in bits.</returns>
    public static ByteSize Bits(this sbyte input) =>
        ByteSize.FromBits(input);

    /// <summary>
    /// Considers input as bits and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The short value representing bits.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in bits.</returns>
    public static ByteSize Bits(this short input) =>
        ByteSize.FromBits(input);

    /// <summary>
    /// Considers input as bits and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The ushort value representing bits.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in bits.</returns>
    public static ByteSize Bits(this ushort input) =>
        ByteSize.FromBits(input);

    /// <summary>
    /// Considers input as bits and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The int value representing bits.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in bits.</returns>
    public static ByteSize Bits(this int input) =>
        ByteSize.FromBits(input);

    /// <summary>
    /// Considers input as bits and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The uint value representing bits.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in bits.</returns>
    public static ByteSize Bits(this uint input) =>
        ByteSize.FromBits(input);

    /// <summary>
    /// Considers input as bits and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The long value representing bits.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in bits.</returns>
    public static ByteSize Bits(this long input) =>
        ByteSize.FromBits(input);

    /// <summary>
    /// Considers input as bytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The byte value representing bytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in bytes.</returns>
    public static ByteSize Bytes(this byte input) =>
        ByteSize.FromBytes(input);

    /// <summary>
    /// Considers input as bytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The sbyte value representing bytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in bytes.</returns>
    public static ByteSize Bytes(this sbyte input) =>
        ByteSize.FromBytes(input);

    /// <summary>
    /// Considers input as bytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The short value representing bytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in bytes.</returns>
    public static ByteSize Bytes(this short input) =>
        ByteSize.FromBytes(input);

    /// <summary>
    /// Considers input as bytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The ushort value representing bytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in bytes.</returns>
    public static ByteSize Bytes(this ushort input) =>
        ByteSize.FromBytes(input);

    /// <summary>
    /// Considers input as bytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The int value representing bytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in bytes.</returns>
    public static ByteSize Bytes(this int input) =>
        ByteSize.FromBytes(input);

    /// <summary>
    /// Considers input as bytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The uint value representing bytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in bytes.</returns>
    public static ByteSize Bytes(this uint input) =>
        ByteSize.FromBytes(input);

    /// <summary>
    /// Considers input as bytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The double value representing bytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in bytes.</returns>
    public static ByteSize Bytes(this double input) =>
        ByteSize.FromBytes(input);

    /// <summary>
    /// Considers input as bytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The long value representing bytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in bytes.</returns>
    public static ByteSize Bytes(this long input) =>
        ByteSize.FromBytes(input);

    /// <summary>
    /// Considers input as kilobytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The byte value representing kilobytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in kilobytes.</returns>
    public static ByteSize Kilobytes(this byte input) =>
        ByteSize.FromKilobytes(input);

    /// <summary>
    /// Considers input as kilobytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The sbyte value representing kilobytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in kilobytes.</returns>
    public static ByteSize Kilobytes(this sbyte input) =>
        ByteSize.FromKilobytes(input);

    /// <summary>
    /// Considers input as kilobytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The short value representing kilobytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in kilobytes.</returns>
    public static ByteSize Kilobytes(this short input) =>
        ByteSize.FromKilobytes(input);

    /// <summary>
    /// Considers input as kilobytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The ushort value representing kilobytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in kilobytes.</returns>
    public static ByteSize Kilobytes(this ushort input) =>
        ByteSize.FromKilobytes(input);

    /// <summary>
    /// Considers input as kilobytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The int value representing kilobytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in kilobytes.</returns>
    public static ByteSize Kilobytes(this int input) =>
        ByteSize.FromKilobytes(input);

    /// <summary>
    /// Considers input as kilobytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The uint value representing kilobytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in kilobytes.</returns>
    public static ByteSize Kilobytes(this uint input) =>
        ByteSize.FromKilobytes(input);

    /// <summary>
    /// Considers input as kilobytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The double value representing kilobytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in kilobytes.</returns>
    public static ByteSize Kilobytes(this double input) =>
        ByteSize.FromKilobytes(input);

    /// <summary>
    /// Considers input as kilobytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The long value representing kilobytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in kilobytes.</returns>
    public static ByteSize Kilobytes(this long input) =>
        ByteSize.FromKilobytes(input);

    /// <summary>
    /// Considers input as megabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The byte value representing megabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in megabytes.</returns>
    public static ByteSize Megabytes(this byte input) =>
        ByteSize.FromMegabytes(input);

    /// <summary>
    /// Considers input as megabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The sbyte value representing megabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in megabytes.</returns>
    public static ByteSize Megabytes(this sbyte input) =>
        ByteSize.FromMegabytes(input);

    /// <summary>
    /// Considers input as megabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The short value representing megabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in megabytes.</returns>
    public static ByteSize Megabytes(this short input) =>
        ByteSize.FromMegabytes(input);

    /// <summary>
    /// Considers input as megabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The ushort value representing megabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in megabytes.</returns>
    public static ByteSize Megabytes(this ushort input) =>
        ByteSize.FromMegabytes(input);

    /// <summary>
    /// Considers input as megabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The int value representing megabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in megabytes.</returns>
    public static ByteSize Megabytes(this int input) =>
        ByteSize.FromMegabytes(input);

    /// <summary>
    /// Considers input as megabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The uint value representing megabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in megabytes.</returns>
    public static ByteSize Megabytes(this uint input) =>
        ByteSize.FromMegabytes(input);

    /// <summary>
    /// Considers input as megabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The double value representing megabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in megabytes.</returns>
    public static ByteSize Megabytes(this double input) =>
        ByteSize.FromMegabytes(input);

    /// <summary>
    /// Considers input as megabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The long value representing megabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in megabytes.</returns>
    public static ByteSize Megabytes(this long input) =>
        ByteSize.FromMegabytes(input);

    /// <summary>
    /// Considers input as gigabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The byte value representing gigabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in gigabytes.</returns>
    public static ByteSize Gigabytes(this byte input) =>
        ByteSize.FromGigabytes(input);

    /// <summary>
    /// Considers input as gigabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The sbyte value representing gigabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in gigabytes.</returns>
    public static ByteSize Gigabytes(this sbyte input) =>
        ByteSize.FromGigabytes(input);

    /// <summary>
    /// Considers input as gigabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The short value representing gigabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in gigabytes.</returns>
    public static ByteSize Gigabytes(this short input) =>
        ByteSize.FromGigabytes(input);

    /// <summary>
    /// Considers input as gigabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The ushort value representing gigabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in gigabytes.</returns>
    public static ByteSize Gigabytes(this ushort input) =>
        ByteSize.FromGigabytes(input);

    /// <summary>
    /// Considers input as gigabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The int value representing gigabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in gigabytes.</returns>
    public static ByteSize Gigabytes(this int input) =>
        ByteSize.FromGigabytes(input);

    /// <summary>
    /// Considers input as gigabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The uint value representing gigabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in gigabytes.</returns>
    public static ByteSize Gigabytes(this uint input) =>
        ByteSize.FromGigabytes(input);

    /// <summary>
    /// Considers input as gigabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The double value representing gigabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in gigabytes.</returns>
    public static ByteSize Gigabytes(this double input) =>
        ByteSize.FromGigabytes(input);

    /// <summary>
    /// Considers input as gigabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The long value representing gigabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in gigabytes.</returns>
    public static ByteSize Gigabytes(this long input) =>
        ByteSize.FromGigabytes(input);

    /// <summary>
    /// Considers input as terabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The byte value representing terabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in terabytes.</returns>
    public static ByteSize Terabytes(this byte input) =>
        ByteSize.FromTerabytes(input);

    /// <summary>
    /// Considers input as terabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The sbyte value representing terabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in terabytes.</returns>
    public static ByteSize Terabytes(this sbyte input) =>
        ByteSize.FromTerabytes(input);

    /// <summary>
    /// Considers input as terabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The short value representing terabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in terabytes.</returns>
    public static ByteSize Terabytes(this short input) =>
        ByteSize.FromTerabytes(input);

    /// <summary>
    /// Considers input as terabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The ushort value representing terabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in terabytes.</returns>
    public static ByteSize Terabytes(this ushort input) =>
        ByteSize.FromTerabytes(input);

    /// <summary>
    /// Considers input as terabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The int value representing terabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in terabytes.</returns>
    public static ByteSize Terabytes(this int input) =>
        ByteSize.FromTerabytes(input);

    /// <summary>
    /// Considers input as terabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The uint value representing terabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in terabytes.</returns>
    public static ByteSize Terabytes(this uint input) =>
        ByteSize.FromTerabytes(input);

    /// <summary>
    /// Considers input as terabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The double value representing terabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in terabytes.</returns>
    public static ByteSize Terabytes(this double input) =>
        ByteSize.FromTerabytes(input);

    /// <summary>
    /// Considers input as terabytes and converts it to <see cref="ByteSize"/>.
    /// </summary>
    /// <param name="input">The long value representing terabytes.</param>
    /// <returns>A <see cref="ByteSize"/> representing the input in terabytes.</returns>
    public static ByteSize Terabytes(this long input) =>
        ByteSize.FromTerabytes(input);

    /// <summary>
    /// Turns a byte quantity into human readable form, e.g., "2 GB".
    /// </summary>
    /// <param name="input">The <see cref="ByteSize"/> to humanize.</param>
    /// <param name="format">The string format to use, or <c>null</c> for default formatting.</param>
    /// <returns>A human-readable string representation of the byte quantity.</returns>
    public static string Humanize(this ByteSize input, string? format = null) =>
        string.IsNullOrWhiteSpace(format) ? input.ToString() : input.ToString(format);

    /// <summary>
    /// Turns a byte quantity into human readable form, e.g., "2 GB".
    /// </summary>
    /// <param name="input">The <see cref="ByteSize"/> to humanize.</param>
    /// <param name="formatProvider">The format provider to use.</param>
    /// <returns>A human-readable string representation of the byte quantity.</returns>
    public static string Humanize(this ByteSize input, IFormatProvider formatProvider) =>
        input.ToString(formatProvider);

    /// <summary>
    /// Turns a byte quantity into human readable form, e.g., "2 GB".
    /// </summary>
    /// <param name="input">The <see cref="ByteSize"/> to humanize.</param>
    /// <param name="format">The string format to use, or <c>null</c> for default formatting.</param>
    /// <param name="formatProvider">The format provider to use.</param>
    /// <returns>A human-readable string representation of the byte quantity.</returns>
    public static string Humanize(this ByteSize input, string? format, IFormatProvider? formatProvider) =>
        string.IsNullOrWhiteSpace(format) ? input.ToString(formatProvider) : input.ToString(format, formatProvider);

    /// <summary>
    /// Turns a quantity of bytes in a given interval into a rate that can be manipulated.
    /// </summary>
    /// <param name="size">Quantity of bytes.</param>
    /// <param name="interval">Interval to create rate for.</param>
    /// <returns>A <see cref="ByteRate"/> representing the rate of bytes per interval.</returns>
    public static ByteRate Per(this ByteSize size, TimeSpan interval) =>
        new(size, interval);
}