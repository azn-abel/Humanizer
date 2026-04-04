namespace Humanizer;

/// <summary>
/// Converts numbers to their Italian word representation.
/// </summary>
class ItalianNumberToWordsConverter : GenderedNumberToWordsConverter
{
    /// <summary>
    /// Converts a long integer to its Italian word representation.
    /// </summary>
    /// <param name="input">The number to convert.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <param name="addAnd">Indicates whether to include the word "and" in the conversion.</param>
    /// <returns>The Italian word representation of the number.</returns>
    /// <exception cref="NotImplementedException">Thrown when the input number is outside the range of an integer.</exception>
    public override string Convert(long input, GrammaticalGender gender, bool addAnd = true)
    {
        if (input is > int.MaxValue or < int.MinValue)
        {
            throw new NotImplementedException();
        }

        var number = (int)input;

        if (number < 0)
        {
            return "meno " + Convert(Math.Abs(number), gender);
        }

        var cruncher = new ItalianCardinalNumberCruncher(number, gender);

        return cruncher.Convert();
    }

    /// <summary>
    /// Converts an integer to its ordinal Italian word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The Italian ordinal word representation of the number.</returns>
    public override string ConvertToOrdinal(int number, GrammaticalGender gender)
    {
        var cruncher = new ItalianOrdinalNumberCruncher(number, gender);

        return cruncher.Convert();
    }
}