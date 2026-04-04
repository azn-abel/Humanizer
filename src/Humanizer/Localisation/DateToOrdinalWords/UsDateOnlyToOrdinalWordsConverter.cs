#if NET6_0_OR_GREATER

namespace Humanizer
{
    /// <summary>
    /// Converts a <see cref="DateOnly"/> to its ordinal word representation in US English.
    /// </summary>
    class UsDateOnlyToOrdinalWordsConverter : DefaultDateOnlyToOrdinalWordConverter
    {
        /// <summary>
        /// Converts the specified <see cref="DateOnly"/> to a string that represents the date in ordinal words.
        /// </summary>
        /// <param name="date">The <see cref="DateOnly"/> date to convert.</param>
        /// <returns>
        /// A string that represents the date in the format "Month DayOrdinal, Year".
        /// </returns>
        public override string Convert(DateOnly date) =>
            date.ToString("MMMM ") + date.Day.Ordinalize() + date.ToString(", yyyy");
    }
}
#endif