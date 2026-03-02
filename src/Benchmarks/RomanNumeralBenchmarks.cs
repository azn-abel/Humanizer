using BenchmarkDotNet.Attributes;
using Humanizer;

namespace Benchmarks;

/// <summary>
/// Benchmarks for RomanNumeralExtensions - demonstrates source-generated regex performance
/// </summary>
[MemoryDiagnoser]
public class RomanNumeralBenchmarks
{
    /// <summary>
    /// Benchmarks the conversion of the integer 42 to a Roman numeral.
    /// </summary>
    /// <returns>A string representing the Roman numeral for the integer 42.</returns>
    [Benchmark(Description = "ToRoman small")]
    public string ToRomanSmall() =>
        42.ToRoman();

    /// <summary>
    /// Benchmarks the conversion of the integer 1987 to a Roman numeral.
    /// </summary>
    /// <returns>A string representing the Roman numeral for the integer 1987.</returns>
    [Benchmark(Description = "ToRoman medium")]
    public string ToRomanMedium() =>
        1987.ToRoman();

    /// <summary>
    /// Benchmarks the conversion of the integer 3999 to a Roman numeral.
    /// </summary>
    /// <returns>A string representing the Roman numeral for the integer 3999.</returns>
    [Benchmark(Description = "ToRoman large")]
    public string ToRomanLarge() =>
        3999.ToRoman();

    /// <summary>
    /// Benchmarks the conversion of the Roman numeral "XLII" to an integer.
    /// </summary>
    /// <returns>An integer representing the value of the Roman numeral "XLII".</returns>
    [Benchmark(Description = "FromRoman small")]
    public int FromRomanSmall() =>
        "XLII".FromRoman();

    /// <summary>
    /// Benchmarks the conversion of the Roman numeral "MCMLXXXVII" to an integer.
    /// </summary>
    /// <returns>An integer representing the value of the Roman numeral "MCMLXXXVII".</returns>
    [Benchmark(Description = "FromRoman medium")]
    public int FromRomanMedium() =>
        "MCMLXXXVII".FromRoman();

    /// <summary>
    /// Benchmarks the conversion of the Roman numeral "MMMCMXCIX" to an integer.
    /// </summary>
    /// <returns>An integer representing the value of the Roman numeral "MMMCMXCIX".</returns>
    [Benchmark(Description = "FromRoman large")]
    public int FromRomanLarge() =>
        "MMMCMXCIX".FromRoman();
}