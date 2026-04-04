#if NET6_0_OR_GREATER

namespace Humanizer;

/// <summary>
/// The default 'distance of time' -> words calculator.
/// This class implements the <see cref="IDateOnlyHumanizeStrategy"/> interface
/// to provide a human-readable representation of the time difference between two dates.
/// </summary>
public class DefaultDateOnlyHumanizeStrategy : IDateOnlyHumanizeStrategy
{
    /// <summary>
    /// Calculates the distance of time in words between two provided dates.
    /// </summary>
    /// <param name="input">The date to be compared.</param>
    /// <param name="comparisonBase">The date to compare against.</param>
    /// <param name="culture">The culture information to use for formatting. If null, the default culture is used.</param>
    /// <returns>A string representing the humanized distance of time between the two dates.</returns>
    /// <exception cref="ArgumentException">Thrown when the input date is not valid.</exception>
    public string Humanize(DateOnly input, DateOnly comparisonBase, CultureInfo? culture) =>
        DateTimeHumanizeAlgorithms.DefaultHumanize(input, comparisonBase, culture);
}

#endif