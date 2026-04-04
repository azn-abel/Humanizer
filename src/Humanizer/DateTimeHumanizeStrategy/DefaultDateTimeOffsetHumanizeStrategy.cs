namespace Humanizer;

/// <summary>
/// The default 'distance of time' -> words calculator.
/// </summary>
public class DefaultDateTimeOffsetHumanizeStrategy : IDateTimeOffsetHumanizeStrategy
{
    /// <summary>
    /// Calculates the distance of time in words between two provided dates.
    /// </summary>
    /// <param name="input">The date and time to be humanized.</param>
    /// <param name="comparisonBase">The date and time to compare against.</param>
    /// <param name="culture">The culture information to use for formatting. If null, the current culture is used.</param>
    /// <returns>A string representing the humanized distance of time.</returns>
    public string Humanize(DateTimeOffset input, DateTimeOffset comparisonBase, CultureInfo? culture) =>
        DateTimeHumanizeAlgorithms.DefaultHumanize(input.UtcDateTime, comparisonBase.UtcDateTime, culture);
}