namespace Humanizer;

/// <summary>
/// Provides functionality to convert numbers into their ordinal string representation in Ukrainian.
/// </summary>
class UkrainianOrdinalizer : DefaultOrdinalizer
{
    /// <summary>
    /// Converts the specified number to its ordinal string representation in Ukrainian using the masculine grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <returns>The ordinal string representation of the number in masculine form.</returns>
    public override string Convert(int number, string numberString) =>
        Convert(number, numberString, GrammaticalGender.Masculine);

    /// <summary>
    /// Converts the specified number to its ordinal string representation in Ukrainian based on the specified grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The ordinal string representation of the number based on the specified gender.</returns>
    public override string Convert(int number, string numberString, GrammaticalGender gender)
    {
        if (gender == GrammaticalGender.Masculine)
        {
            return numberString + "-й";
        }

        if (gender == GrammaticalGender.Feminine)
        {
            if (number % 10 == 3)
            {
                return numberString + "-я";
            }

            return numberString + "-а";
        }

        if (gender == GrammaticalGender.Neuter)
        {
            if (number % 10 == 3)
            {
                return numberString + "-є";
            }
        }

        return numberString + "-е";
    }
}