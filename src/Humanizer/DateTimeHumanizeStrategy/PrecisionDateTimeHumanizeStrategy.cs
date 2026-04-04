namespace Humanizer;

/// <summary>
/// Precision-based calculator for distance between two times.
/// </summary>
/// <remarks>
/// Constructs a precision-based calculator for distance of time with default precision 0.75.
/// </remarks>
/// <param name="precision">Precision of approximation; if not provided, 0.75 will be used as a default precision.</param>
public class PrecisionDateTimeHumanizeStrategy(double precision = .75) : IDateTimeHumanizeStrategy
{
    readonly double precision = precision;

    /// <summary>
    /// Returns localized and humanized distance of time between two dates, given a specific precision.
    /// </summary>
    /// <param name="input">The input date to be compared.</param>
    /// <param name="comparisonBase">The base date for comparison.</param>
    /// <param name="culture">The culture information for localization; if null, the current culture will be used.</param>
    /// <returns>A human-readable string representing the distance of time between the two dates.</returns>
    public string Humanize(DateTime input, DateTime comparisonBase, CultureInfo? culture) =>
        DateTimeHumanizeAlgorithms.PrecisionHumanize(input, comparisonBase, precision, culture);
}