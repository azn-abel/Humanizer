#if NET6_0_OR_GREATER

namespace Humanizer
{
    /// <summary>
    /// Provides functionality to convert a <see cref="DateOnly"/> to its ordinal word representation.
    /// </summary>
    class DefaultDateOnlyToOrdinalWordConverter : IDateOnlyToOrdinalWordConverter
    {
        /// <summary>
        /// Converts the specified <see cref="DateOnly"/> to an ordinal word representation.
        /// </summary>
        /// <param name="date">The date to convert.</param>
        /// <returns>
        /// A string representing the ordinalized day of the month followed by the month and year.
        /// </returns>
        public virtual string Convert(DateOnly date) =>
            date.Day.Ordinalize() + date.ToString(" MMMM yyyy");

        /// <summary>
        /// Converts the specified <see cref="DateOnly"/> to an ordinal word representation with a specified grammatical case.
        /// </summary>
        /// <param name="date">The date to convert.</param>
        /// <param name="grammaticalCase">The grammatical case to use for the conversion.</param>
        /// <returns>
        /// A string representing the ordinalized day of the month followed by the month and year.
        /// </returns>
        public virtual string Convert(DateOnly date, GrammaticalCase grammaticalCase) =>
            Convert(date);
    }
}

#endif