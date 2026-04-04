namespace Humanizer;

/// <summary>
/// Provides functionality to convert numbers to their ordinal representation in Romanian.
/// </summary>
class RomanianOrdinalizer : DefaultOrdinalizer
{
    /// <summary>
    /// Converts a number to its ordinal representation in Romanian using the masculine grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <returns>The ordinal representation of the number as a string.</returns>
    public override string Convert(int number, string numberString) =>
        Convert(number, numberString, GrammaticalGender.Masculine);

    /// <summary>
    /// Converts a number to its ordinal representation in Romanian based on the specified grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The ordinal representation of the number as a string.</returns>
    /// <remarks>
    /// Returns "0" for zero, "primul" for one in masculine, "prima" for one in feminine,
    /// and constructs the ordinal for other numbers based on the specified gender.
    /// </remarks>
    public override string Convert(int number, string numberString, GrammaticalGender gender)
    {
        // No ordinal for 0 (zero) in Romanian.
        if (number == 0)
        {
            return "0";
        }

        // Exception from the rule.
        if (number == 1)
        {
            if (gender == GrammaticalGender.Feminine)
            {
                return "prima"; // întâia
            }

            return "primul"; // întâiul
        }

        if (gender == GrammaticalGender.Feminine)
        {
            return $"a {numberString}-a";
        }

        return $"al {numberString}-lea";
    }
}