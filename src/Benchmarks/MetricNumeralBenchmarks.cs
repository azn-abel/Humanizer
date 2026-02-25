using BenchmarkDotNet.Attributes;
using Humanizer;

namespace Benchmarks;

/// <summary>
/// Benchmarks for MetricNumeralExtensions - demonstrates FrozenDictionary performance
/// </summary>
[MemoryDiagnoser]
public class MetricNumeralBenchmarks
{
    /// <summary>
    /// Benchmarks the conversion of a small number to its metric representation.
    /// </summary>
    /// <returns>A string representing the metric format of the number 123.</returns>
    [Benchmark(Description = "ToMetric small")]
    public string ToMetricSmall() =>
        123.ToMetric();

    /// <summary>
    /// Benchmarks the conversion of a kilo value to its metric representation.
    /// </summary>
    /// <returns>A string representing the metric format of the number 1000.</returns>
    [Benchmark(Description = "ToMetric kilo")]
    public string ToMetricKilo() =>
        1000.ToMetric();

    /// <summary>
    /// Benchmarks the conversion of a mega value to its metric representation.
    /// </summary>
    /// <returns>A string representing the metric format of the number 1000000.</returns>
    [Benchmark(Description = "ToMetric mega")]
    public string ToMetricMega() =>
        1000000.ToMetric();

    /// <summary>
    /// Benchmarks the conversion of a milli value to its metric representation.
    /// </summary>
    /// <returns>A string representing the metric format of the number 0.001.</returns>
    [Benchmark(Description = "ToMetric milli")]
    public string ToMetricMilli() =>
        0.001.ToMetric();

    /// <summary>
    /// Benchmarks the conversion of a kilo metric string back to a double.
    /// </summary>
    /// <returns>A double representing the numeric value of the metric string "1k".</returns>
    [Benchmark(Description = "FromMetric kilo")]
    public double FromMetricKilo() =>
        "1k".FromMetric();

    /// <summary>
    /// Benchmarks the conversion of a mega metric string back to a double.
    /// </summary>
    /// <returns>A double representing the numeric value of the metric string "5M".</returns>
    [Benchmark(Description = "FromMetric mega")]
    public double FromMetricMega() =>
        "5M".FromMetric();

    /// <summary>
    /// Benchmarks the conversion of a micro metric string back to a double.
    /// </summary>
    /// <returns>A double representing the numeric value of the metric string "100μ".</returns>
    [Benchmark(Description = "FromMetric micro")]
    public double FromMetricMicro() =>
        "100μ".FromMetric();
}