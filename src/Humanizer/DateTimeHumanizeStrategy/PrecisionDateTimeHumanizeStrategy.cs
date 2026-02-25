namespace Humanizer;

/// <summary>
/// Precision-based calculator for distance between two times.
/// </summary>
/// <remarks>
/// Constructs a precision-based calculator for distance of time with default precision 0.75.
/// </remarks>
/// <param name="precision">Precision of approximation, if not provided 0.75 will be used as a default precision.</param>
public class PrecisionDateTimeHumanizeStrategy : IDateTimeHumanizeStrategy
{
    readonly double precision;

    /// <summary>
    /// Initializes a new instance of the <see cref="PrecisionDateTimeHumanizeStrategy"/> class.
    /// </summary>
    /// <param name="precision">Precision of approximation, if not provided 0.75 will be used as a default precision.</param>
    public PrecisionDateTimeHumanizeStrategy(double precision = .75)
    {
        this.precision = precision;
    }

    /// <summary>
    /// Returns localized &amp; humanized distance of time between two dates; given a specific precision.
    /// </summary>
    /// <param name="input">The input date to compare.</param>
    /// <param name="comparisonBase">The base date to compare against.</param>
    /// <param name="culture">The culture information for localization.</param>
    /// <returns>A humanized string representing the distance of time between the two dates.</returns>
    public string Humanize(DateTime input, DateTime comparisonBase, CultureInfo? culture) =>
        DateTimeHumanizeAlgorithms.PrecisionHumanize(input, comparisonBase, precision, culture);
}