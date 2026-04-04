namespace Humanizer;

/// <summary>
/// Provides functionality to convert numbers into their ordinal representation in Hungarian.
/// </summary>
class HungarianOrdinalizer : DefaultOrdinalizer
{
    /// <summary>
    /// Converts the specified number into its ordinal representation as a string.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <returns>A string representing the ordinal form of the number in Hungarian, suffixed with a dot.</returns>
    public override string Convert(int number, string numberString) => numberString + ".";
}