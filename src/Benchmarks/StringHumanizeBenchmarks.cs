using BenchmarkDotNet.Attributes;
using Humanizer;

namespace Benchmarks;

/// <summary>
/// Benchmarks for StringHumanizeExtensions - demonstrates source-generated regex performance
/// </summary>
[MemoryDiagnoser]
public class StringHumanizeBenchmarks
{
    /// <summary>
    /// Benchmarks the humanization of a PascalCase input string.
    /// </summary>
    /// <returns>A humanized string from the PascalCase input.</returns>
    [Benchmark(Description = "Humanize PascalCase")]
    public string HumanizePascalCase() =>
        "PascalCaseInputStringToBeHumanized".Humanize();

    /// <summary>
    /// Benchmarks the humanization of an underscored input string.
    /// </summary>
    /// <returns>A humanized string from the underscored input.</returns>
    [Benchmark(Description = "Humanize with underscore")]
    public string HumanizeUnderscore() =>
        "Underscored_input_string_is_turned_INTO_sentence".Humanize();

    /// <summary>
    /// Benchmarks the humanization of a dashed input string.
    /// </summary>
    /// <returns>A humanized string from the dashed input.</returns>
    [Benchmark(Description = "Humanize with dashes")]
    public string HumanizeDashes() =>
        "Dashed-input-string-is-turned-INTO-sentence".Humanize();

    /// <summary>
    /// Benchmarks the humanization of a PascalCase input string with specified casing.
    /// </summary>
    /// <returns>A humanized string from the PascalCase input with all caps.</returns>
    [Benchmark(Description = "Humanize with casing")]
    public string HumanizeWithCasing() =>
        "PascalCaseInputString".Humanize(LetterCasing.AllCaps);

    /// <summary>
    /// Benchmarks the humanization of a mixed format input string.
    /// </summary>
    /// <returns>A humanized string from the mixed format input.</returns>
    [Benchmark(Description = "Humanize mixed format")]
    public string HumanizeMixed() =>
        "HTML_to_JSON_Converter".Humanize();
}