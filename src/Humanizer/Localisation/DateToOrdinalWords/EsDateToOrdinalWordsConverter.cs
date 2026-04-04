namespace Humanizer;

/// <summary>
/// Converts dates to their ordinal word representation in Spanish.
/// </summary>
class EsDateToOrdinalWordsConverter : DefaultDateToOrdinalWordConverter
{
    /// <summary>
    /// Converts the specified <see cref="DateTime"/> to its ordinal word representation.
    /// </summary>
    /// <param name="date">The date to convert.</param>
    /// <returns>A string representing the date in ordinal words.</returns>
    public override string Convert(DateTime date) =>
        date.ToString("d 'de' MMMM 'de' yyyy");
}