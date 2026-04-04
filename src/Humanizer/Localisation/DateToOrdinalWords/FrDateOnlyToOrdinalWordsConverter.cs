#if NET6_0_OR_GREATER

namespace Humanizer
{
    /// <summary>
    /// Converts a <see cref="DateOnly"/> to its ordinal representation in French.
    /// </summary>
    class FrDateOnlyToOrdinalWordsConverter : DefaultDateOnlyToOrdinalWordConverter
    {
        /// <summary>
        /// Converts the specified <see cref="DateOnly"/> to a string representing the date in ordinal words.
        /// </summary>
        /// <param name="date">The <see cref="DateOnly"/> date to convert.</param>
        /// <returns>
        /// A string representing the date in ordinal words, formatted as "day month year".
        /// </returns>
        public override string Convert(DateOnly date)
        {
            var day = date.Day > 1 ? date.Day.ToString() : date.Day.Ordinalize();
            return day + date.ToString(" MMMM yyyy");
        }
    }
}
#endif