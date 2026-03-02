using BenchmarkDotNet.Attributes;
using Humanizer;

namespace Benchmarks;

/// <summary>
/// Benchmarks for ToQuantity - demonstrates string.Create performance optimization
/// </summary>
[MemoryDiagnoser]
public class ToQuantityBenchmarks
{
    /// <summary>
    /// Benchmarks the ToQuantity method for numeric plural quantities.
    /// </summary>
    /// <returns>A string representing the quantity in plural form.</returns>
    [Benchmark(Description = "ToQuantity Numeric - Plural")]
    public string ToQuantityNumericPlural() =>
        "request".ToQuantity(5);

    /// <summary>
    /// Benchmarks the ToQuantity method for numeric singular quantities.
    /// </summary>
    /// <returns>A string representing the quantity in singular form.</returns>
    [Benchmark(Description = "ToQuantity Numeric - Singular")]
    public string ToQuantityNumericSingular() =>
        "request".ToQuantity(1);

    /// <summary>
    /// Benchmarks the ToQuantity method for converting numeric quantities to words.
    /// </summary>
    /// <returns>A string representing the quantity in words.</returns>
    [Benchmark(Description = "ToQuantity Words")]
    public string ToQuantityWords() =>
        "process".ToQuantity(123, ShowQuantityAs.Words);

    /// <summary>
    /// Benchmarks the ToQuantity method for double quantities.
    /// </summary>
    /// <returns>A string representing the quantity as a double.</returns>
    [Benchmark(Description = "ToQuantity Double")]
    public string ToQuantityDouble() =>
        "item".ToQuantity(2.5);

    /// <summary>
    /// Benchmarks the ToQuantity method for formatted quantities.
    /// </summary>
    /// <returns>A string representing the formatted quantity.</returns>
    [Benchmark(Description = "ToQuantity Formatted")]
    public string ToQuantityFormatted() =>
        "request".ToQuantity(10000, "N0");
}