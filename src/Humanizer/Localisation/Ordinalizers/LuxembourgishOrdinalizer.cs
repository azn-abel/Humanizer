namespace Humanizer;

/// <summary>
/// Provides ordinalization functionality for Luxembourgish language.
/// </summary>
class LuxembourgishOrdinalizer : DefaultOrdinalizer
{
    /// <summary>
    /// Converts a number to its ordinal representation in Luxembourgish.
    /// </summary>
    /// <param name="number">The integer number to convert.</param>
    /// <param name="numberString">The string representation of the number.</param>
    /// <returns>A string representing the ordinal form of the number.</returns>
    public override string Convert(int number, string numberString) =>
        numberString + ".";
}