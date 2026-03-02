namespace Humanizer;

/// <summary>
/// Implement this interface to create a new strategy for DateTime.Humanize and hook it in the Configurator.DateTimeHumanizeStrategy
/// </summary>
public interface IDateTimeHumanizeStrategy
{
    /// <summary>
    /// Calculates the distance of time in words between two provided dates used for DateTime.Humanize
    /// </summary>
    /// <param name="input">The date to be humanized.</param>
    /// <param name="comparisonBase">The date to compare against.</param>
    /// <param name="culture">The culture information to use for formatting, or null for default.</param>
    /// <returns>A string representing the humanized time difference.</returns>
    string Humanize(DateTime input, DateTime comparisonBase, CultureInfo? culture);
}