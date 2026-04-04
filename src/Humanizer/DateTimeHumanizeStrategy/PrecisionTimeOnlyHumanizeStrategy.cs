#if NET6_0_OR_GREATER

namespace Humanizer;

/// <summary>
/// Precision-based calculator for distance between two times.
/// </summary>
/// <remarks>
/// Constructs a precision-based calculator for distance of time with default precision 0.75.
/// </remarks>
/// <param name="precision">Precision of approximation; if not provided, 0.75 will be used as a default precision.</param>
public class PrecisionTimeOnlyHumanizeStrategy(double precision = .75) : ITimeOnlyHumanizeStrategy
{
    readonly double precision = precision;

    /// <summary>
    /// Returns localized and humanized distance of time between two dates, given a specific precision.
    /// </summary>
    /// <param name="input">The first time to compare.</param>
    /// <param name="comparisonBase">The second time to compare against.</param>
    /// <param name="culture">The culture information to use for localization; if null, the current culture will be used.</param>
    /// <returns>A human-readable string representing the distance between the two times.</returns>
    public string Humanize(TimeOnly input, TimeOnly comparisonBase, CultureInfo? culture) =>
        DateTimeHumanizeAlgorithms.PrecisionHumanize(input, comparisonBase, precision, culture);
}

#endif