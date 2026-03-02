namespace Humanizer;

/// <summary>
/// Provides functionality to convert numbers to their ordinal representation in Azerbaijani.
/// </summary>
class AzerbaijaniOrdinalizer : DefaultOrdinalizer
{
    /// <summary>
    /// Converts a given number to its ordinal representation as a string.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <returns>A string representing the ordinal form of the number.</returns>
    public override string Convert(int number, string numberString) =>
        numberString + ".";
}