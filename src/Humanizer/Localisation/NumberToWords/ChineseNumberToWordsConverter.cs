namespace Humanizer;

/// <summary>
/// Converts numbers to their Chinese word representation.
/// </summary>
class ChineseNumberToWordsConverter : GenderlessNumberToWordsConverter
{
    /// <summary>
    /// The mapping of digits to their Chinese word equivalents.
    /// </summary>
    static readonly string[] UnitsMap = ["零", "一", "二", "三", "四", "五", "六", "七", "八", "九", "十"];

    /// <summary>
    /// Converts a long number to its Chinese word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <returns>A string representing the number in Chinese words.</returns>
    public override string Convert(long number) =>
        Convert(number, false, IsSpecial(number));

    /// <summary>
    /// Converts an integer number to its ordinal Chinese word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <returns>A string representing the ordinal number in Chinese words.</returns>
    public override string ConvertToOrdinal(int number) =>
        Convert(number, true, IsSpecial(number));

    /// <summary>
    /// Determines if a number is a special case in the range of 11 to 19.
    /// </summary>
    /// <param name="number">The number to check.</param>
    /// <returns>True if the number is between 11 and 19; otherwise, false.</returns>
    static bool IsSpecial(long number) => number is > 10 and < 20;

    /// <summary>
    /// Converts a long number to its Chinese word representation with options for ordinal and special cases.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="isOrdinal">Indicates whether the conversion is for an ordinal number.</param>
    /// <param name="isSpecial">Indicates whether the number is a special case.</param>
    /// <returns>A string representing the number in Chinese words.</returns>
    static string Convert(long number, bool isOrdinal, bool isSpecial)
    {
        if (number == 0)
        {
            return UnitsMap[0];
        }

        if (number < 0)
        {
            return $"负 {Convert(-number, false, false)}";
        }

        var parts = new List<string>();

        if (number / 1000000000000 > 0)
        {
            var format = "{0}兆";
            if (number % 1000000000000 < 100000000000 && number % 1000000000000 > 0)
            {
                format = "{0}兆零";
            }

            parts.Add(string.Format(format, Convert(number / 1000000000000, false, false)));
            number %= 1000000000000;
        }

        if (number / 100000000 > 0)
        {
            var format = "{0}亿";
            if (number % 100000000 < 10000000 && number % 100000000 > 0)
            {
                format = "{0}亿零";
            }

            parts.Add(string.Format(format, Convert(number / 100000000, false, false)));
            number %= 100000000;
        }

        if (number / 10000 > 0)
        {
            var format = "{0}万";
            if (number % 10000 < 1000 && number % 10000 > 0)
            {
                format = "{0}万零";
            }

            parts.Add(string.Format(format, Convert(number / 10000, false, false)));
            number %= 10000;
        }

        if (number / 1000 > 0)
        {
            var format = "{0}千";
            if (number % 1000 < 100 && number % 1000 > 0)
            {
                format = "{0}千零";
            }

            parts.Add(string.Format(format, Convert(number / 1000, false, false)));
            number %= 1000;
        }

        if (number / 100 > 0)
        {
            var format = "{0}百";
            if (number % 100 < 10 && number % 100 > 0)
            {
                format = "{0}百零";
            }

            parts.Add(string.Format(format, Convert(number / 100, false, false)));
            number %= 100;
        }

        if (number > 0)
        {
            if (number <= 10)
            {
                parts.Add(UnitsMap[number]);
            }
            else
            {
                var lastPart = $"{UnitsMap[number / 10]}十";
                if (number % 10 > 0)
                {
                    lastPart += $"{UnitsMap[number % 10]}";
                }

                parts.Add(lastPart);
            }
        }

        var toWords = string.Concat(parts);

        if (isSpecial)
        {
            toWords = toWords[1..];
        }

        if (isOrdinal)
        {
            toWords = $"第 {toWords}";
        }

        return toWords;
    }
}