namespace Humanizer;

/// <summary>
/// Converts dates to ordinal words in French.
/// </summary>
class FrDateToOrdinalWordsConverter : DefaultDateToOrdinalWordConverter
{
    /// <summary>
    /// Converts the specified date to its ordinal representation in French.
    /// </summary>
    /// <param name="date">The date to convert.</param>
    /// <returns>A string representing the date in ordinal words.</returns>
    public override string Convert(DateTime date)
    {
        var day = date.Day > 1 ? date.Day.ToString() : date.Day.Ordinalize();
        return day + date.ToString(" MMMM yyyy");
    }
}