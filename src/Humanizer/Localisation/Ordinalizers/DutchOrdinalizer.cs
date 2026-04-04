namespace Humanizer;

/// <summary>
/// Provides functionality to convert numbers to their ordinal representation in Dutch.
/// </summary>
class DutchOrdinalizer : DefaultOrdinalizer
{
    /// <summary>
    /// Converts a number to its ordinal representation in Dutch using the masculine grammatical gender.
/// </summary>
/// <param name="number">The number to convert.</param>
/// <param name="numberString">The string representation of the number.</param>
/// <returns>The ordinal representation of the number as a string.</returns>
    public override string Convert(int number, string numberString) =>
        Convert(number, numberString, GrammaticalGender.Masculine);

    /// <summary>
    /// Converts a number to its ordinal representation in Dutch based on the specified grammatical gender.
/// </summary>
/// <param name="number">The number to convert.</param>
/// <param name="numberString">The string representation of the number.</param>
/// <param name="gender">The grammatical gender to use for the conversion.</param>
/// <returns>The ordinal representation of the number as a string.</returns>
/// <remarks>In Dutch, the ordinal representation is formed by appending "e" to the number string.</remarks>
/// <exception cref="ArgumentOutOfRangeException">Thrown when the number is less than 0.</exception>
    public override string Convert(int number, string numberString, GrammaticalGender gender)
    {
        // N/A in Dutch
        if (number == 0)
        {
            return "0";
        }

        return numberString + "e";
    }
}