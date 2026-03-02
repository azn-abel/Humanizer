using BenchmarkDotNet.Attributes;

/// <summary>
/// Benchmark class for converting English numbers to words.
/// </summary>
[MemoryDiagnoser]
public class EnglishToWordsBenchmark
{
    /// <summary>
    /// The converter used for converting numbers to words.
    /// </summary>
    readonly EnglishNumberToWordsConverter converter = new();

    /// <summary>
    /// Converts the maximum integer value to its English word representation.
    /// </summary>
    /// <returns>A string representing the English words for the maximum integer value.</returns>
    [Benchmark]
    public string ToWords() =>
        converter.Convert(int.MaxValue);

    /// <summary>
    /// Converts the maximum integer value to its English ordinal word representation.
    /// </summary>
    /// <returns>A string representing the English ordinal words for the maximum integer value.</returns>
    [Benchmark]
    public string ToWordsOrdinal() =>
        converter.ConvertToOrdinal(int.MaxValue);
}