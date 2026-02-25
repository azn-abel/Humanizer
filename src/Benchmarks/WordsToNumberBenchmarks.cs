using BenchmarkDotNet.Attributes;
using Humanizer;
using System.Globalization;

namespace Benchmarks;

/// <summary>
/// Benchmarks for words-to-number conversions - demonstrates FrozenDictionary and source-generated regex
/// </summary>
[MemoryDiagnoser]
public class WordsToNumberBenchmarks
{
    /// <summary>
    /// The culture information for English (United States).
    /// </summary>
    static readonly CultureInfo EnglishCulture = new("en-US");

    /// <summary>
    /// Benchmarks the conversion of a simple word to a number.
    /// </summary>
    /// <returns>The integer representation of the word "five".</returns>
    [Benchmark(Description = "Simple word")]
    public int SimpleWord() =>
        "five".ToNumber(EnglishCulture);

    /// <summary>
    /// Benchmarks the conversion of a compound word to a number.
    /// </summary>
    /// <returns>The integer representation of the word "forty-two".</returns>
    [Benchmark(Description = "Compound word")]
    public int CompoundWord() =>
        "forty-two".ToNumber(EnglishCulture);

    /// <summary>
    /// Benchmarks the conversion of a complex number phrase to a number.
    /// </summary>
    /// <returns>The integer representation of the phrase "one thousand two hundred thirty-four".</returns>
    [Benchmark(Description = "Complex number")]
    public int ComplexNumber() =>
        "one thousand two hundred thirty-four".ToNumber(EnglishCulture);

    /// <summary>
    /// Benchmarks the conversion of an ordinal word to a number.
    /// </summary>
    /// <returns>The integer representation of the word "fifth".</returns>
    [Benchmark(Description = "Ordinal word")]
    public int OrdinalWord() =>
        "fifth".ToNumber(EnglishCulture);

    /// <summary>
    /// Benchmarks the conversion of a large number phrase to a number.
    /// </summary>
    /// <returns>The integer representation of the phrase "nine hundred ninety-nine million".</returns>
    [Benchmark(Description = "Large number")]
    public int LargeNumber() =>
        "nine hundred ninety-nine million".ToNumber(EnglishCulture);
}