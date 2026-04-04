#if NET6_0_OR_GREATER

namespace Humanizer;

/// <summary>
/// Implement this interface to create a new strategy for DateOnly.Humanize and hook it in the Configurator.DateOnlyHumanizeStrategy.
/// </summary>
public interface IDateOnlyHumanizeStrategy
{
    /// <summary>
    /// Calculates the distance of time in words between two provided dates used for DateOnly.Humanize.
    /// </summary>
    /// <param name="input">The date to be humanized.</param>
    /// <param name="comparisonBase">The date to compare against.</param>
    /// <param name="culture">The culture information to use for formatting, or null to use the default culture.</param>
    /// <returns>A string representing the humanized distance between the two dates.</returns>
    string Humanize(DateOnly input, DateOnly comparisonBase, CultureInfo? culture);
}

#endif