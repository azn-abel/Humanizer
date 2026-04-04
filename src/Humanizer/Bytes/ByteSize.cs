//The MIT License (MIT)

//Copyright (c) 2013-2014 Omar Khudeira (http://omar.io)

//Permission is hereby granted, free of charge, to any person obtaining a copy
//of this software and associated documentation files (the "Software"), to deal
//in the Software without restriction, including without limitation the rights
//to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
//copies of the Software, and to permit persons to whom the Software is
//furnished to do so, subject to the following conditions:

//The above copyright notice and this permission notice shall be included in
//all copies or substantial portions of the Software.

//THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
//IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
//FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
//AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
//LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
//OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
//THE SOFTWARE.

using System.Diagnostics;
using System.Runtime.CompilerServices;

using static System.Globalization.NumberStyles;

namespace Humanizer;
#pragma warning disable 1591

/// <summary>
/// Represents a size in bytes and provides methods for converting between different units of data size.
/// </summary>
public struct ByteSize(double byteSize) :
    IComparable<ByteSize>,
    IEquatable<ByteSize>,
    IComparable,
    IFormattable
{
    static readonly ConditionalWeakTable<NumberFormatInfo, HashSet<char>> NumberFormatSpecialCharsCache = new();

    /// <summary>
    /// The minimum value of ByteSize, equivalent to the minimum long value in bits.
    /// </summary>
    public static readonly ByteSize MinValue = FromBits(long.MinValue);

    /// <summary>
    /// The maximum value of ByteSize, equivalent to the maximum long value in bits.
    /// </summary>
    public static readonly ByteSize MaxValue = FromBits(long.MaxValue);

    /// <summary>
    /// The number of bits in a byte.
    /// </summary>
    public const long BitsInByte = 8;

    /// <summary>
    /// The number of bytes in a kilobyte.
    /// </summary>
    public const long BytesInKilobyte = 1024;

    /// <summary>
    /// The number of bytes in a megabyte.
    /// </summary>
    public const long BytesInMegabyte = 1048576;

    /// <summary>
    /// The number of bytes in a gigabyte.
    /// </summary>
    public const long BytesInGigabyte = 1073741824;

    /// <summary>
    /// The number of bytes in a terabyte.
    /// </summary>
    public const long BytesInTerabyte = 1099511627776;

    /// <summary>
    /// The symbol representing bits.
    /// </summary>
    public const string BitSymbol = "b";

    /// <summary>
    /// The word representing bits.
    /// </summary>
    public const string Bit = "bit";

    /// <summary>
    /// The symbol representing bytes.
    /// </summary>
    public const string ByteSymbol = "B";

    /// <summary>
    /// The word representing bytes.
    /// </summary>
    public const string Byte = "byte";

    /// <summary>
    /// The symbol representing kilobytes.
    /// </summary>
    public const string KilobyteSymbol = "KB";

    /// <summary>
    /// The word representing kilobytes.
    /// </summary>
    public const string Kilobyte = "kilobyte";

    /// <summary>
    /// The symbol representing megabytes.
    /// </summary>
    public const string MegabyteSymbol = "MB";

    /// <summary>
    /// The word representing megabytes.
    /// </summary>
    public const string Megabyte = "megabyte";

    /// <summary>
    /// The symbol representing gigabytes.
    /// </summary>
    public const string GigabyteSymbol = "GB";

    /// <summary>
    /// The word representing gigabytes.
    /// </summary>
    public const string Gigabyte = "gigabyte";

    /// <summary>
    /// The symbol representing terabytes.
    /// </summary>
    public const string TerabyteSymbol = "TB";

    /// <summary>
    /// The word representing terabytes.
    /// </summary>
    public const string Terabyte = "terabyte";

    /// <summary>
    /// Gets the number of bits represented by this ByteSize instance.
    /// </summary>
    public long Bits { get; } = (long)Math.Ceiling(byteSize * BitsInByte);

    /// <summary>
    /// Gets the number of bytes represented by this ByteSize instance.
    /// </summary>
    public double Bytes { get; } = byteSize;

    /// <summary>
    /// Gets the number of kilobytes represented by this ByteSize instance.
    /// </summary>
    public double Kilobytes { get; } = byteSize / BytesInKilobyte;

    /// <summary>
    /// Gets the number of megabytes represented by this ByteSize instance.
    /// </summary>
    public double Megabytes { get; } = byteSize / BytesInMegabyte;

    /// <summary>
    /// Gets the number of gigabytes represented by this ByteSize instance.
    /// </summary>
    public double Gigabytes { get; } = byteSize / BytesInGigabyte;

    /// <summary>
    /// Gets the number of terabytes represented by this ByteSize instance.
    /// </summary>
    public double Terabytes { get; } = byteSize / BytesInTerabyte;

    /// <summary>
    /// Gets the symbol of the largest whole number unit represented by this ByteSize instance.
    /// </summary>
    public readonly string LargestWholeNumberSymbol => GetLargestWholeNumberSymbol();

    /// <summary>
    /// Gets the symbol of the largest whole number unit represented by this ByteSize instance.
    /// </summary>
    /// <param name="provider">An optional format provider for culture-specific formatting.</param>
    /// <returns>The symbol of the largest whole number unit.</returns>
    public readonly string GetLargestWholeNumberSymbol(IFormatProvider? provider = null)
    {
        var cultureFormatter = Configurator.GetFormatter(provider as CultureInfo);

        // Absolute value is used to deal with negative values
        if (Math.Abs(Terabytes) >= 1)
        {
            return cultureFormatter.DataUnitHumanize(DataUnit.Terabyte, Terabytes, toSymbol: true);
        }

        if (Math.Abs(Gigabytes) >= 1)
        {
            return cultureFormatter.DataUnitHumanize(DataUnit.Gigabyte, Gigabytes, toSymbol: true);
        }

        if (Math.Abs(Megabytes) >= 1)
        {
            return cultureFormatter.DataUnitHumanize(DataUnit.Megabyte, Megabytes, toSymbol: true);
        }

        if (Math.Abs(Kilobytes) >= 1)
        {
            return cultureFormatter.DataUnitHumanize(DataUnit.Kilobyte, Kilobytes, toSymbol: true);
        }

        if (Math.Abs(Bytes) >= 1)
        {
            return cultureFormatter.DataUnitHumanize(DataUnit.Byte, Bytes, toSymbol: true);
        }

        return cultureFormatter.DataUnitHumanize(DataUnit.Bit, Bits, toSymbol: true);
    }

    /// <summary>
    /// Gets the full word of the largest whole number unit represented by this ByteSize instance.
    /// </summary>
    public readonly string LargestWholeNumberFullWord => GetLargestWholeNumberFullWord();

    /// <summary>
    /// Gets the full word of the largest whole number unit represented by this ByteSize instance.
    /// </summary>
    /// <param name="provider">An optional format provider for culture-specific formatting.</param>
    /// <returns>The full word of the largest whole number unit.</returns>
    public readonly string GetLargestWholeNumberFullWord(IFormatProvider? provider = null)
    {
        var cultureFormatter = Configurator.GetFormatter(provider as CultureInfo);

        // Absolute value is used to deal with negative values
        if (Math.Abs(Terabytes) >= 1)
        {
            return cultureFormatter.DataUnitHumanize(DataUnit.Terabyte, Terabytes, toSymbol: false);
        }

        if (Math.Abs(Gigabytes) >= 1)
        {
            return cultureFormatter.DataUnitHumanize(DataUnit.Gigabyte, Gigabytes, toSymbol: false);
        }

        if (Math.Abs(Megabytes) >= 1)
        {
            return cultureFormatter.DataUnitHumanize(DataUnit.Megabyte, Megabytes, toSymbol: false);
        }

        if (Math.Abs(Kilobytes) >= 1)
        {
            return cultureFormatter.DataUnitHumanize(DataUnit.Kilobyte, Kilobytes, toSymbol: false);
        }

        if (Math.Abs(Bytes) >= 1)
        {
            return cultureFormatter.DataUnitHumanize(DataUnit.Byte, Bytes, toSymbol: false);
        }

        return cultureFormatter.DataUnitHumanize(DataUnit.Bit, Bits, toSymbol: false);
    }

    /// <summary>
    /// Gets the value of the largest whole number unit represented by this ByteSize instance.
    /// </summary>
    public readonly double LargestWholeNumberValue
    {
        get
        {
            // Absolute value is used to deal with negative values
            if (Math.Abs(Terabytes) >= 1)
            {
                return Terabytes;
            }

            if (Math.Abs(Gigabytes) >= 1)
            {
                return Gigabytes;
            }

            if (Math.Abs(Megabytes) >= 1)
            {
                return Megabytes;
            }

            if (Math.Abs(Kilobytes) >= 1)
            {
                return Kilobytes;
            }

            if (Math.Abs(Bytes) >= 1)
            {
                return Bytes;
            }

            return Bits;
        }
    }

    /// <summary>
    /// Creates a ByteSize instance from a specified number of bits.
    /// </summary>
    /// <param name="value">The number of bits.</param>
    /// <returns>A ByteSize instance representing the specified number of bits.</returns>
    public static ByteSize FromBits(long value) =>
        new(value / (double)BitsInByte);

    /// <summary>
    /// Creates a ByteSize instance from a specified number of bytes.
    /// </summary>
    /// <param name="value">The number of bytes.</param>
    /// <returns>A ByteSize instance representing the specified number of bytes.</returns>
    public static ByteSize FromBytes(double value) =>
        new(value);

    /// <summary>
    /// Creates a ByteSize instance from a specified number of kilobytes.
    /// </summary>
    /// <param name="value">The number of kilobytes.</param>
    /// <returns>A ByteSize instance representing the specified number of kilobytes.</returns>
    public static ByteSize FromKilobytes(double value) =>
        new(value * BytesInKilobyte);

    /// <summary>
    /// Creates a ByteSize instance from a specified number of megabytes.
    /// </summary>
    /// <param name="value">The number of megabytes.</param>
    /// <returns>A ByteSize instance representing the specified number of megabytes.</returns>
    public static ByteSize FromMegabytes(double value) =>
        new(value * BytesInMegabyte);

    /// <summary>
    /// Creates a ByteSize instance from a specified number of gigabytes.
    /// </summary>
    /// <param name="value">The number of gigabytes.</param>
    /// <returns>A ByteSize instance representing the specified number of gigabytes.</returns>
    public static ByteSize FromGigabytes(double value) =>
        new(value * BytesInGigabyte);

    /// <summary>
    /// Creates a ByteSize instance from a specified number of terabytes.
    /// </summary>
    /// <param name="value">The number of terabytes.</param>
    /// <returns>A ByteSize instance representing the specified number of terabytes.</returns>
    public static ByteSize FromTerabytes(double value) =>
        new(value * BytesInTerabyte);

    /// <summary>
    /// Converts the value of the current ByteSize object to a string.
    /// The metric prefix symbol (bit, byte, kilo, mega, giga, tera) used is
    /// the largest metric prefix such that the corresponding value is greater
    /// than or equal to one.
    /// </summary>
    /// <returns>A string representation of the current ByteSize object.</returns>
    public readonly override string ToString() =>
        ToString(NumberFormatInfo.CurrentInfo);

    /// <summary>
    /// Converts the value of the current ByteSize object to a string using the specified format provider.
    /// </summary>
    /// <param name="provider">An optional format provider for culture-specific formatting.</param>
    /// <returns>A string representation of the current ByteSize object.</returns>
    public readonly string ToString(IFormatProvider? provider)
    {
        provider ??= CultureInfo.CurrentCulture;

        return string.Format(provider, "{0:0.##} {1}", LargestWholeNumberValue, GetLargestWholeNumberSymbol(provider));
    }

    /// <summary>
    /// Converts the value of the current ByteSize object to a string using the specified format.
    /// </summary>
    /// <param name="format">The format string.</param>
    /// <returns>A string representation of the current ByteSize object.</returns>
    public readonly string ToString(string? format) =>
        ToString(format, NumberFormatInfo.CurrentInfo);

    /// <summary>
    /// Converts the value of the current ByteSize object to a string using the specified format and format provider.
    /// </summary>
    /// <param name="format">The format string.</param>
    /// <param name="provider">An optional format provider for culture-specific formatting.</param>
    /// <returns>A string representation of the current ByteSize object.</returns>
    public readonly string ToString(string? format, IFormatProvider? provider) =>
        ToString(format, provider, toSymbol: true);

    readonly string ToString(string? format, IFormatProvider? provider, bool toSymbol)
    {
        format ??= "G";
        provider ??= CultureInfo.CurrentCulture;

        if (format == "G")
        {
            format = "0.##";
        }

        if (format.IndexOfAny(['#', '0']) < 0)
        {
            format = "0.## " + format;
        }

        format = format.Replace("#.##", "0.##");

        var culture = provider as CultureInfo ?? CultureInfo.CurrentCulture;

        bool has(string s) => culture.CompareInfo.IndexOf(format, s, CompareOptions.IgnoreCase) != -1;
        string output(double n) => n.ToString(format, provider);

        var cultureFormatter = Configurator.GetFormatter(provider as CultureInfo);

        if (has(TerabyteSymbol))
        {
            format = format.Replace(TerabyteSymbol, cultureFormatter.DataUnitHumanize(DataUnit.Terabyte, Terabytes, toSymbol));
            return output(Terabytes);
        }

        if (has(GigabyteSymbol))
        {
            format = format.Replace(GigabyteSymbol, cultureFormatter.DataUnitHumanize(DataUnit.Gigabyte, Gigabytes, toSymbol));
            return output(Gigabytes);
        }

        if (has(MegabyteSymbol))
        {
            format = format.Replace(MegabyteSymbol, cultureFormatter.DataUnitHumanize(DataUnit.Megabyte, Megabytes, toSymbol));
            return output(Megabytes);
        }

        if (has(KilobyteSymbol))
        {
            format = format.Replace(KilobyteSymbol, cultureFormatter.DataUnitHumanize(DataUnit.Kilobyte, Kilobytes, toSymbol));
            return output(Kilobytes);
        }

        // Byte and Bit symbol look must be case-sensitive
        if (format.Contains(ByteSymbol, StringComparison.Ordinal))
        {
            format = format.Replace(ByteSymbol, cultureFormatter.DataUnitHumanize(DataUnit.Byte, Bytes, toSymbol));
            return output(Bytes);
        }

        if (format.Contains(BitSymbol, StringComparison.Ordinal))
        {
            format = format.Replace(BitSymbol, cultureFormatter.DataUnitHumanize(DataUnit.Bit, Bits, toSymbol));
            return output(Bits);
        }

        var formattedLargeWholeNumberValue = LargestWholeNumberValue.ToString(format, provider);

        formattedLargeWholeNumberValue = formattedLargeWholeNumberValue.Equals(string.Empty)
            ? "0"
            : formattedLargeWholeNumberValue;

        return $"{formattedLargeWholeNumberValue} {(toSymbol ? GetLargestWholeNumberSymbol(provider) : GetLargestWholeNumberFullWord(provider))}";
    }

    /// <summary>
    /// Converts the value of the current ByteSize object to a string with
    /// full words. The metric prefix symbol (bit, byte, kilo, mega, giga,
    /// tera) used is the largest metric prefix such that the corresponding
    /// value is greater than or equal to one.
    /// </summary>
    /// <param name="format">An optional format string.</param>
    /// <param name="provider">An optional format provider for culture-specific formatting.</param>
    /// <returns>A string representation of the current ByteSize object in full words.</returns>
    public readonly string ToFullWords(string? format = null, IFormatProvider? provider = null) =>
        ToString(format, provider, toSymbol: false);

    /// <summary>
    /// Determines whether the specified object is equal to the current ByteSize instance.
    /// </summary>
    /// <param name="value">The object to compare with the current ByteSize instance.</param>
    /// <returns>true if the specified object is equal to the current ByteSize instance; otherwise, false.</returns>
    public readonly override bool Equals(object? value)
    {
        if (value == null)
        {
            return false;
        }

        ByteSize other;
        if (value is ByteSize size)
        {
            other = size;
        }
        else
        {
            return false;
        }

        return Equals(other);
    }

    /// <summary>
    /// Determines whether the specified ByteSize instance is equal to the current ByteSize instance.
    /// </summary>
    /// <param name="value">The ByteSize instance to compare with the current instance.</param>
    /// <returns>true if the specified ByteSize instance is equal to the current instance; otherwise, false.</returns>
    public readonly bool Equals(ByteSize value) =>
        Bits == value.Bits;

    /// <summary>
    /// Returns the hash code for the current ByteSize instance.
    /// </summary>
    /// <returns>A hash code for the current ByteSize instance.</returns>
    public readonly override int GetHashCode() =>
        Bits.GetHashCode();

    /// <summary>
    /// Compares the current ByteSize instance with another object.
    /// </summary>
    /// <param name="obj">The object to compare with the current ByteSize instance.</param>
    /// <returns>A signed integer that indicates the relative order of the objects being compared.</returns>
    /// <exception cref="ArgumentException">Thrown when the specified object is not a ByteSize.</exception>
    public readonly int CompareTo(object? obj)
    {
        if (obj == null)
        {
            return 1;
        }

        if (obj is ByteSize size)
        {
            return CompareTo(size);
        }

        throw new ArgumentException("Object is not a ByteSize");
    }

    /// <summary>
    /// Compares the current ByteSize instance with another ByteSize instance.
    /// </summary>
    /// <param name="other">The ByteSize instance to compare with the current instance.</param>
    /// <returns>A signed integer that indicates the relative order of the ByteSize instances being compared.</returns>
    public readonly int CompareTo(ByteSize other) =>
        Bits.CompareTo(other.Bits);

    /// <summary>
    /// Adds the specified ByteSize instance to the current ByteSize instance.
    /// </summary>
    /// <param name="bs">The ByteSize instance to add.</param>
    /// <returns>A new ByteSize instance that is the sum of the current instance and the specified instance.</returns>
    public readonly ByteSize Add(ByteSize bs) =>
        new(Bytes + bs.Bytes);

    /// <summary>
    /// Adds the specified number of bits to the current ByteSize instance.
    /// </summary>
    /// <param name="value">The number of bits to add.</param>
    /// <returns>A new ByteSize instance that is the sum of the current instance and the specified number of bits.</returns>
    public readonly ByteSize AddBits(long value) =>
        this + FromBits(value);

    /// <summary>
    /// Adds the specified number of bytes to the current ByteSize instance.
    /// </summary>
    /// <param name="value">The number of bytes to add.</param>
    /// <returns>A new ByteSize instance that is the sum of the current instance and the specified number of bytes.</returns>
    public readonly ByteSize AddBytes(double value) =>
        this + FromBytes(value);

    /// <summary>
    /// Adds the specified number of kilobytes to the current ByteSize instance.
    /// </summary>
    /// <param name="value">The number of kilobytes to add.</param>
    /// <returns>A new ByteSize instance that is the sum of the current instance and the specified number of kilobytes.</returns>
    public readonly ByteSize AddKilobytes(double value) =>
        this + FromKilobytes(value);

    /// <summary>
    /// Adds the specified number of megabytes to the current ByteSize instance.
    /// </summary>
    /// <param name="value">The number of megabytes to add.</param>
    /// <returns>A new ByteSize instance that is the sum of the current instance and the specified number of megabytes.</returns>
    public readonly ByteSize AddMegabytes(double value) =>
        this + FromMegabytes(value);

    /// <summary>
    /// Adds the specified number of gigabytes to the current ByteSize instance.
    /// </summary>
    /// <param name="value">The number of gigabytes to add.</param>
    /// <returns>A new ByteSize instance that is the sum of the current instance and the specified number of gigabytes.</returns>
    public readonly ByteSize AddGigabytes(double value) =>
        this + FromGigabytes(value);

    /// <summary>
    /// Adds the specified number of terabytes to the current ByteSize instance.
    /// </summary>
    /// <param name="value">The number of terabytes to add.</param>
    /// <returns>A new ByteSize instance that is the sum of the current instance and the specified number of terabytes.</returns>
    public readonly ByteSize AddTerabytes(double value) =>
        this + FromTerabytes(value);

    /// <summary>
    /// Subtracts the specified ByteSize instance from the current ByteSize instance.
    /// </summary>
    /// <param name="bs">The ByteSize instance to subtract.</param>
    /// <returns>A new ByteSize instance that is the difference of the current instance and the specified instance.</returns>
    public readonly ByteSize Subtract(ByteSize bs) =>
        new(Bytes - bs.Bytes);

    /// <summary>
    /// Adds two ByteSize instances.
    /// </summary>
    /// <param name="b1">The first ByteSize instance.</param>
    /// <param name="b2">The second ByteSize instance.</param>
    /// <returns>A new ByteSize instance that is the sum of the two specified instances.</returns>
    public static ByteSize operator +(ByteSize b1, ByteSize b2) =>
        new(b1.Bytes + b2.Bytes);

    /// <summary>
    /// Subtracts one ByteSize instance from another.
    /// </summary>
    /// <param name="b1">The ByteSize instance to subtract from.</param>
    /// <param name="b2">The ByteSize instance to subtract.</param>
    /// <returns>A new ByteSize instance that is the difference of the two specified instances.</returns>
    public static ByteSize operator -(ByteSize b1, ByteSize b2) =>
        new(b1.Bytes - b2.Bytes);

    /// <summary>
    /// Increments the value of the ByteSize instance by one.
    /// </summary>
    /// <param name="b">The ByteSize instance to increment.</param>
    /// <returns>A new ByteSize instance that is the incremented value.</returns>
    public static ByteSize operator ++(ByteSize b) =>
        new(b.Bytes + 1);

    /// <summary>
    /// Negates the value of the ByteSize instance.
    /// </summary>
    /// <param name="b">The ByteSize instance to negate.</param>
    /// <returns>A new ByteSize instance that is the negated value.</returns>
    public static ByteSize operator -(ByteSize b) =>
        new(-b.Bytes);

    /// <summary>
    /// Decrements the value of the ByteSize instance by one.
    /// </summary>
    /// <param name="b">The ByteSize instance to decrement.</param>
    /// <returns>A new ByteSize instance that is the decremented value.</returns>
    public static ByteSize operator --(ByteSize b) =>
        new(b.Bytes - 1);

    /// <summary>
    /// Determines whether two ByteSize instances are equal.
    /// </summary>
    /// <param name="b1">The first ByteSize instance.</param>
    /// <param name="b2">The second ByteSize instance.</param>
    /// <returns>true if the two ByteSize instances are equal; otherwise, false.</returns>
    public static bool operator ==(ByteSize b1, ByteSize b2) =>
        b1.Bits == b2.Bits;

    /// <summary>
    /// Determines whether two ByteSize instances are not equal.
    /// </summary>
    /// <param name="b1">The first ByteSize instance.</param>
    /// <param name="b2">The second ByteSize instance.</param>
    /// <returns>true if the two ByteSize instances are not equal; otherwise, false.</returns>
    public static bool operator !=(ByteSize b1, ByteSize b2) =>
        b1.Bits != b2.Bits;

    /// <summary>
    /// Determines whether the first ByteSize instance is less than the second.
    /// </summary>
    /// <param name="b1">The first ByteSize instance.</param>
    /// <param name="b2">The second ByteSize instance.</param>
    /// <returns>true if the first ByteSize instance is less than the second; otherwise, false.</returns>
    public static bool operator <(ByteSize b1, ByteSize b2) =>
        b1.Bits < b2.Bits;

    /// <summary>
    /// Determines whether the first ByteSize instance is less than or equal to the second.
    /// </summary>
    /// <param name="b1">The first ByteSize instance.</param>
    /// <param name="b2">The second ByteSize instance.</param>
    /// <returns>true if the first ByteSize instance is less than or equal to the second; otherwise, false.</returns>
    public static bool operator <=(ByteSize b1, ByteSize b2) =>
        b1.Bits <= b2.Bits;

    /// <summary>
    /// Determines whether the first ByteSize instance is greater than the second.
    /// </summary>
    /// <param name="b1">The first ByteSize instance.</param>
    /// <param name="b2">The second ByteSize instance.</param>
    /// <returns>true if the first ByteSize instance is greater than the second; otherwise, false.</returns>
    public static bool operator >(ByteSize b1, ByteSize b2) =>
        b1.Bits > b2.Bits;

    /// <summary>
    /// Determines whether the first ByteSize instance is greater than or equal to the second.
    /// </summary>
    /// <param name="b1">The first ByteSize instance.</param>
    /// <param name="b2">The second ByteSize instance.</param>
    /// <returns>true if the first ByteSize instance is greater than or equal to the second; otherwise, false.</returns>
    public static bool operator >=(ByteSize b1, ByteSize b2) =>
        b1.Bits >= b2.Bits;

    /// <summary>
    /// Tries to parse a string representation of a ByteSize.
    /// </summary>
    /// <param name="s">The string to parse.</param>
    /// <param name="result">When this method returns, contains the parsed ByteSize if the parse operation succeeded, or default(ByteSize) if it failed.</param>
    /// <returns>true if the parse operation succeeded; otherwise, false.</returns>
    public static bool TryParse(string? s, out ByteSize result) =>
        TryParse(s, null, out result);

    /// <summary>
    /// Tries to parse a CharSpan representation of a ByteSize.
    /// </summary>
    /// <param name="s">The CharSpan to parse.</param>
    /// <param name="result">When this method returns, contains the parsed ByteSize if the parse operation succeeded, or default(ByteSize) if it failed.</param>
    /// <returns>true if the parse operation succeeded; otherwise, false.</returns>
    public static bool TryParse(CharSpan s, out ByteSize result) =>
        TryParse(s, null, out result);

    /// <summary>
    /// Tries to parse a string representation of a ByteSize using a specified format provider.
    /// </summary>
    /// <param name="s">The string to parse.</param>
    /// <param name="formatProvider">An optional format provider for culture-specific parsing.</param>
    /// <param name="result">When this method returns, contains the parsed ByteSize if the parse operation succeeded, or default(ByteSize) if it failed.</param>
    /// <returns>true if the parse operation succeeded; otherwise, false.</returns>
    public static bool TryParse(string? s, IFormatProvider? formatProvider, out ByteSize result) =>
        TryParse(s.AsSpan(), formatProvider, out result);

    /// <summary>
    /// Tries to parse a CharSpan representation of a ByteSize using a specified format provider.
    /// </summary>
    /// <param name="s">The CharSpan to parse.</param>
    /// <param name="formatProvider">An optional format provider for culture-specific parsing.</param>
    /// <param name="result">When this method returns, contains the parsed ByteSize if the parse operation succeeded, or default(ByteSize) if it failed.</param>
    /// <returns>true if the parse operation succeeded; otherwise, false.</returns>
    public static bool TryParse(CharSpan s, IFormatProvider? formatProvider, out ByteSize result)
    {
        // Arg checking
        s = s.TrimStart(); // Protect against leading spaces
        if (s.IsEmpty)
        {
            result = default;
            return false;
        }

        // Acquiring culture-specific parsing info
        var numberFormat = NumberFormatInfo.GetInstance(formatProvider);

        // Get or create cached set of special characters from number format strings
        // Note: These can be multi-character strings in some cultures (e.g., Arabic)
        var specialCharsSet = NumberFormatSpecialCharsCache.GetValue(
            numberFormat,
            static nfi => new HashSet<char>(
                nfi.NumberDecimalSeparator
                    .Concat(nfi.NumberGroupSeparator)
                    .Concat(nfi.PositiveSign)
                    .Concat(nfi.NegativeSign)
            )
        );

        // Setup the result
        result = default;

        // Pick first non-digit number
        int lastNumber;
        for (lastNumber = 0; lastNumber < s.Length; lastNumber++)
        {
            if (!(char.IsDigit(s[lastNumber]) || specialCharsSet.Contains(s[lastNumber])))
            {
                break;
            }
        }

        if (lastNumber == s.Length)
        {
            return false;
        }

        // Cut the input string in half
        var numberPart = s
[..lastNumber]
            .Trim();
        var sizePart = s[lastNumber..]
            .Trim();

        if (sizePart.Length is not (1 or 2))
        {
            return false;
        }

        // Get the numeric part
        const NumberStyles numberStyles = AllowDecimalPoint | AllowThousands | AllowLeadingSign;
        if (!double.TryParse(
#if NET
            numberPart,
#else
            numberPart.ToString(),
#endif
            numberStyles, formatProvider, out var number))
        {
            return false;
        }

        Span<char> sizePartUpper = stackalloc char[sizePart.Length];
        var upperLength = sizePart.ToUpperInvariant(sizePartUpper);
        Debug.Assert(sizePartUpper.Length == upperLength);

        // Get the magnitude part
        switch (sizePartUpper)
        {
            case ByteSymbol:
                if (sizePart.SequenceEqual(BitSymbol))
                {
                    if (!double.IsFinite(number))
                    {
                        return false;
                    }

                    if (number != Math.Truncate(number))
                    {
                        return false;
                    }

                    if (number < long.MinValue || number > long.MaxValue)
                    {
                        return false;
                    }

                    result = FromBits((long)number);
                }
                else
                {
                    result = FromBytes(number);
                }

                break;

            case KilobyteSymbol:
                result = FromKilobytes(number);
                break;

            case MegabyteSymbol:
                result = FromMegabytes(number);
                break;

            case GigabyteSymbol:
                result = FromGigabytes(number);
                break;

            case TerabyteSymbol:
                result = FromTerabytes(number);
                break;

            default:
                return false;
        }

        return true;
    }

    /// <summary>
    /// Parses a string representation of a ByteSize.
    /// </summary>
    /// <param name="s">The string to parse.</param>
    /// <returns>A ByteSize instance represented by the string.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the input string is null.</exception>
    /// <exception cref="FormatException">Thrown when the input string is not in the correct format.</exception>
    public static ByteSize Parse(string s) =>
        Parse(s, null);

    /// <summary>
    /// Parses a string representation of a ByteSize using a specified format provider.
    /// </summary>
    /// <param name="s">The string to parse.</param>
    /// <param name="formatProvider">An optional format provider for culture-specific parsing.</param>
    /// <returns>A ByteSize instance represented by the string.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the input string is null.</exception>
    /// <exception cref="FormatException">Thrown when the input string is not in the correct format.</exception>
    public static ByteSize Parse(string s, IFormatProvider? formatProvider)
    {
        ArgumentNullException.ThrowIfNull(s);

        if (TryParse(s, formatProvider, out var result))
        {
            return result;
        }

        throw new FormatException("Value is not in the correct format");
    }
}
#pragma warning restore 1591