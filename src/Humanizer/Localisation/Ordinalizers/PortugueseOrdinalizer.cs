namespace Humanizer
{
    /// <summary>
    /// Provides functionality to convert numbers to their ordinal representations in Portuguese.
    /// </summary>
    class PortugueseOrdinalizer : DefaultOrdinalizer
    {
        /// <summary>
        /// Converts a number to its ordinal representation in Portuguese using the masculine grammatical gender.
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="numberString">The string representation of the number.</param>
        /// <returns>The ordinal representation of the number as a string.</returns>
        public override string Convert(int number, string numberString) =>
            Convert(number, numberString, GrammaticalGender.Masculine);

        /// <summary>
        /// Converts a number to its ordinal representation in Portuguese based on the specified grammatical gender.
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="numberString">The string representation of the number.</param>
        /// <param name="gender">The grammatical gender to use for the conversion.</param>
        /// <returns>The ordinal representation of the number as a string.</returns>
        /// <remarks>
        /// If the number is 0, it returns "0". 
        /// If the gender is feminine, it appends "ª" to the number string; otherwise, it appends "º".
        /// </remarks>
        public override string Convert(int number, string numberString, GrammaticalGender gender)
        {
            // N/A in Portuguese
            if (number == 0)
            {
                return "0";
            }

            if (gender == GrammaticalGender.Feminine)
            {
                return numberString + "ª";
            }

            return numberString + "º";
        }
    }
}