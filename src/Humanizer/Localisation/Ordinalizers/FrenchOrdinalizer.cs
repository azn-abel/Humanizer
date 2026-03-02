namespace Humanizer;

/// <summary>
/// Provides functionality to convert numbers to their ordinal representation in French.
/// </summary>
class FrenchOrdinalizer : DefaultOrdinalizer
{
    /// <summary>
    /// Converts the specified number to its ordinal representation in French using the masculine grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <returns>The ordinal representation of the number as a string.</returns>
    public override string Convert(int number, string numberString) =>
        Convert(number, numberString, GrammaticalGender.Masculine);

    /// <summary>
    /// Converts the specified number to its ordinal representation in French using the specified grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The ordinal representation of the number as a string.</returns>
    /// <remarks>
    /// If the number is 1 and the gender is feminine, "ère" is appended to the number string.
    /// If the number is 1 and the gender is masculine, "er" is appended to the number string.
    /// For all other numbers, "ème" is appended to the number string.
    /// </remarks>
    public override string Convert(int number, string numberString, GrammaticalGender gender)
    {
        if (number == 1)
        {
            if (gender == GrammaticalGender.Feminine)
            {
                return numberString + "ère";
            }

            return numberString + "er";
        }

        return numberString + "ème";
    }
}