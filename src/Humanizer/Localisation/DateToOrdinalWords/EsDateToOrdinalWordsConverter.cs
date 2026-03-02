namespace Humanizer;

/// <summary>
/// Converts dates to ordinal words in Spanish.
/// </summary>
class EsDateToOrdinalWordsConverter : DefaultDateToOrdinalWordConverter
{
    /// <summary>
    /// Converts the specified date to a string representation in ordinal words.
    /// </summary>
    /// <param name="date">The date to convert.</param>
    /// <returns>A string representation of the date in ordinal words.</returns>
    public override string Convert(DateTime date) =>
        date.ToString("d 'de' MMMM 'de' yyyy");
}