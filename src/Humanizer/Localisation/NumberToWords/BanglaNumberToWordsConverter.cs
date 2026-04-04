namespace Humanizer;

/// <summary>
/// Converts numbers to their corresponding words in Bangla.
/// </summary>
class BanglaNumberToWordsConverter :
    GenderlessNumberToWordsConverter
{
    /// <summary>
    /// A mapping of unit numbers to their Bangla word representations.
    /// </summary>
    static readonly string[] UnitsMap =
    [
        "শূন্য", "এক", "দুই", "তিন", "চার", "পাঁচ", "ছয়", "সাত", "আট", "নয়", "দশ",
        "এগারো", "বারো", "তেরো", "চোদ্দ", "পনেরো", "ষোল", "সতেরো", "আঠারো", "উনিশ", "বিশ",
        "একুশ", "বাইশ", "তেইশ", "চব্বিশ", "পঁচিশ", "ছাব্বিশ", "সাতাশ", "আঠাশ", "উনতিরিশ", "তিরিশ",
        "একতিরিশ", "বত্রিশ", "তেত্রিশ", "চৌঁতিরিশ", "পঁয়তিরিশ", "ছত্রিশ", "সাঁইতিরিশ", "আটতিরিশ", "উনচল্লিশ", "চল্লিশ",
        "একচল্লিশ", "বিয়াল্লিশ", "তেতাল্লিশ", "চুয়াল্লিশ", "পঁয়তাল্লিশ", "ছেচাল্লিশ", "সাতচল্লিশ", "আটচল্লিশ", "উনপঞ্চাশ", "পঞ্চাশ",
        "একান্ন", "বাহান্ন", "তিপ্পান্ন", "চুয়ান্ন", "পঞ্চান্ন", "ছাপ্পান্ন", "সাতান্ন", "আটান্ন", "উনষাট", "ষাট",
        "একষট্টি", "বাষট্টি", "তেষট্টি", "চৌষট্টি", "পঁয়ষট্টি", "ছেষট্টি", "সাতষট্টি", "আটষট্টি", "উনসত্তর", "সত্তর",
        "একাত্তর", "বাহাত্তর", "তিয়াত্তর", "চুয়াত্তর", "পঁচাত্তর", "ছিয়াত্তর", "সাতাত্তর", "আটাত্তর", "উনআশি", "আশি",
        "একাশি", "বিরাশি", "তিরাশি", "চুরাশি", "পঁচাশি", "ছিয়াশি", "সাতাশি", "আটাশি", "উননব্বই", "নব্বই",
        "একানব্বই", "বিরানব্বই", "তিরানব্বিই", "চুরানব্বই", "পঁচানব্বই", "ছিয়ানব্বই", "সাতানব্বই", "আটানব্বই", "নিরানব্বই"
    };

    /// <summary>
    /// A mapping of hundred numbers to their Bangla word representations.
    /// </summary>
    static readonly string[] HundredsMap =
    [
        "শূন্য", "একশ", "দুইশ", "তিনশ", "চারশ", "পাঁচশ", "ছয়শ", "সাতশ", "আটশ", "নয়শ"
    ];

    /// <summary>
    /// A dictionary of exceptions for ordinal numbers and their Bangla word representations.
    /// </summary>
    static readonly FrozenDictionary<int, string> OrdinalExceptions = new Dictionary<int, string>
    {
        {
            1, "প্রথম"
        },
        {
            2, "দ্বিতীয়"
        },
        {
            3, "তৃতীয়"
        },
        {
            4, "চতুর্থ"
        },
        {
            5, "পঞ্চম"
        },
        {
            6, "ষষ্ট"
        },
        {
            7, "সপ্তম"
        },
        {
            8, "অষ্টম"
        },
        {
            9, "নবম"
        },
        {
            10, "দশম"
        },
        {
            11, "একাদশ"
        },
        {
            12, "দ্বাদশ"
        },
        {
            13, "ত্রয়োদশ"
        },
        {
            14, "চতুর্দশ"
        },
        {
            15, "পঞ্চদশ"
        },
        {
            16, "ষোড়শ"
        },
        {
            17, "সপ্তদশ"
        },
        {
            18, "অষ্টাদশ"
        },
        {
            100, "শত তম"
        },
        {
            1000, "হাজার তম"
        },
        {
            100000, "লক্ষ তম"
        },
        {
            10000000, "কোটি তম"
        },
    }.ToFrozenDictionary();

    /// <summary>
    /// Converts a given integer to its ordinal representation in Bangla.
    /// </summary>
    /// <param name="number">The integer number to convert.</param>
    /// <returns>The ordinal representation of the number in Bangla.</returns>
    public override string ConvertToOrdinal(int number)
    {
        if (ExceptionNumbersToWords(number, out var exceptionString))
        {
            return exceptionString;
        }

        return Convert(number) + " তম";
    }

    /// <summary>
    /// Converts a given long integer to its word representation in Bangla.
    /// </summary>
    /// <param name="input">The long integer number to convert.</param>
    /// <returns>The word representation of the number in Bangla.</returns>
    /// <exception cref="NotImplementedException">Thrown when the input is outside the range of int.</exception>
    public override string Convert(long input)
    {
        if (input is > int.MaxValue or < int.MinValue)
        {
            throw new NotImplementedException();
        }

        var number = (int)input;

        if (number == 0)
        {
            return UnitsMap[0];
        }

        if (number < 0)
        {
            return $"ঋণাত্মক {Convert(-number)}";
        }

        var parts = new List<string>();

        if (number / 10000000 > 0)
        {
            parts.Add($"{Convert(number / 10000000)} কোটি");
            number %= 10000000;
        }

        if (number / 100000 > 0)
        {
            parts.Add($"{Convert(number / 100000)} লক্ষ");
            number %= 100000;
        }

        if (number / 1000 > 0)
        {
            parts.Add($"{Convert(number / 1000)} হাজার");
            number %= 1000;
        }

        if (number / 100 > 0)
        {
            parts.Add($"{HundredsMap[number / 100]}");
            number %= 100;
        }

        if (number > 0)
        {
            parts.Add(UnitsMap[number]);
        }

        return string.Join(" ", parts);
    }

    /// <summary>
    /// Checks if the given number has an exception mapping and retrieves the corresponding words.
    /// </summary>
    /// <param name="number">The integer number to check.</param>
    /// <param name="words">The output parameter that will contain the corresponding words if found.</param>
    /// <returns>True if the number has an exception mapping; otherwise, false.</returns>
    static bool ExceptionNumbersToWords(int number, [NotNullWhen(true)] out string? words) =>
        OrdinalExceptions.TryGetValue(number, out words);
}