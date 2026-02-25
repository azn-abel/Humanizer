namespace Humanizer;

/// <summary>
/// Precision-based calculator for distance between two times.
/// </summary>
/// <remarks>
/// Constructs a precision-based calculator for distance of time with default precision 0.75.
/// </remarks>
/// <param name="precision">Precision of approximation; if not provided, 0.75 will be used as a default precision.</param>
public class PrecisionDateTimeOffsetHumanizeStrategy : IDateTimeOffsetHumanizeStrategy
{
    readonly double precision;

    /// <summary>
    /// Initializes a new instance of the <see cref="PrecisionDateTimeOffsetHumanizeStrategy"/> class.
    /// </summary>
    /// <param name="precision">Precision of approximation; if not provided, 0.75 will be used as a default precision.</param>
    public PrecisionDateTimeOffsetHumanizeStrategy(double precision = .75)
    {
        this.precision = precision;
    }

    /// <summary>
    /// Returns localized &amp; humanized distance of time between two dates, given a specific precision.
    /// </summary>
    /// <param name="input">The input date and time to compare.</param>
    /// <param name="comparisonBase">The base date and time for comparison.</param>
    /// <param name="culture">The culture information to use for localization; can be null.</param>
    /// <returns>A humanized string representing the distance of time between the two dates.</returns>
    public string Humanize(DateTimeOffset input, DateTimeOffset comparisonBase, CultureInfo? culture) =>
        DateTimeHumanizeAlgorithms.PrecisionHumanize(input.UtcDateTime, comparisonBase.UtcDateTime, precision, culture);
}