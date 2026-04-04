#if NET6_0_OR_GREATER

namespace Humanizer;

/// <summary>
/// The default 'distance of time' -> words calculator.
/// </summary>
public class DefaultTimeOnlyHumanizeStrategy : ITimeOnlyHumanizeStrategy
{
    /// <summary>
    /// Calculates the distance of time in words between two provided times.
    /// </summary>
    /// <param name="input">The time to be humanized.</param>
    /// <param name="comparisonBase">The time to compare against.</param>
    /// <param name="culture">The culture information to use for formatting. If null, the default culture is used.</param>
    /// <returns>A string representing the humanized distance of time.</returns>
    public string Humanize(TimeOnly input, TimeOnly comparisonBase, CultureInfo? culture) =>
        DateTimeHumanizeAlgorithms.DefaultHumanize(input, comparisonBase, culture);
}

#endif