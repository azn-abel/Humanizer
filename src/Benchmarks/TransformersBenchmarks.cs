[MemoryDiagnoser(false)]
/// <summary>
/// Benchmarks for various string transformation methods.
/// </summary>
public class TransformersBenchmarks
{
    // hard-coded seed ensures the same random strings are generated each time.
    const int RAND_SEED = 17432;

    static readonly char[] Alphabet =
        [.. Enumerable
            .Repeat((int)' ', 12)
            .Concat(Enumerable.Range('a', 'z' - 'a'))
            .Concat(Enumerable.Range('A', 'Z' - 'A'))
            .Concat(Enumerable.Range('0', '9' - '0'))
            .Concat([
                '.',
                ',',
                '(',
                ')',
                '!',
                '$'
            ])
            .Select(x => (char)x)];

    readonly Random random = new(RAND_SEED);
    string input = null!;

    /// <summary>
    /// Gets or sets the length of the string to be transformed.
    /// </summary>
    [Params(10, 100, 1000)]
    public int StringLen;

    /// <summary>
    /// Sets up the global state before the benchmarks are run.
    /// </summary>
    [GlobalSetup]
    public void GlobalSetup()
    {
        var chars = new char[StringLen];
        for (var i = 0; i < StringLen; i++)
        {
            chars[i] = Alphabet[random.Next(0, Alphabet.Length)];
        }

        input = new(chars);
    }

    /// <summary>
    /// Benchmarks all string transformations.
    /// </summary>
    /// <returns>The transformed string after applying all transformations.</returns>
    [Benchmark]
    public string AllTransforms() =>
        input.Transform(To.LowerCase, To.UpperCase, To.SentenceCase, To.TitleCase);

    /// <summary>
    /// Benchmarks the transformation to lower case.
    /// </summary>
    /// <returns>The transformed string in lower case.</returns>
    [Benchmark]
    public string LowerCase() =>
        input.Transform(To.LowerCase);

    /// <summary>
    /// Benchmarks the transformation to upper case.
    /// </summary>
    /// <returns>The transformed string in upper case.</returns>
    [Benchmark]
    public string UpperCase() =>
        input.Transform(To.UpperCase);

    /// <summary>
    /// Benchmarks the transformation to sentence case.
    /// </summary>
    /// <returns>The transformed string in sentence case.</returns>
    [Benchmark]
    public string SentenceCase() =>
        input.Transform(To.SentenceCase);

    /// <summary>
    /// Benchmarks the transformation to title case.
    /// </summary>
    /// <returns>The transformed string in title case.</returns>
    [Benchmark]
    public string TitleCase() =>
        input.Transform(To.TitleCase);
}