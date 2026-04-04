namespace Humanizer;

/// <summary>
/// Converts a date to its ordinal word representation in US English.
/// </summary>
class UsDateToOrdinalWordsConverter : DefaultDateToOrdinalWordConverter
{
    /// <summary>
    /// Converts the specified <see cref="DateTime"/> to its ordinal word representation.
    /// </summary>
    /// <param name="date">The date to convert.</param>
    /// <returns>A string representing the date in ordinal word format.</returns>
    public override string Convert(DateTime date) =>
        date.ToString("MMMM ") + date.Day.Ordinalize() + date.ToString(", yyyy");
}