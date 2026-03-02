namespace Humanizer;

/// <summary>
/// The interface used to localise the Ordinalize method
/// </summary>
public interface IOrdinalizer
{
    /// <summary>
    /// Ordinalizes the number
    /// </summary>
    /// <param name="number">The number to be ordinalized.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <returns>The ordinalized string representation of the number.</returns>
    string Convert(int number, string numberString);

    /// <summary>
    /// Ordinalizes the number to a locale's specific form.
    /// </summary>
    /// <param name="number">The number to be ordinalized.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <param name="wordForm">The specific form of the word to use for ordinalization.</param>
    /// <returns>The ordinalized string representation of the number in the specified form.</returns>
    string Convert(int number, string numberString, WordForm wordForm);

    /// <summary>
    /// Ordinalizes the number using the provided grammatical gender
    /// </summary>
    /// <param name="number">The number to be ordinalized.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <param name="gender">The grammatical gender to use for ordinalization.</param>
    /// <returns>The ordinalized string representation of the number in the specified gender.</returns>
    string Convert(int number, string numberString, GrammaticalGender gender);

    /// <summary>
    /// Ordinalizes the number to a locale's specific form using the provided grammatical gender.
    /// </summary>
    /// <param name="number">The number to be ordinalized.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <param name="gender">The grammatical gender to use for ordinalization.</param>
    /// <param name="wordForm">The specific form of the word to use for ordinalization.</param>
    /// <returns>The ordinalized string representation of the number in the specified gender and form.</returns>
    string Convert(int number, string numberString, GrammaticalGender gender, WordForm wordForm);
}