namespace Humanizer;

/// <summary>
/// Provides functionality to convert numbers into their English ordinal string representations.
/// </summary>
class EnglishOrdinalizer : DefaultOrdinalizer
{
    /// <summary>
    /// Converts a given integer number into its ordinal string representation.
    /// </summary>
    /// <param name="number">The integer number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <returns>A string representing the ordinal form of the number.</returns>
    public override string Convert(int number, string numberString)
    {
        var nMod100 = number % 100;

        if (nMod100 is >= 11 and <= 20)
        {
            return numberString + "th";
        }

        return (number % 10) switch
        {
            1 => numberString + "st",
            2 => numberString + "nd",
            3 => numberString + "rd",
            _ => numberString + "th"
        };
    }
}