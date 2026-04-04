namespace Humanizer;

/// <summary>
/// Provides functionality to convert numbers into their German ordinal representation.
/// </summary>
class GermanOrdinalizer : DefaultOrdinalizer
{
    /// <summary>
    /// Converts the specified number into its ordinal string representation in German.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <returns>A string representing the ordinal form of the number in German.</returns>
    public override string Convert(int number, string numberString) =>
        numberString + ".";
}