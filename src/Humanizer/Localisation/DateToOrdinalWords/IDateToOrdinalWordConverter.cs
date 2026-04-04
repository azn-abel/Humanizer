namespace Humanizer;

/// <summary>
/// The interface used to localise the ToOrdinalWords method.
/// </summary>
public interface IDateToOrdinalWordConverter
{
    /// <summary>
    /// Converts the specified date to its corresponding ordinal words.
    /// </summary>
    /// <param name="date">The date to convert.</param>
    /// <returns>A string representing the date in ordinal words.</returns>
    string Convert(DateTime date);

    /// <summary>
    /// Converts the specified date to its corresponding ordinal words using the provided grammatical case.
    /// </summary>
    /// <param name="date">The date to convert.</param>
    /// <param name="grammaticalCase">The grammatical case to use for the conversion.</param>
    /// <returns>A string representing the date in ordinal words according to the specified grammatical case.</returns>
    string Convert(DateTime date, GrammaticalCase grammaticalCase);
}