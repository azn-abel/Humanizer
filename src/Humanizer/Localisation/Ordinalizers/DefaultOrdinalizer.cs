namespace Humanizer;

/// <summary>
/// Provides functionality to convert numbers into their ordinal string representations.
/// </summary>
class DefaultOrdinalizer : IOrdinalizer
{
    /// <summary>
    /// Converts a number to its ordinal string representation using the specified number string and grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The ordinal string representation of the number.</returns>
    public virtual string Convert(int number, string numberString, GrammaticalGender gender) =>
        Convert(number, numberString);

    /// <summary>
    /// Converts a number to its ordinal string representation using the specified number string.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <returns>The ordinal string representation of the number.</returns>
    public virtual string Convert(int number, string numberString) =>
        numberString;

    /// <summary>
    /// Converts a number to its ordinal string representation using the specified number string and word form.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <param name="wordForm">The word form to use for the conversion.</param>
    /// <returns>The ordinal string representation of the number.</returns>
    public virtual string Convert(int number, string numberString, WordForm wordForm) =>
        Convert(number, numberString, default, wordForm);

    /// <summary>
    /// Converts a number to its ordinal string representation using the specified number string, grammatical gender, and word form.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <param name="wordForm">The word form to use for the conversion.</param>
    /// <returns>The ordinal string representation of the number.</returns>
    public virtual string Convert(int number, string numberString, GrammaticalGender gender, WordForm wordForm) =>
        Convert(number, numberString, gender);
}