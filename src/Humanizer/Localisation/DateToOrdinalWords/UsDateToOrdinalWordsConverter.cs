namespace Humanizer;

/// <summary>
/// Converts a date to its ordinal word representation in US English.
/// </summary>
class UsDateToOrdinalWordsConverter : DefaultDateToOrdinalWordConverter
{
    /// <summary>
    /// Converts the specified date to a string that represents the date in ordinal words.
    /// </summary>
    /// <param name="date">The date to convert.</param>
    /// <returns>A string representing the date in ordinal words.</returns>
    public override string Convert(DateTime date) =>
        date.ToString("MMMM ") + date.Day.Ordinalize() + date.ToString(", yyyy");
}