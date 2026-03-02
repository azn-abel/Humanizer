#if NET6_0_OR_GREATER

namespace Humanizer;

/// <summary>
/// Implement this interface to create a new strategy for TimeOnly.Humanize and hook it in the Configurator.TimeOnlyHumanizeStrategy
/// </summary>
public interface ITimeOnlyHumanizeStrategy
{
    /// <summary>
    /// Calculates the distance of time in words between two provided dates used for TimeOnly.Humanize
    /// </summary>
    /// <param name="input">The TimeOnly input value to be humanized.</param>
    /// <param name="comparisonBase">The TimeOnly value to compare against.</param>
    /// <param name="culture">The optional CultureInfo to use for localization.</param>
    /// <returns>A string representing the humanized time difference.</returns>
    string Humanize(TimeOnly input, TimeOnly comparisonBase, CultureInfo? culture);
}

#endif