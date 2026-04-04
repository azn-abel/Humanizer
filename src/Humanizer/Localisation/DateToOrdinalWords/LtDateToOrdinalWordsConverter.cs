namespace Humanizer;

/// <summary>
/// Converts dates to ordinal words in Lithuanian.
/// </summary>
class LtDateToOrdinalWordsConverter : IDateToOrdinalWordConverter
{
    /// <summary>
    /// Converts the specified date to a string representation in ordinal words format.
    /// </summary>
    /// <param name="date">The date to convert.</param>
    /// <returns>A string representation of the date in ordinal words format.</returns>
    public string Convert(DateTime date) =>
        date.ToString("yyyy 'm.' MMMM d 'd.'");

    /// <summary>
    /// Converts the specified date to a string representation in ordinal words format, considering the grammatical case.
    /// </summary>
    /// <param name="date">The date to convert.</param>
    /// <param name="grammaticalCase">The grammatical case to consider for the conversion.</param>
    /// <returns>A string representation of the date in ordinal words format.</returns>
    public string Convert(DateTime date, GrammaticalCase grammaticalCase) =>
        Convert(date);
}