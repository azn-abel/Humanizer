namespace Humanizer;

/// <summary>
/// Represents a German ordinalizer that converts numbers to their ordinal representation.
/// </summary>
class GermanOrdinalizer : DefaultOrdinalizer
{
    /// <summary>
    /// Converts the specified number to its ordinal representation in German.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <returns>A string representing the ordinal form of the number.</returns>
    public override string Convert(int number, string numberString) =>
        numberString + ".";
}