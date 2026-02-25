namespace Humanizer;

/// <summary>
/// Provides functionality to convert numbers to their ordinal representation in Russian.
/// </summary>
class RussianOrdinalizer : DefaultOrdinalizer
{
    /// <summary>
    /// Converts the specified number to its ordinal representation in Russian using the masculine grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <returns>The ordinal representation of the number as a string.</returns>
    public override string Convert(int number, string numberString) =>
        Convert(number, numberString, GrammaticalGender.Masculine);

    /// <summary>
    /// Converts the specified number to its ordinal representation in Russian based on the specified grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The ordinal representation of the number as a string.</returns>
    /// <remarks>
    /// If the gender is masculine, the suffix "-й" is added. 
    /// If the gender is feminine, the suffix "-я" is added. 
    /// For neuter gender, the suffix "-е" is added.
    /// </remarks>
    public override string Convert(int number, string numberString, GrammaticalGender gender)
    {
        if (gender == GrammaticalGender.Masculine)
        {
            return numberString + "-й";
        }

        if (gender == GrammaticalGender.Feminine)
        {
            return numberString + "-я";
        }

        return numberString + "-е";
    }
}