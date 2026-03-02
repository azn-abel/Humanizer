namespace Humanizer;

/// <summary>
/// Provides the default implementation for ordinalizing numbers.
/// </summary>
class DefaultOrdinalizer : IOrdinalizer
{
    /// <summary>
    /// Converts a number to its ordinal representation as a string, considering grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <param name="gender">The grammatical gender to consider for the conversion.</param>
    /// <returns>The ordinal representation of the number as a string.</returns>
    public virtual string Convert(int number, string numberString, GrammaticalGender gender) =>
        Convert(number, numberString);

    /// <summary>
    /// Converts a number to its ordinal representation as a string.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <returns>The ordinal representation of the number as a string.</returns>
    public virtual string Convert(int number, string numberString) =>
        numberString;

    /// <summary>
    /// Converts a number to its ordinal representation as a string, considering word form.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <param name="wordForm">The word form to consider for the conversion.</param>
    /// <returns>The ordinal representation of the number as a string.</returns>
    public virtual string Convert(int number, string numberString, WordForm wordForm) =>
        Convert(number, numberString, default, wordForm);

    /// <summary>
    /// Converts a number to its ordinal representation as a string, considering grammatical gender and word form.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <param name="gender">The grammatical gender to consider for the conversion.</param>
    /// <param name="wordForm">The word form to consider for the conversion.</param>
    /// <returns>The ordinal representation of the number as a string.</returns>
    public virtual string Convert(int number, string numberString, GrammaticalGender gender, WordForm wordForm) =>
        Convert(number, numberString, gender);
}