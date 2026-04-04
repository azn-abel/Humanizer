namespace Humanizer;

/// <summary>
/// Provides functionality to convert numbers into their Icelandic ordinal representation.
/// </summary>
class IcelandicOrdinalizer : DefaultOrdinalizer
{
    /// <summary>
    /// Converts the specified number into its ordinal string representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <returns>A string representing the ordinal form of the number.</returns>
    public override string Convert(int number, string numberString) =>
        numberString + ".";
}