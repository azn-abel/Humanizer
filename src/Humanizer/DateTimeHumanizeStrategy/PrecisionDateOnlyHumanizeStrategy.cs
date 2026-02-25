#if NET6_0_OR_GREATER

namespace Humanizer;

/// <summary>
/// Precision-based calculator for distance between two times.
/// </summary>
/// <remarks>
/// Constructs a precision-based calculator for distance of time with default precision 0.75.
/// </remarks>
public class PrecisionDateOnlyHumanizeStrategy : IDateOnlyHumanizeStrategy
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PrecisionDateOnlyHumanizeStrategy"/> class.
    /// </summary>
    /// <param name="precision">Precision of approximation; if not provided, 0.75 will be used as a default precision.</param>
    readonly double precision;

    /// <summary>
    /// Initializes a new instance of the <see cref="PrecisionDateOnlyHumanizeStrategy"/> class.
    /// </summary>
    /// <param name="precision">Precision of approximation; if not provided, 0.75 will be used as a default precision.</param>
    public PrecisionDateOnlyHumanizeStrategy(double precision = .75)
    {
        this.precision = precision;
    }

    /// <summary>
    /// Returns localized &amp; humanized distance of time between two dates, given a specific precision.
    /// </summary>
    /// <param name="input">The input date to be humanized.</param>
    /// <param name="comparisonBase">The date to compare against.</param>
    /// <param name="culture">The culture information to use for localization; can be null.</param>
    /// <returns>A human-readable string representing the distance between the two dates.</returns>
    public string Humanize(DateOnly input, DateOnly comparisonBase, CultureInfo? culture) =>
        DateTimeHumanizeAlgorithms.PrecisionHumanize(input, comparisonBase, precision, culture);
}

#endif