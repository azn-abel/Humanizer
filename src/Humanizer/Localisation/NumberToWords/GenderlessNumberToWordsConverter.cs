namespace Humanizer;

/// <summary>
/// Abstract base class for converting numbers to words without considering gender.
/// </summary>
abstract class GenderlessNumberToWordsConverter : INumberToWordsConverter
{
    /// <inheritdoc/>
    /// <summary>
    /// Converts a long number to its word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <returns>The word representation of the number.</returns>
    public abstract string Convert(long number);

    /// <summary>
    /// Converts a long number to its word representation using a specified word form.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="wordForm">The word form to use for conversion.</param>
    /// <returns>The word representation of the number.</returns>
    public string Convert(long number, WordForm wordForm) =>
        Convert(number);

    /// <summary>
    /// Converts a long number to its word representation, optionally adding "and".
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="addAnd">Indicates whether to add "and" in the word representation.</param>
    /// <returns>The word representation of the number.</returns>
    public virtual string Convert(long number, bool addAnd) =>
        Convert(number);

    /// <summary>
    /// Converts a long number to its word representation, optionally adding "and" and using a specified word form.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="addAnd">Indicates whether to add "and" in the word representation.</param>
    /// <param name="wordForm">The word form to use for conversion.</param>
    /// <returns>The word representation of the number.</returns>
    public string Convert(long number, bool addAnd, WordForm wordForm) =>
        Convert(number, wordForm);

    /// <summary>
    /// Converts a long number to its word representation, considering grammatical gender and optionally adding "and".
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender to consider for conversion.</param>
    /// <param name="addAnd">Indicates whether to add "and" in the word representation.</param>
    /// <returns>The word representation of the number.</returns>
    public virtual string Convert(long number, GrammaticalGender gender, bool addAnd = true) =>
        Convert(number);

    /// <summary>
    /// Converts a long number to its word representation, considering grammatical gender and using a specified word form, optionally adding "and".
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="wordForm">The word form to use for conversion.</param>
    /// <param name="gender">The grammatical gender to consider for conversion.</param>
    /// <param name="addAnd">Indicates whether to add "and" in the word representation.</param>
    /// <returns>The word representation of the number.</returns>
    public virtual string Convert(long number, WordForm wordForm, GrammaticalGender gender, bool addAnd = true) =>
        Convert(number, addAnd, wordForm);

    /// <summary>
    /// Converts an integer to its ordinal word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <returns>The ordinal word representation of the number.</returns>
    public abstract string ConvertToOrdinal(int number);

    /// <summary>
    /// Converts an integer to its ordinal word representation, considering grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender to consider for conversion.</param>
    /// <returns>The ordinal word representation of the number.</returns>
    public string ConvertToOrdinal(int number, GrammaticalGender gender) =>
        ConvertToOrdinal(number);

    /// <summary>
    /// Converts an integer to its ordinal word representation using a specified word form.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="wordForm">The word form to use for conversion.</param>
    /// <returns>The ordinal word representation of the number.</returns>
    public virtual string ConvertToOrdinal(int number, WordForm wordForm) =>
        ConvertToOrdinal(number);

    /// <summary>
    /// Converts an integer to its ordinal word representation, considering grammatical gender and using a specified word form.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender to consider for conversion.</param>
    /// <param name="wordForm">The word form to use for conversion.</param>
    /// <returns>The ordinal word representation of the number.</returns>
    public virtual string ConvertToOrdinal(int number, GrammaticalGender gender, WordForm wordForm) =>
        ConvertToOrdinal(number, wordForm);

    /// <summary>
    /// Converts an integer to its tuple word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <returns>The tuple word representation of the number.</returns>
    public virtual string ConvertToTuple(int number) =>
        Convert(number);
}