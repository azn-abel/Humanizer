namespace Humanizer;

/// <summary>
/// Converts numbers to their Norwegian Bokmål word representation.
/// </summary>
class NorwegianBokmalNumberToWordsConverter : GenderedNumberToWordsConverter
{
    /// <summary>
    /// Maps unit numbers to their corresponding Norwegian Bokmål words.
    /// </summary>
    static readonly string[] UnitsMap = ["null", "en", "to", "tre", "fire", "fem", "seks", "sju", "åtte", "ni", "ti", "elleve", "tolv", "tretten", "fjorten", "femten", "seksten", "sytten", "atten", "nitten"];

    /// <summary>
    /// Maps tens numbers to their corresponding Norwegian Bokmål words.
    /// </summary>
    static readonly string[] TensMap = ["null", "ti", "tjue", "tretti", "førti", "femti", "seksti", "sytti", "åtti", "nitti"];

    /// <summary>
    /// Contains exceptions for ordinal number conversions.
    /// </summary>
    static readonly FrozenDictionary<int, string> OrdinalExceptions = new Dictionary<int, string>
    {
        {
            0, "nullte"
        },
        {
            1, "første"
        },
        {
            2, "andre"
        },
        {
            3, "tredje"
        },
        {
            4, "fjerde"
        },
        {
            5, "femte"
        },
        {
            6, "sjette"
        },
        {
            11, "ellevte"
        },
        {
            12, "tolvte"
        }
    }.ToFrozenDictionary();

    /// <summary>
    /// Converts a number to its word representation in Norwegian Bokmål.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <param name="addAnd">Indicates whether to add "and" in the output.</param>
    /// <returns>The word representation of the number.</returns>
    /// <exception cref="NotImplementedException">Thrown when the number is outside the range of int.</exception>
    public override string Convert(long number, GrammaticalGender gender, bool addAnd = true)
    {
        if (number is > int.MaxValue or < int.MinValue)
        {
            throw new NotImplementedException();
        }

        return Convert((int)number, false, gender);
    }

    /// <summary>
    /// Converts a number to its ordinal word representation in Norwegian Bokmål.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The ordinal word representation of the number.</returns>
    public override string ConvertToOrdinal(int number, GrammaticalGender gender) =>
        Convert(number, true, gender);

    /// <summary>
    /// Converts a number to its word representation in Norwegian Bokmål.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="isOrdinal">Indicates whether the conversion is for an ordinal number.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The word representation of the number.</returns>
    string Convert(int number, bool isOrdinal, GrammaticalGender gender)
    {
        if (number == 0)
        {
            return GetUnitValue(0, isOrdinal);
        }

        if (number < 0)
        {
            return $"minus {Convert(-number, isOrdinal, gender)}";
        }

        if (number == 1)
        {
            switch (gender)
            {
                case GrammaticalGender.Feminine:
                    return "ei";
                case GrammaticalGender.Neuter:
                    return "et";
            }
        }

        var parts = new List<string>();

        var millionOrMore = false;

        const int billion = 1000000000;
        if (number / billion > 0)
        {
            millionOrMore = true;
            var isExactOrdinal = isOrdinal && number % billion == 0;
            parts.Add(Part("{0} milliard" + (isExactOrdinal ? "" : "er"), (isExactOrdinal ? "" : "en ") + "milliard", number / billion, !isExactOrdinal));
            number %= billion;
        }

        const int million = 1000000;
        if (number / million > 0)
        {
            millionOrMore = true;
            var isExactOrdinal = isOrdinal && number % million == 0;
            parts.Add(Part("{0} million" + (isExactOrdinal ? "" : "er"), (isExactOrdinal ? "" : "en ") + "million", number / million, !isExactOrdinal));
            number %= million;
        }

        var thousand = false;
        if (number / 1000 > 0)
        {
            thousand = true;
            parts.Add(Part("{0}tusen", number % 1000 < 100 ? "tusen" : "ettusen", number / 1000));
            number %= 1000;
        }

        var hundred = false;
        if (number / 100 > 0)
        {
            hundred = true;
            parts.Add(Part("{0}hundre", thousand || millionOrMore ? "ethundre" : "hundre", number / 100));
            number %= 100;
        }

        if (number > 0)
        {
            if (parts.Count != 0)
            {
                if (millionOrMore && !hundred && !thousand)
                {
                    parts.Add("og ");
                }
                else
                {
                    parts.Add("og");
                }
            }

            if (number < 20)
            {
                parts.Add(GetUnitValue(number, isOrdinal));
            }
            else
            {
                var lastPart = TensMap[number / 10];
                if (number % 10 > 0)
                {
                    lastPart += $"{GetUnitValue(number % 10, isOrdinal)}";
                }
                else if (isOrdinal)
                {
                    lastPart = lastPart.TrimEnd('e') + "ende";
                }

                parts.Add(lastPart);
            }
        }
        else if (isOrdinal)
        {
            parts[^1] += (number == 0 ? "" : "en") + (millionOrMore ? "te" : "de");
        }

        var toWords = string
            .Concat(parts)
            .Trim();

        return toWords;
    }

    /// <summary>
    /// Gets the unit value in words for a given number.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="isOrdinal">Indicates whether the conversion is for an ordinal number.</param>
    /// <returns>The word representation of the unit value.</returns>
    static string GetUnitValue(int number, bool isOrdinal)
    {
        if (isOrdinal)
        {
            if (ExceptionNumbersToWords(number, out var exceptionString))
            {
                return exceptionString;
            }

            if (number < 13)
            {
                return UnitsMap[number]
                    .TrimEnd('e') + "ende";
            }

            return UnitsMap[number] + "de";
        }

        return UnitsMap[number];
    }

    /// <summary>
    /// Checks if a number has an exception in the ordinal conversion.
    /// </summary>
    /// <param name="number">The number to check.</param>
    /// <param name="words">The word representation if it exists.</param>
    /// <returns>True if the number has an exception; otherwise, false.</returns>
    static bool ExceptionNumbersToWords(int number, [NotNullWhen(true)] out string? words) =>
        OrdinalExceptions.TryGetValue(number, out words);

    /// <summary>
    /// Formats a part of the number in words based on its value.
    /// </summary>
    /// <param name="pluralFormat">The format string for plural representation.</param>
    /// <param name="singular">The singular word representation.</param>
    /// <param name="number">The number to format.</param>
    /// <param name="postfixSpace">Indicates whether to add a space after the word.</param>
    /// <returns>The formatted word representation.</returns>
    string Part(string pluralFormat, string singular, int number, bool postfixSpace = false)
    {
        var postfix = postfixSpace ? " " : "";
        if (number == 1)
        {
            return singular + postfix;
        }

        return string.Format(pluralFormat, Convert(number)) + postfix;
    }
}