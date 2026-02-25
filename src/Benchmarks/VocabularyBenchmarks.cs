using BenchmarkDotNet.Attributes;
using Humanizer;

namespace Benchmarks;

/// <summary>
/// Benchmarks for Vocabulary operations - demonstrates source-generated regex performance
/// </summary>
[MemoryDiagnoser]
public class VocabularyBenchmarks
{
    /// <summary>
    /// An array of test words used for benchmarking pluralization and singularization.
    /// </summary>
    readonly string[] testWords = 
    [
        "person", "man", "woman", "child", "tooth", "foot",
        "mouse", "goose", "sheep", "deer", "fish", "species",
        "series", "movie", "index", "matrix", "vertex", "ox"
    ];

    /// <summary>
    /// Benchmarks the pluralization of various words.
    /// </summary>
    [Benchmark(Description = "Pluralize various words")]
    public void PluralizeBatch()
    {
        foreach (var word in testWords)
        {
            _ = word.Pluralize();
        }
    }

    /// <summary>
    /// Benchmarks the singularization of various words.
    /// </summary>
    [Benchmark(Description = "Singularize various words")]
    public void SingularizeBatch()
    {
        foreach (var word in testWords)
        {
            _ = word.Singularize();
        }
    }

    /// <summary>
    /// Benchmarks the pluralization of a single common word.
    /// </summary>
    /// <returns>The plural form of the word "person".</returns>
    [Benchmark(Description = "Pluralize single common")]
    public string PluralizeCommon() =>
        "person".Pluralize();

    /// <summary>
    /// Benchmarks the pluralization of a single irregular word.
    /// </summary>
    /// <returns>The plural form of the word "mouse".</returns>
    [Benchmark(Description = "Pluralize single irregular")]
    public string PluralizeIrregular() =>
        "mouse".Pluralize();

    /// <summary>
    /// Benchmarks the singularization of a single common word.
    /// </summary>
    /// <returns>The singular form of the word "people".</returns>
    [Benchmark(Description = "Singularize single common")]
    public string SingularizeCommon() =>
        "people".Singularize();

    /// <summary>
    /// Benchmarks the singularization of a single irregular word.
    /// </summary>
    /// <returns>The singular form of the word "mice".</returns>
    [Benchmark(Description = "Singularize single irregular")]
    public string SingularizeIrregular() =>
        "mice".Singularize();
}