namespace Humanizer;

/// <summary>
/// Converts dates to their ordinal word representation in Catalan.
/// </summary>
class CaDateToOrdinalWordsConverter : DefaultDateToOrdinalWordConverter
{
    /// <summary>
    /// Converts the specified <see cref="DateTime"/> to a string representation
    /// in the format "d MMMM 'de' yyyy".
    /// </summary>
    /// <param name="date">The date to convert.</param>
    /// <returns>A string representing the date in ordinal words.</returns>
    public override string Convert(DateTime date) =>
        date.ToString("d MMMM 'de' yyyy");
}