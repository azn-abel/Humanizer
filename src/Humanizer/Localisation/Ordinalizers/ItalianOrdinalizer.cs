namespace Humanizer;

/// <summary>
/// Provides functionality to convert numbers to their ordinal representation in Italian.
/// </summary>
class ItalianOrdinalizer : DefaultOrdinalizer
{
    /// <summary>
    /// Converts a number to its ordinal representation in Italian using the masculine grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <returns>The ordinal representation of the number as a string.</returns>
    public override string Convert(int number, string numberString) =>
        Convert(number, numberString, GrammaticalGender.Masculine);

    /// <summary>
    /// Converts a number to its ordinal representation in Italian based on the specified grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The ordinal representation of the number as a string.</returns>
    /// <remarks>
    /// Returns "0" for the input number 0, as there is no ordinal for 0 in Italian (neologism apart).
    /// </remarks>
    public override string Convert(int number, string numberString, GrammaticalGender gender)
    {
        // No ordinal for 0 in italian (neologism apart)
        if (number == 0)
        {
            return "0";
        }

        if (gender == GrammaticalGender.Feminine)
        {
            return numberString + "ª";
        }

        return numberString + "°";
    }
}