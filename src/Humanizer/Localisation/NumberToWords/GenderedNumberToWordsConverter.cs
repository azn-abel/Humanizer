namespace Humanizer
{
    /// <summary>
    /// Abstract class for converting numbers to words with grammatical gender support.
    /// </summary>
    abstract class GenderedNumberToWordsConverter : INumberToWordsConverter
    {
        /// <summary>
        /// The default grammatical gender used for conversions.
        /// </summary>
        readonly GrammaticalGender defaultGender = defaultGender;

        /// <summary>
        /// Converts a number to its word representation using the default grammatical gender.
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <returns>The word representation of the number.</returns>
        public string Convert(long number) =>
            Convert(number, defaultGender);

        /// <summary>
        /// Converts a number to its word representation using the specified word form and default grammatical gender.
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="wordForm">The word form to use for conversion.</param>
        /// <returns>The word representation of the number.</returns>
        public string Convert(long number, WordForm wordForm) =>
            Convert(number, wordForm, defaultGender);

        /// <summary>
        /// Converts a number to its word representation using the default grammatical gender and an option to add "and".
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="addAnd">Indicates whether to add "and" in the word representation.</param>
        /// <returns>The word representation of the number.</returns>
        public string Convert(long number, bool addAnd) =>
            Convert(number, defaultGender);

        /// <summary>
        /// Converts a number to its word representation using the specified word form, default grammatical gender, and an option to add "and".
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="addAnd">Indicates whether to add "and" in the word representation.</param>
        /// <param name="wordForm">The word form to use for conversion.</param>
        /// <returns>The word representation of the number.</returns>
        public string Convert(long number, bool addAnd, WordForm wordForm) =>
            Convert(number, wordForm, defaultGender, addAnd);

        /// <summary>
        /// Converts a number to its word representation using the specified grammatical gender and an option to add "and".
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="gender">The grammatical gender to use for conversion.</param>
        /// <param name="addAnd">Indicates whether to add "and" in the word representation.</param>
        /// <returns>The word representation of the number.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the number is out of range for conversion.</exception>
        public abstract string Convert(long number, GrammaticalGender gender, bool addAnd = true);

        /// <summary>
        /// Converts a number to its word representation using the specified word form and grammatical gender.
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="wordForm">The word form to use for conversion.</param>
        /// <param name="gender">The grammatical gender to use for conversion.</param>
        /// <param name="addAnd">Indicates whether to add "and" in the word representation.</param>
        /// <returns>The word representation of the number.</returns>
        public virtual string Convert(long number, WordForm wordForm, GrammaticalGender gender, bool addAnd = true) =>
            Convert(number, gender, addAnd);

        /// <summary>
        /// Converts an integer to its ordinal word representation using the default grammatical gender.
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <returns>The ordinal word representation of the number.</returns>
        public string ConvertToOrdinal(int number) =>
            ConvertToOrdinal(number, defaultGender);

        /// <summary>
        /// Converts an integer to its ordinal word representation using the specified grammatical gender.
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="gender">The grammatical gender to use for conversion.</param>
        /// <returns>The ordinal word representation of the number.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the number is out of range for conversion.</exception>
        public abstract string ConvertToOrdinal(int number, GrammaticalGender gender);

        /// <summary>
        /// Converts an integer to its ordinal word representation using the specified word form and default grammatical gender.
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="wordForm">The word form to use for conversion.</param>
        /// <returns>The ordinal word representation of the number.</returns>
        public string ConvertToOrdinal(int number, WordForm wordForm) =>
            ConvertToOrdinal(number, defaultGender, wordForm);

        /// <summary>
        /// Converts an integer to its ordinal word representation using the specified grammatical gender and word form.
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <param name="gender">The grammatical gender to use for conversion.</param>
        /// <param name="wordForm">The word form to use for conversion.</param>
        /// <returns>The ordinal word representation of the number.</returns>
        public virtual string ConvertToOrdinal(int number, GrammaticalGender gender, WordForm wordForm) =>
            ConvertToOrdinal(number, gender);

        /// <summary>
        /// Converts an integer to its tuple representation using the default grammatical gender.
        /// </summary>
        /// <param name="number">The number to convert.</param>
        /// <returns>The tuple representation of the number.</returns>
        public virtual string ConvertToTuple(int number) =>
            Convert(number);
    }
}