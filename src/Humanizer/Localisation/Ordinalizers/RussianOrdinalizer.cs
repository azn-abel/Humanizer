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
    /// Converts the specified number to its ordinal representation in Russian using the specified grammatical gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The ordinal representation of the number as a string.</returns>
    /// <remarks>
    /// The method appends the appropriate suffix based on the specified gender:
    /// - Masculine: "-й"
    /// - Feminine: "-я"
    /// - Neuter: "-е"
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