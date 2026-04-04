namespace Humanizer;

/// <summary>
/// Converts numbers to their corresponding words in Uzbek Cyrillic.
/// </summary>
class UzbekCyrlNumberToWordConverter : GenderlessNumberToWordsConverter
{
    /// <summary>
    /// The mapping of units in Uzbek Cyrillic.
    /// </summary>
    static readonly string[] UnitsMap = ["нол", "бир", "икки", "уч", "тўрт", "беш", "олти", "етти", "саккиз", "тўққиз"];

    /// <summary>
    /// The mapping of tens in Uzbek Cyrillic.
    /// </summary>
    static readonly string[] TensMap = ["нол", "ўн", "йигирма", "ўттиз", "қирқ", "эллик", "олтмиш", "етмиш", "саксон", "тўқсон"];

    /// <summary>
    /// The suffixes used for ordinal numbers in Uzbek Cyrillic.
    /// </summary>
    static readonly string[] OrdinalSuffixes = ["инчи", "нчи"];

    /// <summary>
    /// Converts a long integer to its corresponding words in Uzbek Cyrillic.
    /// </summary>
    /// <param name="input">The number to convert.</param>
    /// <returns>The words representing the number in Uzbek Cyrillic.</returns>
    /// <exception cref="NotImplementedException">Thrown when the input number is outside the range of int.</exception>
    public override string Convert(long input)
    {
        if (input is > int.MaxValue or < int.MinValue)
        {
            throw new NotImplementedException();
        }

        var number = (int)input;
        if (number < 0)
        {
            return $"минус {Convert(-number, true)}";
        }

        return Convert(number, true);
    }

    /// <summary>
    /// Converts an integer to its corresponding words in Uzbek Cyrillic.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="checkForHundredRule">A flag indicating whether to check for the hundred rule.</param>
    /// <returns>The words representing the number in Uzbek Cyrillic.</returns>
    static string Convert(int number, bool checkForHundredRule)
    {
        if (number == 0)
        {
            return UnitsMap[0];
        }

        if (checkForHundredRule && number == 100)
        {
            return "юз";
        }

        var sb = new StringBuilder();

        if (number / 1000000000 > 0)
        {
            sb.AppendFormat("{0} миллиард ", Convert(number / 1000000000, false));
            number %= 1000000000;
        }

        if (number / 1000000 > 0)
        {
            sb.AppendFormat("{0} миллион ", Convert(number / 1000000, true));
            number %= 1000000;
        }

        var thousand = number / 1000;
        if (thousand > 0)
        {
            sb.AppendFormat("{0} минг ", Convert(thousand, true));
            number %= 1000;
        }

        var hundred = number / 100;
        if (hundred > 0)
        {
            sb.AppendFormat("{0} юз ", Convert(hundred, false));
            number %= 100;
        }

        if (number / 10 > 0)
        {
            sb.AppendFormat("{0} ", TensMap[number / 10]);
            number %= 10;
        }

        if (number > 0)
        {
            sb.AppendFormat("{0} ", UnitsMap[number]);
        }

        return sb
            .ToString()
            .Trim();
    }

    /// <summary>
    /// Converts an integer to its corresponding ordinal words in Uzbek Cyrillic.
    /// </summary>
    /// <param name="number">The number to convert to ordinal.</param>
    /// <returns>The ordinal words representing the number in Uzbek Cyrillic.</returns>
    public override string ConvertToOrdinal(int number)
    {
        var word = Convert(number);
        var i = 0;
        if (string.IsNullOrEmpty(word))
        {
            return string.Empty;
        }

        var lastChar = word[^1];
        if (lastChar is 'и' or 'а')
        {
            i = 1;
        }

        return $"{word}{OrdinalSuffixes[i]}";
    }
}