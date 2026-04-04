namespace Humanizer;

/// <summary>
/// Converts numbers to their Japanese word representation.
/// </summary>
class JapaneseNumberToWordsConverter : GenderlessNumberToWordsConverter
{
    /// <summary>
    /// The mapping of single-digit numbers to their Japanese words.
    /// </summary>
    static readonly string[] UnitsMap1 = ["", "", "二", "三", "四", "五", "六", "七", "八", "九"];

    /// <summary>
    /// The mapping of tens, hundreds, and thousands to their Japanese words.
    /// </summary>
    static readonly string[] UnitsMap2 = ["", "十", "百", "千"];

    /// <summary>
    /// The mapping of larger units in Japanese number representation.
    /// </summary>
    static readonly string[] UnitsMap3 =
    [
        "", "万", "億", "兆", "京", "垓", "𥝱", "穣", "溝", "澗", "正", "載", "極",
        "恒河沙", "阿僧祇", "那由他", "不可思議", "無量大数"
    ];

    /// <summary>
    /// Converts a long number to its Japanese word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <returns>The Japanese word representation of the number.</returns>
    public override string Convert(long number) =>
        ConvertImpl(number, false);

    /// <summary>
    /// Converts an integer number to its ordinal Japanese word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <returns>The ordinal Japanese word representation of the number.</returns>
    public override string ConvertToOrdinal(int number) =>
        ConvertImpl(number, true);

    /// <summary>
    /// Converts a number to its Japanese word representation, with an option for ordinal representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="isOrdinal">Indicates whether to convert to ordinal form.</param>
    /// <returns>The Japanese word representation of the number.</returns>
    static string ConvertImpl(long number, bool isOrdinal)
    {
        if (number == 0)
        {
            return isOrdinal ? "〇番目" : "〇";
        }

        if (number < 0)
        {
            return $"マイナス {ConvertImpl(-number, false)}";
        }

        var parts = new List<string>();
        var groupLevel = 0;
        while (number > 0)
        {
            var groupNumber = number % 10000;
            number /= 10000;

            var n0 = groupNumber % 10;
            var n1 = (groupNumber % 100 - groupNumber % 10) / 10;
            var n2 = (groupNumber % 1000 - groupNumber % 100) / 100;
            var n3 = (groupNumber - groupNumber % 1000) / 1000;

            parts.Add(
                UnitsMap1[n3] + (n3 == 0 ? "" : UnitsMap2[3])
                              + UnitsMap1[n2] + (n2 == 0 ? "" : UnitsMap2[2])
                              + UnitsMap1[n1] + (n1 == 0 ? "" : UnitsMap2[1])
                              + (n0 == 1 ? "一" : UnitsMap1[n0])
                              + (groupNumber == 0 ? "" : UnitsMap3[groupLevel])
            );

            groupLevel++;
        }

        parts.Reverse();
        var toWords = string.Concat(parts);

        if (isOrdinal)
        {
            toWords = $"{toWords}番目";
        }

        return toWords;
    }
}