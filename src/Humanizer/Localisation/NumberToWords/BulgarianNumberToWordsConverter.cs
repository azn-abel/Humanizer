namespace Humanizer;

/// <summary>
/// Converts numbers to their Bulgarian word representation.
/// </summary>
class BulgarianNumberToWordsConverter : GenderedNumberToWordsConverter
{
    static readonly string[] UnitsMap =
    [
        "нула", "едно", "две", "три", "четири", "пет", "шест", "седем", "осем", "девет", "десет", "единадесет",
        "дванадесет", "тринадесет", "четиринадесет", "петнадесет", "шестнадесет", "седемнадесет", "осемнадесет",
        "деветнадесет"
    ];

    static readonly string[] TensMap =
    [
        "нула", "десет", "двадесет", "тридесет", "четиридесет", "петдесет", "шестдесет", "седемдесет",
        "осемдесет", "деветдесет"
    ];

    static readonly string[] HundredsMap =
    [
        "нула", "сто", "двеста", "триста", "четиристотин", "петстотин", "шестстотин", "седемстотин",
        "осемстотин", "деветстотин"
    ];

    static readonly string[] HundredsOrdinalMap =
    [
        string.Empty, "стот", "двестот", "тристот", "четиристот", "петстот", "шестстот", "седемстот", "осемстот",
        "деветстот"
    ];

    static readonly string[] UnitsOrdinal =
    [
        string.Empty, "първ", "втор", "трет", "четвърт", "пет", "шест", "седм", "осм", "девeт", "десeт",
        "единадесет", "дванадесет", "тринадесет", "четиринадесет", "петнадесет", "шестнадесет", "седемнадесет",
        "осемнадесет", "деветнадесет"
    ];

    /// <summary>
    /// Converts a number to its word representation in Bulgarian.
    /// </summary>
    /// <param name="input">The number to convert.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <param name="addAnd">Indicates whether to add "и" (and) in the output.</param>
    /// <returns>The word representation of the number.</returns>
    public override string Convert(long input, GrammaticalGender gender, bool addAnd = true) =>
        InnerConvert(input, gender, false);

    /// <summary>
    /// Converts a number to its ordinal word representation in Bulgarian.
    /// </summary>
    /// <param name="input">The number to convert.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The ordinal word representation of the number.</returns>
    public override string ConvertToOrdinal(int input, GrammaticalGender gender) =>
        InnerConvert(input, gender, true);

    /// <summary>
    /// Inner method to convert a number to its word representation.
    /// </summary>
    /// <param name="input">The number to convert.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <param name="isOrdinal">Indicates whether the conversion is for an ordinal number.</param>
    /// <returns>The word representation of the number.</returns>
    static string InnerConvert(long input, GrammaticalGender gender, bool isOrdinal)
    {
        if (input == 0)
        {
            return isOrdinal ? OrdinalZero(gender) : "нула";
        }

        var parts = new List<string>();
        if (input < 0)
        {
            parts.Add("минус");
            input = -input;
        }

        CollectParts(parts, ref input, isOrdinal, 1_000_000_000_000_000_000, GrammaticalGender.Masculine, "квинтилион", "квадрилиона", ToOrdinalOverAHundred("квинтилион", gender));
        CollectParts(parts, ref input, isOrdinal, 1_000_000_000_000_000, GrammaticalGender.Masculine, "квадрилион", "квадрилиона", ToOrdinalOverAHundred("квадрилион", gender));
        CollectParts(parts, ref input, isOrdinal, 1_000_000_000_000, GrammaticalGender.Masculine, "трилион", "трилиона", ToOrdinalOverAHundred("трилион", gender));
        CollectParts(parts, ref input, isOrdinal, 1_000_000_000, GrammaticalGender.Masculine, "милиард", "милиарда", ToOrdinalOverAHundred("милиард", gender));
        CollectParts(parts, ref input, isOrdinal, 1_000_000, GrammaticalGender.Masculine, "милион", "милиона", ToOrdinalOverAHundred("милион", gender));
        CollectParts(parts, ref input, isOrdinal, 1_000, GrammaticalGender.Feminine, "хиляда", "хиляди", ToOrdinalOverAHundred("хиляд", gender));
        CollectPartsUnderOneThousand(parts, ref input, isOrdinal, gender);

        return string.Join(" ", parts);
    }

    /// <summary>
    /// Collects parts of the number in words based on the specified divisor.
    /// </summary>
    /// <param name="parts">The list of parts to which the words will be added.</param>
    /// <param name="number">The number to convert.</param>
    /// <param name="isOrdinal">Indicates whether the conversion is for an ordinal number.</param>
    /// <param name="divisor">The divisor to use for the conversion.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <param name="singular">The singular form of the word.</param>
    /// <param name="plural">The plural form of the word.</param>
    /// <param name="ordinal">The ordinal form of the word.</param>
    static void CollectParts(List<string> parts, ref long number, bool isOrdinal, long divisor, GrammaticalGender gender, string singular, string plural, string ordinal)
    {
        if (number < divisor)
        {
            return;
        }

        var result = number / divisor;

        if (parts.Count > 0)
        {
            parts.Add("и");
        }

        CollectPartsUnderOneThousand(parts, ref result, false, gender);

        number %= divisor;
        if (number == 0 && isOrdinal)
        {
            parts.Add(ordinal);
        }
        else
        {
            parts.Add(result == 1 ? singular : plural);
        }
    }

    /// <summary>
    /// Collects parts of the number in words for values under one thousand.
    /// </summary>
    /// <param name="parts">The list of parts to which the words will be added.</param>
    /// <param name="number">The number to convert.</param>
    /// <param name="isOrdinal">Indicates whether the conversion is for an ordinal number.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    static void CollectPartsUnderOneThousand(List<string> parts, ref long number, bool isOrdinal, GrammaticalGender gender)
    {
        if (number == 0)
        {
            return;
        }

        if (number >= 100)
        {
            var hundreds = number / 100;
            number %= 100;
            if (number == 0 && isOrdinal)
            {
                parts.Add(ToOrdinalOverAHundred(HundredsOrdinalMap[hundreds], gender));
            }
            else
            {
                parts.Add(HundredsMap[hundreds]);
            }
        }

        if (number >= 20)
        {
            var tens = number / 10;
            number %= 10;
            if (number == 0 && isOrdinal)
            {
                parts.Add(ToOrdinalUnitsAndTens(TensMap[tens], gender));
            }
            else
            {
                parts.Add(TensMap[tens]);
            }
        }

        if (number > 0)
        {
            if (isOrdinal)
            {
                parts.Add(ToOrdinalUnitsAndTens(UnitsOrdinal[number], gender));
            }
            else
            {
                parts.Add(GetUnit(number, gender));
            }
        }

        if (parts.Count > 1)
        {
            parts.Insert(parts.Count - 1, "и");
        }
    }

    /// <summary>
    /// Gets the unit word for a given number and gender.
    /// </summary>
    /// <param name="number">The number to get the unit for.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The unit word representation of the number.</returns>
    static string GetUnit(long number, GrammaticalGender gender) =>
        (number, gender) switch
        {
            (1, GrammaticalGender.Masculine) => "един",
            (1, GrammaticalGender.Feminine) => "една",
            (2, GrammaticalGender.Masculine) => "два",
            _ => UnitsMap[number],
        };

    /// <summary>
    /// Gets the ordinal representation of zero based on the grammatical gender.
    /// </summary>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The ordinal word representation of zero.</returns>
    static string OrdinalZero(GrammaticalGender gender) =>
        gender switch
        {
            GrammaticalGender.Masculine => "нулев",
            GrammaticalGender.Feminine => "нулева",
            GrammaticalGender.Neuter => "нулево",
            _ => throw new ArgumentOutOfRangeException(nameof(gender), gender, null)
        };

    /// <summary>
    /// Converts a word to its ordinal form based on the grammatical gender.
    /// </summary>
    /// <param name="word">The word to convert.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The ordinal form of the word.</returns>
    static string ToOrdinalOverAHundred(string word, GrammaticalGender gender) =>
        gender switch
        {
            GrammaticalGender.Masculine => $"{word}ен",
            GrammaticalGender.Feminine => $"{word}на",
            GrammaticalGender.Neuter => $"{word}но",
            _ => throw new ArgumentOutOfRangeException(nameof(gender))
        };

    /// <summary>
    /// Converts a word to its ordinal form for units and tens based on the grammatical gender.
    /// </summary>
    /// <param name="word">The word to convert.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The ordinal form of the word for units and tens.</returns>
    static string ToOrdinalUnitsAndTens(string word, GrammaticalGender gender) =>
        gender switch
        {
            GrammaticalGender.Masculine => $"{word}и",
            GrammaticalGender.Feminine => $"{word}а",
            GrammaticalGender.Neuter => $"{word}о",
            _ => throw new ArgumentOutOfRangeException(nameof(gender))
        };
}