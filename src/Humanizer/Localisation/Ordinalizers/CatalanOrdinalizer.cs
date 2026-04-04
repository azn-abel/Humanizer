namespace Humanizer
{
    /// <summary>
    /// Provides functionality to convert numbers to their ordinal representation in Catalan.
    /// </summary>
    class CatalanOrdinalizer : DefaultOrdinalizer
    {
        /// <summary>
        /// Converts a number to its ordinal representation in Catalan using the normal word form and masculine gender.
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="numberString">The string representation of the number.</param>
        /// <returns>The ordinal representation of the number as a string.</returns>
        public override string Convert(int number, string numberString) =>
            Convert(number, numberString, GrammaticalGender.Masculine, WordForm.Normal);

        /// <summary>
        /// Converts a number to its ordinal representation in Catalan using the normal word form and specified grammatical gender.
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="numberString">The string representation of the number.</param>
        /// <param name="gender">The grammatical gender to use for the conversion.</param>
        /// <returns>The ordinal representation of the number as a string.</returns>
        public override string Convert(int number, string numberString, GrammaticalGender gender) =>
            Convert(number, numberString, gender, WordForm.Normal);

        /// <summary>
        /// Converts a number to its ordinal representation in Catalan using the specified grammatical gender and word form.
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="numberString">The string representation of the number.</param>
        /// <param name="gender">The grammatical gender to use for the conversion.</param>
        /// <param name="wordForm">The word form to use for the conversion.</param>
        /// <returns>The ordinal representation of the number as a string.</returns>
        /// <remarks>
        /// If the number is zero or int.MinValue, it returns "0". 
        /// If the number is negative, it converts the absolute value and applies the appropriate gender.
        /// </remarks>
        public override string Convert(int number, string numberString, GrammaticalGender gender, WordForm wordForm)
        {
            if (number is 0 or int.MinValue)
            {
                return "0";
            }

            if (number < 0)
            {
                return Convert(-number, (-number).ToString(), gender);
            }

            if (gender == GrammaticalGender.Feminine)
            {
                return $"{numberString}a";
            }

            if (number % 10 == 1 || number % 10 == 3)
            {
                return $"{numberString}r";
            }

            if (number % 10 == 2)
            {
                return $"{numberString}n";
            }

            if (number % 10 == 4)
            {
                return $"{numberString}t";
            }

            return $"{numberString}è";
        }
    }
}