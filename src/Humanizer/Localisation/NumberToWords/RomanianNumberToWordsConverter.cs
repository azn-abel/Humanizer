namespace Humanizer;

/// <summary>
/// Converts numbers to their Romanian word representation.
/// </summary>
class RomanianNumberToWordsConverter : GenderedNumberToWordsConverter
{
    /// <summary>
    /// Converts a number to its word representation in Romanian.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <param name="addAnd">A boolean indicating whether to add "and" in the conversion.</param>
    /// <returns>The word representation of the number in Romanian.</returns>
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
    /// Converts a number to its ordinal word representation in Romanian.
    /// </summary>
    /// <param name="number">The number to convert to ordinal.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The ordinal word representation of the number in Romanian.</returns>
    public override string ConvertToOrdinal(int number, GrammaticalGender gender)
    {
        var converter = new RomanianOrdinalNumberConverter();
        return converter.Convert(number, gender);
    }
}