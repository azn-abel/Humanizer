using BenchmarkDotNet.Attributes;
using Humanizer;
using System.Globalization;

namespace Benchmarks;

/// <summary>
/// Benchmarks for ordinal operations - demonstrates SearchValues and FrozenDictionary performance
/// </summary>
[MemoryDiagnoser]
public class OrdinalBenchmarks
{
    /// <summary>
    /// Benchmarks the English ordinalization of the number 42.
    /// </summary>
    /// <returns>A string representing the ordinalized form of the number 42 in English.</returns>
    [Benchmark(Description = "English Ordinalize")]
    public string EnglishOrdinalize() =>
        42.Ordinalize();

    /// <summary>
    /// Benchmarks the Dutch ordinalization of the number 42.
    /// </summary>
    /// <returns>A string representing the ordinalized form of the number 42 in Dutch.</returns>
    [Benchmark(Description = "Dutch Ordinalize")]
    public string DutchOrdinalize() =>
        42.Ordinalize(new CultureInfo("nl"));

    /// <summary>
    /// Benchmarks the Turkish ordinalization of the number 42.
    /// </summary>
    /// <returns>A string representing the ordinalized form of the number 42 in Turkish.</returns>
    [Benchmark(Description = "Turkish Ordinalize")]
    public string TurkishOrdinalize() =>
        42.Ordinalize(new CultureInfo("tr"));

    /// <summary>
    /// Benchmarks the Greek ordinalization of the number 42.
    /// </summary>
    /// <returns>A string representing the ordinalized form of the number 42 in Greek.</returns>
    [Benchmark(Description = "Greek Ordinalize")]
    public string GreekOrdinalize() =>
        42.Ordinalize(new CultureInfo("el"));

    /// <summary>
    /// Benchmarks the Finnish ordinalization of the number 42.
    /// </summary>
    /// <returns>A string representing the ordinalized form of the number 42 in Finnish.</returns>
    [Benchmark(Description = "Finnish Ordinalize")]
    public string FinnishOrdinalize() =>
        42.Ordinalize(new CultureInfo("fi"));
}