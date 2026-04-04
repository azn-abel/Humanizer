namespace Humanizer;

/// <summary>
/// An interface you should implement to localise ToWords and ToOrdinalWords methods.
/// </summary>
public interface INumberToWordsConverter
{
    /// <summary>
    /// Converts the number to string using the locale's default grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <returns>A string representation of the number.</returns>
    string Convert(long number);

    /// <summary>
    /// Converts the number to a specific string form using the locale's default grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="wordForm">The specific word form to use for conversion.</param>
    /// <returns>A string representation of the number in the specified word form.</returns>
    string Convert(long number, WordForm wordForm);

    /// <summary>
    /// Converts the number to string using the locale's default grammatical gender with or without adding 'And'.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="addAnd">Specify whether to add "And" or not.</param>
    /// <returns>A string representation of the number.</returns>
    string Convert(long number, bool addAnd);

    /// <summary>
    /// Converts the number to a specific string form using the locale's default grammatical gender with or without adding 'And'.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="addAnd">Specify whether to add "And" or not.</param>
    /// <param name="wordForm">The specific word form to use for conversion.</param>
    /// <returns>A string representation of the number in the specified word form.</returns>
    string Convert(long number, bool addAnd, WordForm wordForm);

    /// <summary>
    /// Converts the number to string using the provided grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender to use for conversion.</param>
    /// <param name="addAnd">Specify whether to add "And" or not. Default is true.</param>
    /// <returns>A string representation of the number.</returns>
    string Convert(long number, GrammaticalGender gender, bool addAnd = true);

    /// <summary>
    /// Converts the number to a specific string form using the provided grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="wordForm">The specific word form to use for conversion.</param>
    /// <param name="gender">The grammatical gender to use for conversion.</param>
    /// <param name="addAnd">Specify whether to add "And" or not. Default is true.</param>
    /// <returns>A string representation of the number in the specified word form.</returns>
    string Convert(long number, WordForm wordForm, GrammaticalGender gender, bool addAnd = true);

    /// <summary>
    /// Converts the number to ordinal string using the locale's default grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert to ordinal.</param>
    /// <returns>A string representation of the ordinal number.</returns>
    string ConvertToOrdinal(int number);

    /// <summary>
    /// Converts the number to a specific ordinal string form using the locale's default grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert to ordinal.</param>
    /// <param name="wordForm">The specific word form to use for conversion.</param>
    /// <returns>A string representation of the ordinal number in the specified word form.</returns>
    string ConvertToOrdinal(int number, WordForm wordForm);

    /// <summary>
    /// Converts the number to ordinal string using the provided grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert to ordinal.</param>
    /// <param name="gender">The grammatical gender to use for conversion.</param>
    /// <returns>A string representation of the ordinal number.</returns>
    string ConvertToOrdinal(int number, GrammaticalGender gender);

    /// <summary>
    /// Converts the number to a specific ordinal string form using the provided grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert to ordinal.</param>
    /// <param name="gender">The grammatical gender to use for conversion.</param>
    /// <param name="wordForm">The specific word form to use for conversion.</param>
    /// <returns>A string representation of the ordinal number in the specified word form.</returns>
    string ConvertToOrdinal(int number, GrammaticalGender gender, WordForm wordForm);

    /// <summary>
    /// Converts integer to named tuple (e.g. 'single', 'double' etc.).
    /// </summary>
    /// <param name="number">The number to convert to a named tuple.</param>
    /// <returns>A string representation of the named tuple.</returns>
    string ConvertToTuple(int number);
}