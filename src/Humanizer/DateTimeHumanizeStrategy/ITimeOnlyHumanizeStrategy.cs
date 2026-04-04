#if NET6_0_OR_GREATER

using System.Globalization;

namespace Humanizer;

/// <summary>
/// Implement this interface to create a new strategy for TimeOnly.Humanize and hook it in the Configurator.TimeOnlyHumanizeStrategy.
/// </summary>
public interface ITimeOnlyHumanizeStrategy
{
    /// <summary>
    /// Calculates the distance of time in words between two provided dates used for TimeOnly.Humanize.
    /// </summary>
    /// <param name="input">The TimeOnly value to be humanized.</param>
    /// <param name="comparisonBase">The TimeOnly value to compare against.</param>
    /// <param name="culture">The culture information to use for formatting, or null to use the default culture.</param>
    /// <returns>A human-readable string representing the time difference.</returns>
    string Humanize(TimeOnly input, TimeOnly comparisonBase, CultureInfo? culture);
}

#endif