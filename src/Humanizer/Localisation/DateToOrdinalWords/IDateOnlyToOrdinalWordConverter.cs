#if NET6_0_OR_GREATER

namespace Humanizer;

/// <summary>
/// The interface used to localise the ToOrdinalWords method.
/// </summary>
public interface IDateOnlyToOrdinalWordConverter
{
    /// <summary>
    /// Converts the date to Ordinal Words.
    /// </summary>
    /// <param name="date">The date to convert.</param>
    /// <returns>A string representing the date in ordinal words.</returns>
    string Convert(DateOnly date);

    /// <summary>
    /// Converts the date to Ordinal Words using the provided grammatical case.
    /// </summary>
    /// <param name="date">The date to convert.</param>
    /// <param name="grammaticalCase">The grammatical case to use for conversion.</param>
    /// <returns>A string representing the date in ordinal words based on the specified grammatical case.</returns>
    string Convert(DateOnly date, GrammaticalCase grammaticalCase);
}
#endif