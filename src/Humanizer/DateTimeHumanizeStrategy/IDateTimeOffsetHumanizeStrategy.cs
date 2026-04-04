namespace Humanizer;

/// <summary>
/// Implement this interface to create a new strategy for DateTime.Humanize and hook it in the Configurator.DateTimeOffsetHumanizeStrategy
/// </summary>
public interface IDateTimeOffsetHumanizeStrategy
{
    /// <summary>
    /// Calculates the distance of time in words between two provided dates used for DateTimeOffset.Humanize.
    /// </summary>
    /// <param name="input">The DateTimeOffset input date to be humanized.</param>
    /// <param name="comparisonBase">The DateTimeOffset date to compare against.</param>
    /// <param name="culture">The optional CultureInfo to format the output according to specific culture rules.</param>
    /// <returns>A string representing the humanized time difference between the two dates.</returns>
    string Humanize(DateTimeOffset input, DateTimeOffset comparisonBase, CultureInfo? culture);
}