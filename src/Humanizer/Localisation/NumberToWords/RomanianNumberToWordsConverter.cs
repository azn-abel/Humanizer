namespace Humanizer;

/// <summary>
/// Converts numbers to their Romanian word representation.
/// </summary>
class RomanianNumberToWordsConverter : GenderedNumberToWordsConverter
{
    /// <summary>
    /// Converts a long number to its Romanian word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <param name="addAnd">Indicates whether to include the word "și" (and) in the output.</param>
    /// <returns>The Romanian word representation of the number.</returns>
    /// <exception cref="NotImplementedException">Thrown when the number is outside the range of int.</exception>
    public override string Convert(long number, GrammaticalGender gender, bool addAnd = true)
    {
        if (number is > int.MaxValue or < int.MinValue)
        {
            throw new NotImplementedException();
        }

        var converter = new RomanianCardinalNumberConverter();
        return converter.Convert((int)number, gender);
    }

    /// <summary>
    /// Converts an integer number to its ordinal Romanian word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The Romanian ordinal word representation of the number.</returns>
    public override string ConvertToOrdinal(int number, GrammaticalGender gender)
    {
        var converter = new RomanianOrdinalNumberConverter();
        return converter.Convert(number, gender);
    }
}