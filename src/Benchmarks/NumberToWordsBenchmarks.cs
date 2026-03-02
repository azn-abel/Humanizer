using BenchmarkDotNet.Attributes;
using Humanizer;

namespace Benchmarks;

/// <summary>
/// Benchmarks for number-to-words conversions - demonstrates FrozenDictionary performance
/// </summary>
[MemoryDiagnoser]
public class NumberToWordsBenchmarks
{
    /// <summary>
    /// Benchmarks the conversion of the number 42 to words in English for small numbers.
    /// </summary>
    /// <returns>
    /// A string representing the number 42 in words.
    /// </returns>
    [Benchmark(Description = "English ToWords small")]
    public string EnglishToWordsSmall() =>
        42.ToWords();

    /// <summary>
    /// Benchmarks the conversion of the maximum integer value to words in English for large numbers.
    /// </summary>
    /// <returns>
    /// A string representing the maximum integer value in words.
    /// </returns>
    [Benchmark(Description = "English ToWords large")]
    public string EnglishToWordsLarge() =>
        int.MaxValue.ToWords();

    /// <summary>
    /// Benchmarks the conversion of the number 42 to ordinal words in English.
    /// </summary>
    /// <returns>
    /// A string representing the number 42 in ordinal words.
    /// </returns>
    [Benchmark(Description = "English ToOrdinalWords")]
    public string EnglishToOrdinalWords() =>
        42.ToOrdinalWords();

    /// <summary>
    /// Benchmarks the conversion of the number 42 to words in Turkish.
    /// </summary>
    /// <returns>
    /// A string representing the number 42 in words in Turkish.
    /// </returns>
    [Benchmark(Description = "Turkish ToWords")]
    public string TurkishToWords() =>
        42.ToWords(new System.Globalization.CultureInfo("tr"));

    /// <summary>
    /// Benchmarks the conversion of the number 42 to words in Greek.
    /// </summary>
    /// <returns>
    /// A string representing the number 42 in words in Greek.
    /// </returns>
    [Benchmark(Description = "Greek ToWords")]
    public string GreekToWords() =>
        42.ToWords(new System.Globalization.CultureInfo("el"));

    /// <summary>
    /// Benchmarks the conversion of the number 42 to words in Korean.
    /// </summary>
    /// <returns>
    /// A string representing the number 42 in words in Korean.
    /// </returns>
    [Benchmark(Description = "Korean ToWords")]
    public string KoreanToWords() =>
        42.ToWords(new System.Globalization.CultureInfo("ko"));

    /// <summary>
    /// Benchmarks the conversion of the number 42 to words in Finnish.
    /// </summary>
    /// <returns>
    /// A string representing the number 42 in words in Finnish.
    /// </returns>
    [Benchmark(Description = "Finnish ToWords")]
    public string FinnishToWords() =>
        42.ToWords(new System.Globalization.CultureInfo("fi"));
}