namespace Humanizer;

/// <summary>
/// Converts numbers to their Ukrainian word representation.
/// </summary>
class UkrainianNumberToWordsConverter : GenderedNumberToWordsConverter
{
    /// <summary>
    /// A mapping of hundreds in Ukrainian.
    /// </summary>
    static readonly string[] HundredsMap = ["нуль", "сто", "двісті", "триста", "чотириста", "п'ятсот", "шістсот", "сімсот", "вісімсот", "дев'ятсот"];
    
    /// <summary>
    /// A mapping of tens in Ukrainian.
    /// </summary>
    static readonly string[] TensMap = ["нуль", "десять", "двадцять", "тридцять", "сорок", "п'ятдесят", "шістдесят", "сімдесят", "вісімдесят", "дев'яносто"];
    
    /// <summary>
    /// A mapping of units in Ukrainian.
    /// </summary>
    static readonly string[] UnitsMap = ["нуль", "один", "два", "три", "чотири", "п'ять", "шість", "сім", "вісім", "дев'ять", "десять", "одинадцять", "дванадцять", "тринадцять", "чотирнадцять", "п'ятнадцять", "шістнадцять", "сімнадцять", "вісімнадцять", "дев'ятнадцять"];
    
    /// <summary>
    /// A mapping of units ordinal prefixes in Ukrainian.
    /// </summary>
    static readonly string[] UnitsOrdinalPrefixes = [string.Empty, string.Empty, "двох", "трьох", "чотирьох", "п'яти", "шести", "семи", "восьми", "дев'яти", "десяти", "одинадцяті", "дванадцяті", "тринадцяті", "чотирнадцяті", "п'ятнадцяті", "шістнадцяті", "сімнадцяті", "вісімнадцяті", "дев'ятнадцяті", "двадцяти"];
    
    /// <summary>
    /// A mapping of tens ordinal prefixes in Ukrainian.
    /// </summary>
    static readonly string[] TensOrdinalPrefixes = [string.Empty, "десяти", "двадцяти", "тридцяти", "сорока", "п'ятдесяти", "шістдесяти", "сімдесяти", "вісімдесяти", "дев'яносто"];
    
    /// <summary>
    /// A mapping of tens ordinal in Ukrainian.
    /// </summary>
    static readonly string[] TensOrdinal = [string.Empty, "десят", "двадцят", "тридцят", "сороков", "п'ятдесят", "шістдесят", "сімдесят", "вісімдесят", "дев'яност"];
    
    /// <summary>
    /// A mapping of units ordinal in Ukrainian.
    /// </summary>
    static readonly string[] UnitsOrdinal = ["нульов", "перш", "друг", "трет", "четверт", "п'ят", "шост", "сьом", "восьм", "дев'ят", "десят", "одинадцят", "дванадцят", "тринадцят", "чотирнадцят", "п'ятнадцят", "шістнадцят", "сімнадцят", "вісімнадцят", "дев'ятнадцят"];

    /// <summary>
    /// Converts a number to its word representation in Ukrainian.
    /// </summary>
    /// <param name="input">The number to convert.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <param name="addAnd">Indicates whether to add "and" in the output.</param>
    /// <returns>The word representation of the number.</returns>
    public override string Convert(long input, GrammaticalGender gender, bool addAnd = true)
    {
        if (input == 0)
        {
            return "нуль";
        }

        var parts = new List<string>();

        if (input < 0)
        {
            parts.Add("мінус");
        }

        CollectParts(parts, ref input, 1000000000000000000, GrammaticalGender.Masculine, "квінтильйон", "квінтильйона", "квінтильйонів");
        CollectParts(parts, ref input, 1000000000000000, GrammaticalGender.Masculine, "квадрильйон", "квадрильйона", "квадрильйонів");
        CollectParts(parts, ref input, 1000000000000, GrammaticalGender.Masculine, "трильйон", "трильйона", "трильйонів");
        CollectParts(parts, ref input, 1000000000, GrammaticalGender.Masculine, "мільярд", "мільярда", "мільярдів");
        CollectParts(parts, ref input, 1000000, GrammaticalGender.Masculine, "мільйон", "мільйона", "мільйонів");
        CollectParts(parts, ref input, 1000, GrammaticalGender.Feminine, "тисяча", "тисячі", "тисяч");

        if (input != 0)
        {
            CollectPartsUnderOneThousand(parts, Math.Abs(input), gender);
        }

        return string.Join(" ", parts);
    }

    /// <summary>
    /// Converts a number to its ordinal word representation in Ukrainian.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <returns>The ordinal word representation of the number.</returns>
    public override string ConvertToOrdinal(int number, GrammaticalGender gender)
    {
        if (number == 0)
        {
            return "нульов" + GetEndingForGender(gender, number);
        }

        var parts = new List<string>();

        if (number < 0)
        {
            parts.Add("мінус");
            number = -number;
        }

        CollectOrdinalParts(parts, ref number, 1000000000, GrammaticalGender.Masculine, "мільярдн" + GetEndingForGender(gender, number), "мільярд", "мільярда", "мільярдів");
        CollectOrdinalParts(parts, ref number, 1000000, GrammaticalGender.Masculine, "мільйонн" + GetEndingForGender(gender, number), "мільйон", "мільйона", "мільйонів");
        CollectOrdinalParts(parts, ref number, 1000, GrammaticalGender.Feminine, "тисячн" + GetEndingForGender(gender, number), "тисяча", "тисячі", "тисяч");

        if (number >= 100)
        {
            var ending = GetEndingForGender(gender, number);
            var hundreds = number / 100;
            number %= 100;
            if (number == 0)
            {
                parts.Add(UnitsOrdinalPrefixes[hundreds] + "сот" + ending);
            }
            else
            {
                parts.Add(HundredsMap[hundreds]);
            }
        }

        if (number >= 20)
        {
            var ending = GetEndingForGender(gender, number);
            var tens = number / 10;
            number %= 10;
            if (number == 0)
            {
                parts.Add(TensOrdinal[tens] + ending);
            }
            else
            {
                parts.Add(TensMap[tens]);
            }
        }

        if (number > 0)
        {
            parts.Add(UnitsOrdinal[number] + GetEndingForGender(gender, number));
        }

        return string.Join(" ", parts);
    }

    /// <summary>
    /// Collects parts of a number under one thousand.
    /// </summary>
    /// <param name="parts">The list to collect parts into.</param>
    /// <param name="number">The number to process.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    static void CollectPartsUnderOneThousand(List<string> parts, long number, GrammaticalGender gender)
    {
        if (number >= 100)
        {
            var hundreds = number / 100;
            number %= 100;
            parts.Add(HundredsMap[hundreds]);
        }

        if (number >= 20)
        {
            var tens = number / 10;
            parts.Add(TensMap[tens]);
            number %= 10;
        }

        if (number > 0)
        {
            if (number == 1 && gender == GrammaticalGender.Feminine)
            {
                parts.Add("одна");
            }
            else if (number == 1 && gender == GrammaticalGender.Neuter)
            {
                parts.Add("одне");
            }
            else if (number == 2 && gender == GrammaticalGender.Feminine)
            {
                parts.Add("дві");
            }
            else if (number < 20)
            {
                parts.Add(UnitsMap[number]);
            }
        }
    }

    /// <summary>
    /// Gets the prefix for a number.
    /// </summary>
    /// <param name="number">The number to get the prefix for.</param>
    /// <returns>The prefix as a string.</returns>
    static string GetPrefix(int number)
    {
        var parts = new List<string>();

        if (number >= 100)
        {
            var hundreds = number / 100;
            number %= 100;
            if (hundreds != 1)
            {
                parts.Add(UnitsOrdinalPrefixes[hundreds] + "сот");
            }
            else
            {
                parts.Add("сто");
            }
        }

        if (number >= 20)
        {
            var tens = number / 10;
            number %= 10;
            parts.Add(TensOrdinalPrefixes[tens]);
        }

        if (number > 0)
        {
            parts.Add(number == 1 ? "одно" : UnitsOrdinalPrefixes[number]);
        }

        return string.Concat(parts);
    }

    /// <summary>
    /// Collects parts of a number based on a divisor.
    /// </summary>
    /// <param name="parts">The list to collect parts into.</param>
    /// <param name="number">The number to process.</param>
    /// <param name="divisor">The divisor to use for collection.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <param name="forms">The forms to choose from based on the grammatical number.</param>
    static void CollectParts(List<string> parts, ref long number, long divisor, GrammaticalGender gender, params string[] forms)
    {
        var result = Math.Abs(number / divisor);
        if (result == 0)
        {
            return;
        }

        CollectPartsUnderOneThousand(parts, result, gender);
        parts.Add(ChooseOneForGrammaticalNumber(result, forms));
        number = Math.Abs(number % divisor);
    }

    /// <summary>
    /// Collects ordinal parts of a number based on a divisor.
    /// </summary>
    /// <param name="parts">The list to collect parts into.</param>
    /// <param name="number">The number to process.</param>
    /// <param name="divisor">The divisor to use for collection.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <param name="prefixedForm">The prefixed form to use if the number is a round number.</param>
    /// <param name="forms">The forms to choose from based on the grammatical number.</param>
    static void CollectOrdinalParts(List<string> parts, ref int number, int divisor, GrammaticalGender gender, string prefixedForm, params string[] forms)
    {
        if (number < divisor)
        {
            return;
        }

        var result = number / divisor;
        number %= divisor;
        if (number == 0)
        {
            if (result == 1)
            {
                parts.Add(prefixedForm);
            }
            else
            {
                parts.Add(GetPrefix(result) + prefixedForm);
            }
        }
        else
        {
            CollectPartsUnderOneThousand(parts, result, gender);
            parts.Add(ChooseOneForGrammaticalNumber(result, forms));
        }
    }

    /// <summary>
    /// Gets the index for the grammatical number.
    /// </summary>
    /// <param name="number">The grammatical number to get the index for.</param>
    /// <returns>The index as an integer.</returns>
    static int GetIndex(RussianGrammaticalNumber number)
    {
        if (number == RussianGrammaticalNumber.Singular)
        {
            return 0;
        }

        if (number == RussianGrammaticalNumber.Paucal)
        {
            return 1;
        }

        return 2;
    }

    /// <summary>
    /// Chooses one form based on the grammatical number.
    /// </summary>
    /// <param name="number">The number to determine the form for.</param>
    /// <param name="forms">The forms to choose from.</param>
    /// <returns>The chosen form as a string.</returns>
    static string ChooseOneForGrammaticalNumber(long number, string[] forms) =>
        forms[GetIndex(RussianGrammaticalNumberDetector.Detect(number))];

    /// <summary>
    /// Gets the ending for a number based on gender.
    /// </summary>
    /// <param name="gender">The grammatical gender.</param>
    /// <param name="number">The number to determine the ending for.</param>
    /// <returns>The ending as a string.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the gender is out of range.</exception>
    static string GetEndingForGender(GrammaticalGender gender, int number)
    {
        switch (gender)
        {
            case GrammaticalGender.Masculine:
                if (number == 3)
                {
                    return "ій";
                }

                return "ий";
            case GrammaticalGender.Feminine:
                if (number == 3)
                {
                    return "я";
                }

                return "а";
            case GrammaticalGender.Neuter:
                if (number == 3)
                {
                    return "є";
                }

                return "е";
            default:
                throw new ArgumentOutOfRangeException(nameof(gender));
        }
    }
}