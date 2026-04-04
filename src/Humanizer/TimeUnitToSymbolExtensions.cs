namespace Humanizer;

/// <summary>
/// Transform a time unit into a symbol; e.g. <see cref="TimeUnit.Year"/> => "a"
/// </summary>
public static class TimeUnitToSymbolExtensions
{
    /// <summary>
    /// Converts a <see cref="TimeUnit"/> to its corresponding symbol representation.
    /// </summary>
    /// <param name="unit">Unit of time to be turned to a symbol.</param>
    /// <param name="culture">Culture to use. If null, current thread's UI culture is used.</param>
    /// <returns>A string representing the symbol for the specified time unit.</returns>
    public static string ToSymbol(this TimeUnit unit, CultureInfo? culture = null) =>
        Configurator.GetFormatter(culture).TimeUnitHumanize(unit);
}