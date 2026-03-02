namespace Humanizer;

/// <summary>
/// Converts English words representing numbers into their numeric form.
/// </summary>
internal partial class EnglishWordsToNumberConverter : GenderlessWordsToNumberConverter
{
    private const string OrdinalSuffixPattern = @"\b(\d+)(st|nd|rd|th)\b";

#if NET7_0_OR_GREATER
    /// <summary>
    /// Generates a regex for matching ordinal suffixes.
    /// </summary>
    /// <returns>A <see cref="Regex"/> instance for matching ordinal suffixes.</returns>
    [GeneratedRegex(OrdinalSuffixPattern)]
    private static partial Regex OrdinalSuffixRegexGenerated();
    
    /// <summary>
    /// Gets the regex for matching ordinal suffixes.
    /// </summary>
    /// <returns>A <see cref="Regex"/> instance for matching ordinal suffixes.</returns>
    private static Regex OrdinalSuffixRegex() => OrdinalSuffixRegexGenerated();
#else
    /// <summary>
    /// The regex field for matching ordinal suffixes.
    /// </summary>
    private static readonly Regex OrdinalSuffixRegexField = new(OrdinalSuffixPattern, RegexOptions.Compiled);

    /// <summary>
    /// Gets the regex for matching ordinal suffixes.
    /// </summary>
    /// <returns>A <see cref="Regex"/> instance for matching ordinal suffixes.</returns>
    private static Regex OrdinalSuffixRegex() => OrdinalSuffixRegexField;
#endif

    /// <summary>
    /// A dictionary mapping number words to their numeric values.
    /// </summary>
    private static readonly FrozenDictionary<string, int> NumbersMap = new Dictionary<string, int>
    {
        {"zero",0}, {"one",1}, {"two",2}, {"three",3}, {"four",4}, {"five",5},
        {"six",6}, {"seven",7}, {"eight",8}, {"nine",9}, {"ten",10},
        {"eleven",11}, {"twelve",12}, {"thirteen",13}, {"fourteen",14},
        {"fifteen",15}, {"sixteen",16}, {"seventeen",17}, {"eighteen",18},
        {"nineteen",19}, {"twenty", 20}, {"thirty", 30}, {"forty", 40},
        {"fifty", 50}, {"sixty", 60}, {"seventy", 70}, {"eighty", 80},
        {"ninety", 90}, {"hundred", 100}, {"thousand", 1000},
        {"million", 1_000_000}, {"billion", 1_000_000_000}
    }.ToFrozenDictionary();

    /// <summary>
    /// A dictionary mapping ordinal words to their numeric values.
    /// </summary>
    private static readonly FrozenDictionary<string, int> OrdinalsMap = new Dictionary<string, int>
    {
        {"first",1}, {"second",2}, {"third",3}, {"fourth",4}, {"fifth",5},
        {"sixth",6}, {"seventh",7}, {"eighth",8}, {"ninth",9}, {"tenth",10},
        {"eleventh",11}, {"twelfth",12}, {"thirteenth",13}, {"fourteenth",14},
        {"fifteenth",15}, {"sixteenth",16}, {"seventeenth",17}, {"eighteenth",18},
        {"nineteenth",19}, {"twentieth",20}, {"thirtieth",30},
        {"fortieth",40}, {"fiftieth",50}, {"sixtieth",60}, {"seventieth",70},
        {"eightieth",80}, {"ninetieth",90}, {"hundredth",100}, {"thousandth",1000}
    }.ToFrozenDictionary();

    /// <summary>
    /// Converts a string of words representing a number into its numeric form.
    /// </summary>
    /// <param name="words">The words representing the number.</param>
    /// <returns>The numeric value of the words.</returns>
    /// <exception cref="ArgumentException">Thrown when the input words cannot be recognized as a number.</exception>
    public override int Convert(string words)
    {
        if (!TryConvert(words, out var result, out var unrecognizedword))
        {
            throw new ArgumentException($"Unrecognized number word: {unrecognizedword}");
        }

        return result;
    }

    /// <summary>
    /// Attempts to convert a string of words representing a number into its numeric form.
    /// </summary>
    /// <param name="words">The words representing the number.</param>
    /// <param name="result">The numeric value of the words if conversion is successful.</param>
    /// <returns><c>true</c> if conversion is successful; otherwise, <c>false</c>.</returns>
    public override bool TryConvert(string words, out int result) => TryConvert(words, out result, out _);

    /// <summary>
    /// Attempts to convert a string of words representing a number into its numeric form.
    /// </summary>
    /// <param name="words">The words representing the number.</param>
    /// <param name="parsedValue">The numeric value of the words if conversion is successful.</param>
    /// <param name="unrecognizedWord">The unrecognized word if conversion fails.</param>
    /// <returns><c>true</c> if conversion is successful; otherwise, <c>false</c>.</returns>
    /// <exception cref="ArgumentException">Thrown when the input words cannot be empty.</exception>
    public override bool TryConvert(string words, out int parsedValue, out string? unrecognizedWord)
    {
        if (string.IsNullOrWhiteSpace(words))
        {
            throw new ArgumentException("Input words cannot be empty.");
        }

        unrecognizedWord = null;

        words = words.Replace(",", "")
                     .Replace(" and ", " ")
                     .ToLowerInvariant()
                     .Trim();

        var isNegative = words.StartsWith("minus ") || words.StartsWith("negative ");
        if (isNegative)
        {
            words = words.Replace("minus ", "").Replace("negative ", "").Trim();
        }

        // Remove ordinal suffixes (st, nd, rd, th)
        words = OrdinalSuffixRegex().Replace(words, "$1");
        words = words.Replace("-", " ");

        if (int.TryParse(words, out var numericValue))
        {
            parsedValue = isNegative ? -numericValue : numericValue;
            return true;
        }

        if (OrdinalsMap.TryGetValue(words, out var ordinalValue))
        {
            parsedValue = isNegative ? -ordinalValue : ordinalValue;
            return true;
        }
        if (TryConvertWordsToNumber(words, out var numberValue, out var unrecognizedNumberWord))
        {
            parsedValue = isNegative ? -numberValue : numberValue;
            return true;
        }

        unrecognizedWord = unrecognizedNumberWord;
        parsedValue = default;
        return false;
    }

    /// <summary>
    /// Attempts to convert a string of words into a numeric value.
    /// </summary>
    /// <param name="words">The words representing the number.</param>
    /// <param name="result">The numeric value of the words if conversion is successful.</param>
    /// <param name="unrecognizedWord">The unrecognized word if conversion fails.</param>
    /// <returns><c>true</c> if conversion is successful; otherwise, <c>false</c>.</returns>
    private static bool TryConvertWordsToNumber(string words, out int result, out string? unrecognizedWord)
    {
        var wordsArray = words.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        result = 0;
        unrecognizedWord = null;
        var current = 0;
        var hasOrdinal = false;

        foreach (var word in wordsArray)
        {
            if (OrdinalsMap.TryGetValue(word, out var ordinalValue))
            {
                result += current + ordinalValue;
                hasOrdinal = true;
                break; // Stop processing after an ordinal
            }

            if (!NumbersMap.TryGetValue(word, out var value))
            {
                unrecognizedWord = word;
                return false;
            }

            if (value == 100)
            {
                current = (current == 0 ? 1 : current) * 100;
            }
            else if (value >= 1000)
            {
                result += (current == 0 ? 1 : current) * value;
                current = 0;
            }
            else
            {
                current += value;
            }
        }

        if (!hasOrdinal)
        {
            result += current;
        }

        return true;
    }
}