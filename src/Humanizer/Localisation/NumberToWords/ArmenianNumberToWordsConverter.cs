namespace Humanizer;

/// <summary>
/// Converts numbers to their Armenian word representation.
/// </summary>
class ArmenianNumberToWordsConverter :
    GenderlessNumberToWordsConverter
{
    /// <summary>
    /// A mapping of unit numbers to their Armenian word representations.
    /// </summary>
    static readonly string[] UnitsMap = ["զրո", "մեկ", "երկու", "երեք", "չորս", "հինգ", "վեց", "յոթ", "ութ", "ինը", "տաս", "տասնմեկ", "տասներկու", "տասներեք", "տասնչորս", "տասնհինգ", "տասնվեց", "տասնյոթ", "տասնութ", "տասնինը"];
    
    /// <summary>
    /// A mapping of tens numbers to their Armenian word representations.
    /// </summary>
    static readonly string[] TensMap = ["զրո", "տաս", "քսան", "երեսուն", "քառասուն", "հիսուն", "վաթսուն", "յոթանասուն", "ութսուն", "իննսուն"];

    /// <summary>
    /// A dictionary of exceptions for ordinal number representations.
    /// </summary>
    static readonly FrozenDictionary<long, string> OrdinalExceptions = new Dictionary<long, string>
    {
        {
            0, "զրոյական"
        },
        {
            1, "առաջին"
        },
        {
            2, "երկրորդ"
        },
        {
            3, "երրորդ"
        },
        {
            4, "չորրորդ"
        }
    }.ToFrozenDictionary();

    /// <summary>
    /// Converts a number to its word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <returns>The word representation of the number.</returns>
    public override string Convert(long number) =>
        ConvertImpl(number, false);

    /// <summary>
    /// Converts a number to its ordinal word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <returns>The ordinal word representation of the number.</returns>
    public override string ConvertToOrdinal(int number)
    {
        if (ExceptionNumbersToWords(number, out var exceptionString))
        {
            return exceptionString;
        }

        return ConvertImpl(number, true);
    }

    /// <summary>
    /// Converts a number to its word representation, with an option for ordinal representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="isOrdinal">Indicates whether the conversion is for an ordinal number.</param>
    /// <returns>The word representation of the number.</returns>
    string ConvertImpl(long number, bool isOrdinal)
    {
        if (number == 0)
        {
            return GetUnitValue(0, isOrdinal);
        }

        if (number == long.MinValue)
        {
            return "մինուս ինը քվինտիլիոն " +
                   "երկու հարյուր քսաներեք կվադրիլիոն " +
                   "երեք հարյուր յոթանասուներկու տրիլիոն " +
                   "երեսունվեց միլիարդ " +
                   "ութ հարյուր հիսունչորս միլիոն " +
                   "յոթ հարյուր յոթանասունհինգ հազար " +
                   "ութ հարյուր ութ";
        }

        if (number < 0)
        {
            return $"մինուս {ConvertImpl(-number, isOrdinal)}";
        }

        var parts = new List<string>();

        if (number / 1000000000000000000 > 0)
        {
            parts.Add($"{Convert(number / 1000000000000000000)} քվինտիլիոն");
            number %= 1000000000000000000;
        }

        if (number / 1000000000000000 > 0)
        {
            parts.Add($"{Convert(number / 1000000000000000)} կվադրիլիոն");
            number %= 1000000000000000;
        }

        if (number / 1000000000000 > 0)
        {
            parts.Add($"{Convert(number / 1000000000000)} տրիլիոն");
            number %= 1000000000000;
        }

        if (number / 1000000000 > 0)
        {
            parts.Add($"{Convert(number / 1000000000)} միլիարդ");
            number %= 1000000000;
        }

        if (number / 1000000 > 0)
        {
            parts.Add($"{Convert(number / 1000000)} միլիոն");
            number %= 1000000;
        }

        if (number / 1000 > 0)
        {
            if (number / 1000 == 1)
            {
                parts.Add("հազար");
            }
            else
            {
                parts.Add($"{Convert(number / 1000)} հազար");
            }

            number %= 1000;
        }

        if (number / 100 > 0)
        {
            if (number / 100 == 1)
            {
                parts.Add("հարյուր");
            }
            else
            {
                parts.Add($"{Convert(number / 100)} հարյուր");
            }

            number %= 100;
        }

        if (number > 0)
        {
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
                    lastPart += "երորդ";
                }

                parts.Add(lastPart);
            }
        }
        else if (isOrdinal)
        {
            parts[^1] += "երորդ";
        }

        var toWords = string.Join(" ", parts);

        //if (isOrdinal)
        //{
        //    toWords = RemoveOnePrefix(toWords);
        //}

        return toWords;
    }

    /// <summary>
    /// Gets the unit value in words for a given number.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="isOrdinal">Indicates whether the conversion is for an ordinal number.</param>
    /// <returns>The word representation of the unit value.</returns>
    static string GetUnitValue(long number, bool isOrdinal)
    {
        if (isOrdinal)
        {
            return UnitsMap[number] + "երորդ";
        }

        return UnitsMap[number];
    }

    /// <summary>
    /// Checks if a number is an exception and retrieves its word representation if it is.
    /// </summary>
    /// <param name="number">The number to check.</param>
    /// <param name="words">The word representation of the number if it is an exception.</param>
    /// <returns>True if the number is an exception; otherwise, false.</returns>
    static bool ExceptionNumbersToWords(long number, [NotNullWhen(true)] out string? words) =>
        OrdinalExceptions.TryGetValue(number, out words);
}