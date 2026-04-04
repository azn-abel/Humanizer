namespace Humanizer;

/// <summary>
/// Provides functionality to convert dates to their ordinal word representation.
/// </summary>
class DefaultDateToOrdinalWordConverter : IDateToOrdinalWordConverter
{
    /// <summary>
    /// Converts the specified date to its ordinal word representation.
    /// </summary>
    /// <param name="date">The date to convert.</param>
    /// <returns>A string representing the ordinalized day and the month and year of the specified date.</returns>
    public virtual string Convert(DateTime date) =>
        date.Day.Ordinalize() + date.ToString(" MMMM yyyy");

    /// <summary>
    /// Converts the specified date to its ordinal word representation with a specified grammatical case.
    /// </summary>
    /// <param name="date">The date to convert.</param>
    /// <param name="grammaticalCase">The grammatical case to use for the conversion.</param>
    /// <returns>A string representing the ordinalized day and the month and year of the specified date.</returns>
    public virtual string Convert(DateTime date, GrammaticalCase grammaticalCase) =>
        Convert(date);
}