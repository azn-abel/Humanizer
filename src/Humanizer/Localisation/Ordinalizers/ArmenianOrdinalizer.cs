namespace Humanizer;

/// <summary>
/// Provides functionality to convert numbers into their Armenian ordinal representation.
/// </summary>
class ArmenianOrdinalizer : DefaultOrdinalizer
{
    /// <summary>
    /// Converts a given number into its corresponding Armenian ordinal string.
    /// </summary>
    /// <param name="number">The integer number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <returns>A string representing the ordinal form of the number in Armenian.</returns>
    public override string Convert(int number, string numberString)
    {
        if (number is 1 or -1)
        {
            return numberString + "-ին";
        }

        return numberString + "-րդ";
    }
}