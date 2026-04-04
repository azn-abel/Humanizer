namespace Humanizer;

/// <summary>
/// The interface used to localise the Ordinalize method.
/// </summary>
public interface IOrdinalizer
{
    /// <summary>
    /// Ordinalizes the number to its string representation.
    /// </summary>
    /// <param name="number">The integer number to be converted.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <returns>A string representing the ordinalized form of the number.</returns>
    string Convert(int number, string numberString);

    /// <summary>
    /// Ordinalizes the number to a locale's specific form.
    /// </summary>
    /// <param name="number">The integer number to be converted.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <param name="wordForm">The specific word form to use for the conversion.</param>
    /// <returns>A string representing the ordinalized form of the number in the specified word form.</returns>
    string Convert(int number, string numberString, WordForm wordForm);

    /// <summary>
    /// Ordinalizes the number using the provided grammatical gender.
    /// </summary>
    /// <param name="number">The integer number to be converted.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>A string representing the ordinalized form of the number in the specified grammatical gender.</returns>
    string Convert(int number, string numberString, GrammaticalGender gender);

    /// <summary>
    /// Ordinalizes the number to a locale's specific form using the provided grammatical gender.
    /// </summary>
    /// <param name="number">The integer number to be converted.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <param name="wordForm">The specific word form to use for the conversion.</param>
    /// <returns>A string representing the ordinalized form of the number in the specified grammatical gender and word form.</returns>
    string Convert(int number, string numberString, GrammaticalGender gender, WordForm wordForm);
}