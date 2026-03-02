namespace Humanizer
{
    /// <summary>
    /// Provides ordinalization for Spanish numbers.
    /// </summary>
    class SpanishOrdinalizer(CultureInfo culture) : DefaultOrdinalizer
    {
        /// <summary>
        /// Converts a number to its ordinal representation in Spanish.
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="numberString">The string representation of the number.</param>
        /// <returns>The ordinal representation of the number as a string.</returns>
        public override string Convert(int number, string numberString) =>
            Convert(number, numberString, GrammaticalGender.Masculine, WordForm.Normal);

        /// <summary>
        /// Converts a number to its ordinal representation in Spanish with specified grammatical gender.
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="numberString">The string representation of the number.</param>
        /// <param name="gender">The grammatical gender to use for the conversion.</param>
        /// <returns>The ordinal representation of the number as a string.</returns>
        public override string Convert(int number, string numberString, GrammaticalGender gender) =>
            Convert(number, numberString, gender, WordForm.Normal);

        /// <summary>
        /// Converts a number to its ordinal representation in Spanish with specified grammatical gender and word form.
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="numberString">The string representation of the number.</param>
        /// <param name="gender">The grammatical gender to use for the conversion.</param>
        /// <param name="wordForm">The word form to use for the conversion.</param>
        /// <returns>The ordinal representation of the number as a string.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the specified gender is not valid.</exception>
        public override string Convert(int number, string numberString, GrammaticalGender gender, WordForm wordForm)
        {
            // N/A in Spanish
            if (number is 0 or int.MinValue)
            {
                return "0";
            }

            if (number < 0)
            {
                return Convert(-number, GetNumberString(-number), gender);
            }

            return gender switch
            {
                GrammaticalGender.Masculine or GrammaticalGender.Neuter => numberString + GetWordForm(number, wordForm),
                GrammaticalGender.Feminine => numberString + ".ª",
                _ => throw new ArgumentOutOfRangeException(nameof(gender), gender, null),
            };
        }

        /// <summary>
        /// Gets the string representation of a number in the specified culture.
        /// </summary>
        /// <param name="number">The number to convert to a string.</param>
        /// <returns>The string representation of the number.</returns>
        string GetNumberString(int number) =>
            number.ToString(culture);

        /// <summary>
        /// Gets the word form for the ordinal representation based on the number and word form type.
        /// </summary>
        /// <param name="number">The number to evaluate.</param>
        /// <param name="wordForm">The word form type to evaluate.</param>
        /// <returns>The appropriate word form as a string.</returns>
        static string GetWordForm(int number, WordForm wordForm) =>
            (number % 10 == 1 || number % 10 == 3) && wordForm == WordForm.Abbreviation ? ".er" : ".º";
    }
}