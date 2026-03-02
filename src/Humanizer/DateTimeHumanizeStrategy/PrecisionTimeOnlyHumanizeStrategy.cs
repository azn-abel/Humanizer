#if NET6_0_OR_GREATER

namespace Humanizer;

/// <summary>
/// Precision-based calculator for distance between two times.
/// </summary>
/// <remarks>
/// Constructs a precision-based calculator for distance of time with default precision 0.75.
/// </remarks>
/// <param name="precision">Precision of approximation; if not provided, 0.75 will be used as a default precision.</param>
public class PrecisionTimeOnlyHumanizeStrategy : ITimeOnlyHumanizeStrategy
{
    readonly double precision;

    /// <summary>
    /// Initializes a new instance of the <see cref="PrecisionTimeOnlyHumanizeStrategy"/> class.
    /// </summary>
    /// <param name="precision">Precision of approximation; if not provided, 0.75 will be used as a default precision.</param>
    public PrecisionTimeOnlyHumanizeStrategy(double precision = .75)
    {
        this.precision = precision;
    }

    /// <summary>
    /// Returns localized &amp; humanized distance of time between two dates, given a specific precision.
    /// </summary>
    /// <param name="input">The input time to be humanized.</param>
    /// <param name="comparisonBase">The base time for comparison.</param>
    /// <param name="culture">The culture information for localization; can be null.</param>
    /// <returns>A humanized string representing the distance between the two times.</returns>
    public string Humanize(TimeOnly input, TimeOnly comparisonBase, CultureInfo? culture) =>
        DateTimeHumanizeAlgorithms.PrecisionHumanize(input, comparisonBase, precision, culture);
}

#endif