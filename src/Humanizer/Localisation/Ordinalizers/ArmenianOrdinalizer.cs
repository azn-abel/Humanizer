namespace Humanizer;

/// <summary>
/// Provides functionality to convert numbers to their Armenian ordinal representation.
/// </summary>
class ArmenianOrdinalizer : DefaultOrdinalizer
{
    /// <summary>
    /// Converts a given number to its ordinal string representation in Armenian.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <returns>The ordinal string representation of the number in Armenian.</returns>
    public override string Convert(int number, string numberString)
    {
        if (number is 1 or -1)
        {
            return numberString + "-ին";
        }

        return numberString + "-րդ";
    }
}