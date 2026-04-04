#if NET6_0_OR_GREATER

namespace Humanizer
{
    /// <summary>
    /// Converts a <see cref="DateOnly"/> to its ordinal words representation in Lithuanian.
    /// </summary>
    class LtDateOnlyToOrdinalWordsConverter : IDateOnlyToOrdinalWordConverter
    {
        /// <summary>
        /// Converts the specified <see cref="DateOnly"/> to a string representation in ordinal words.
        /// </summary>
        /// <param name="date">The date to convert.</param>
        /// <returns>A string representing the date in ordinal words format.</returns>
        public string Convert(DateOnly date) =>
            date.ToString("yyyy 'm.' MMMM d 'd.'");

        /// <summary>
        /// Converts the specified <see cref="DateOnly"/> to a string representation in ordinal words,
        /// considering the specified grammatical case.
        /// </summary>
        /// <param name="date">The date to convert.</param>
        /// <param name="grammaticalCase">The grammatical case to consider for the conversion.</param>
        /// <returns>A string representing the date in ordinal words format.</returns>
        public string Convert(DateOnly date, GrammaticalCase grammaticalCase) =>
            Convert(date);
    }
}
#endif