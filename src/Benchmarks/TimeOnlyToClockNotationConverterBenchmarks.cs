[MemoryDiagnoser(false)]
/// <summary>
/// Benchmark class for testing various TimeOnly to Clock Notation converters.
/// </summary>
public class TimeOnlyToClockNotationConverterBenchmarks
{
    /// <summary>
    /// A static readonly instance of TimeOnly representing a specific time.
/// </summary>
    static readonly TimeOnly time = new(13, 6, 2, 88, 987);

    /// <summary>
    /// A static readonly instance of EsTimeOnlyToClockNotationConverter for benchmarking.
/// </summary>
    static readonly EsTimeOnlyToClockNotationConverter esConverter = new();

    /// <summary>
    /// Benchmarks the EsClockNotationConverter.
/// </summary>
    [Benchmark]
    public void EsClockNotationConverter()
    {
        esConverter.Convert(time, ClockNotationRounding.None);
        esConverter.Convert(time, ClockNotationRounding.NearestFiveMinutes);
    }

    /// <summary>
    /// A static readonly instance of BrazilianPortugueseTimeOnlyToClockNotationConverter for benchmarking.
/// </summary>
    static readonly BrazilianPortugueseTimeOnlyToClockNotationConverter brazilianConverter = new();

    /// <summary>
    /// Benchmarks the BrazilianPortugueseClockNotationConverter.
/// </summary>
    [Benchmark]
    public void BrazilianPortugueseClockNotationConverter()
    {
        brazilianConverter.Convert(time, ClockNotationRounding.None);
        brazilianConverter.Convert(time, ClockNotationRounding.NearestFiveMinutes);
    }

    /// <summary>
    /// A static readonly instance of FrTimeOnlyToClockNotationConverter for benchmarking.
/// </summary>
    static readonly FrTimeOnlyToClockNotationConverter frConverter = new();

    /// <summary>
    /// Benchmarks the FrClockNotationConverter.
/// </summary>
    [Benchmark]
    public void FrClockNotationConverter()
    {
        frConverter.Convert(time, ClockNotationRounding.None);
        frConverter.Convert(time, ClockNotationRounding.NearestFiveMinutes);
    }

    /// <summary>
    /// A static readonly instance of LbTimeOnlyToClockNotationConverter for benchmarking.
/// </summary>
    static readonly LbTimeOnlyToClockNotationConverter lbConverter = new();

    /// <summary>
    /// Benchmarks the LbClockNotationConverter.
/// </summary>
    [Benchmark]
    public void LbClockNotationConverter()
    {
        lbConverter.Convert(time, ClockNotationRounding.None);
        lbConverter.Convert(time, ClockNotationRounding.NearestFiveMinutes);
    }

    /// <summary>
    /// A static readonly instance of DefaultTimeOnlyToClockNotationConverter for benchmarking.
/// </summary>
    static readonly DefaultTimeOnlyToClockNotationConverter defaultConverter = new();

    /// <summary>
    /// Benchmarks the DefaultClockNotationConverter.
/// </summary>
    [Benchmark]
    public void DefaultClockNotationConverter()
    {
        defaultConverter.Convert(time, ClockNotationRounding.None);
        defaultConverter.Convert(time, ClockNotationRounding.NearestFiveMinutes);
    }
}