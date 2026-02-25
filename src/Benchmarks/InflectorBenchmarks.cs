using BenchmarkDotNet.Attributes;
using Humanizer;

namespace Benchmarks;

/// <summary>
/// Benchmarks for InflectorExtensions - demonstrates source-generated regex performance
/// </summary>
[MemoryDiagnoser]
public class InflectorBenchmarks
{
    /// <summary>
    /// Benchmarks the Pascalize method of the InflectorExtensions.
    /// </summary>
    /// <returns>
    /// A string that is the Pascalized version of the input string.
    /// </returns>
    [Benchmark(Description = "Pascalize")]
    public string Pascalize() =>
        "some_title for_an article".Pascalize();

    /// <summary>
    /// Benchmarks the Camelize method of the InflectorExtensions.
    /// </summary>
    /// <returns>
    /// A string that is the Camelized version of the input string.
    /// </returns>
    [Benchmark(Description = "Camelize")]
    public string Camelize() =>
        "some_title for_an article".Camelize();

    /// <summary>
    /// Benchmarks the Underscore method of the InflectorExtensions.
    /// </summary>
    /// <returns>
    /// A string that is the underscored version of the input string.
    /// </returns>
    [Benchmark(Description = "Underscore")]
    public string Underscore() =>
        "SomeClassName".Underscore();

    /// <summary>
    /// Benchmarks the Dasherize method of the InflectorExtensions.
    /// </summary>
    /// <returns>
    /// A string that is the dasherized version of the input string.
    /// </returns>
    [Benchmark(Description = "Dasherize")]
    public string Dasherize() =>
        "some_text_string".Dasherize();

    /// <summary>
    /// Benchmarks the Kebaberize method of the InflectorExtensions.
    /// </summary>
    /// <returns>
    /// A string that is the kebaberized version of the input string.
    /// </returns>
    [Benchmark(Description = "Kebaberize")]
    public string Kebaberize() =>
        "PascalCaseString".Kebaberize();

    /// <summary>
    /// Benchmarks the Titleize method of the InflectorExtensions.
    /// </summary>
    /// <returns>
    /// A string that is the titleized version of the input string.
    /// </returns>
    [Benchmark(Description = "Titleize")]
    public string Titleize() =>
        "some_title for_an article".Titleize();

    /// <summary>
    /// Benchmarks the Pluralize method of the InflectorExtensions.
    /// </summary>
    /// <returns>
    /// A string that is the pluralized version of the input string.
    /// </returns>
    [Benchmark(Description = "Pluralize")]
    public string Pluralize() =>
        "person".Pluralize();

    /// <summary>
    /// Benchmarks the Singularize method of the InflectorExtensions.
    /// </summary>
    /// <returns>
    /// A string that is the singularized version of the input string.
    /// </returns>
    [Benchmark(Description = "Singularize")]
    public string Singularize() =>
        "people".Singularize();
}