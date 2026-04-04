namespace Humanizer;

/// <summary>
/// The default 'distance of time' -> words calculator.
/// </summary>
public class DefaultDateTimeHumanizeStrategy : IDateTimeHumanizeStrategy
{
    /// <summary>
    /// Calculates the distance of time in words between two provided dates.
    /// </summary>
    /// <param name="input">The date to be humanized.</param>
    /// <param name="comparisonBase">The date to compare against.</param>
    /// <param name="culture">The culture information to use for formatting. If null, the current culture is used.</param>
    /// <returns>A string representing the humanized distance of time between the two dates.</returns>
    public string Humanize(DateTime input, DateTime comparisonBase, CultureInfo? culture) =>
        DateTimeHumanizeAlgorithms.DefaultHumanize(input, comparisonBase, culture);
}