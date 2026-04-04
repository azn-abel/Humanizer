namespace Humanizer;

/// <summary>
/// Converts dates to ordinal words in Spanish format.
/// </summary>
class EsDateToOrdinalWordsConverter : DefaultDateToOrdinalWordConverter
{
    /// <summary>
    /// Converts the specified <see cref="DateTime"/> to a string representation
    /// in the format "d 'de' MMMM 'de' yyyy".
    /// </summary>
    /// <param name="date">The date to convert.</param>
    /// <returns>A string representing the date in ordinal words format.</returns>
    public override string Convert(DateTime date) =>
        date.ToString("d 'de' MMMM 'de' yyyy");
}