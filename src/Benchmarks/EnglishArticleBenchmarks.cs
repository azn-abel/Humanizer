[MemoryDiagnoser(false)]
/// <summary>
/// Benchmarks for measuring the performance of article manipulation methods in EnglishArticle.
/// </summary>
public class EnglishArticleBenchmarks
{
    /// <summary>
    /// Measures the performance of appending article prefixes to a list of strings.
    /// </summary>
    /// <returns>
    /// An array of strings with the article prefixes appended.
    /// </returns>
    [Benchmark]
    public string[] AppendArticlePrefix() =>
        EnglishArticle.AppendArticlePrefix(["Ant", "The Theater", "The apple", "Fox", "Bear"]);

    /// <summary>
    /// Measures the performance of prepending article suffixes to a list of strings.
    /// </summary>
    /// <returns>
    /// An array of strings with the article suffixes prepended.
    /// </returns>
    [Benchmark]
    public string[] PrependArticleSuffix() =>
        EnglishArticle.PrependArticleSuffix(["Ant", "apple The", "Bear", "Fox", "Theater The"]);
}