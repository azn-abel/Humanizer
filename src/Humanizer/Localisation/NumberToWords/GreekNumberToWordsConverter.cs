namespace Humanizer;

/// <summary>
/// Converts numbers to their Greek word representation.
/// </summary>
class GreekNumberToWordsConverter : GenderlessNumberToWordsConverter
{
    /// <summary>
    /// The mapping of unit numbers to their Greek word representation.
    /// </summary>
    static readonly string[] UnitMap = ["μηδέν", "ένα", "δύο", "τρία", "τέσσερα", "πέντε", "έξι", "επτά", "οκτώ", "εννέα", "δέκα", "έντεκα", "δώδεκα"];
    
    /// <summary>
    /// The mapping of unit numbers to their Greek word representation without diacritics.
    /// </summary>
    static readonly string[] UnitsMap = ["μηδέν", "ένα", "δύο", "τρείς", "τέσσερις", "πέντε", "έξι", "επτά", "οκτώ", "εννέα", "δέκα", "έντεκα", "δώδεκα"];
    
    /// <summary>
    /// The mapping of tens to their Greek word representation.
    /// </summary>
    static readonly string[] TensMap = ["", "δέκα", "είκοσι", "τριάντα", "σαράντα", "πενήντα", "εξήντα", "εβδομήντα", "ογδόντα", "ενενήντα"];
    
    /// <summary>
    /// The mapping of tens to their Greek word representation without diacritics.
    /// </summary>
    static readonly string[] TensNoDiacriticsMap = ["", "δεκα", "εικοσι", "τριαντα", "σαραντα", "πενηντα", "εξηντα", "εβδομηντα", "ογδοντα", "ενενηντα"];
    
    /// <summary>
    /// The mapping of hundreds to their Greek word representation.
    /// </summary>
    static readonly string[] HundredMap = ["", "εκατό", "διακόσια", "τριακόσια", "τετρακόσια", "πεντακόσια", "εξακόσια", "επτακόσια", "οκτακόσια", "εννιακόσια"];
    
    /// <summary>
    /// The mapping of hundreds to their Greek word representation in plural form.
    /// </summary>
    static readonly string[] HundredsMap = ["", "εκατόν", "διακόσιες", "τριακοσιες", "τετρακόσιες", "πεντακόσιες", "εξακόσιες", "επτακόσιες", "οκτακόσιες", "εννιακόσιες"];

    /// <summary>
    /// The mapping of ordinal numbers to their Greek word representation.
    /// </summary>
    static readonly FrozenDictionary<long, string> ΟrdinalMap = new Dictionary<long, string>
    {
        { 0, string.Empty },
        { 1, "πρώτος" },
        { 2, "δεύτερος" },
        { 3, "τρίτος" },
        { 4, "τέταρτος" },
        { 5, "πέμπτος" },
        { 6, "έκτος" },
        { 7, "έβδομος" },
        { 8, "όγδοος" },
        { 9, "ένατος" },
        { 10, "δέκατος" },
        { 20, "εικοστός" },
        { 30, "τριακοστός" },
        { 40, "τεσσαρακοστός" },
        { 50, "πεντηκοστός" },
        { 60, "εξηκοστός" },
        { 70, "εβδομηκοστός" },
        { 80, "ογδοηκοστός" },
        { 90, "ενενηκοστός" },
        { 100, "εκατοστός" },
        { 200, "διακοσιοστός" },
        { 300, "τριακοσιοστός" },
        { 400, "τετρακοσιστός" },
        { 500, "πεντακοσιοστός" },
        { 600, "εξακοσιοστός" },
        { 700, "εφτακοσιοστός" },
        { 800, "οχτακοσιοστός" },
        { 900, "εννιακοσιοστός" },
        { 1000, "χιλιοστός" }
    }.ToFrozenDictionary();

    /// <summary>
    /// Converts a number to its Greek word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <returns>The Greek word representation of the number.</returns>
    public override string Convert(long number) =>
        ConvertImpl(number, false);

    /// <summary>
    /// Converts a number to its ordinal Greek word representation.
    /// </summary>
    /// <param name="number">The number to convert to ordinal.</param>
    /// <returns>The Greek ordinal word representation of the number.</returns>
    public override string ConvertToOrdinal(int number)
    {
        if (number / 10 == 0)
        {
            return GetOneDigitOrdinal(number);
        }

        if (number / 10 > 0 && number / 10 < 10)
        {
            return GetTwoDigitOrdinal(number);
        }

        if (number / 100 > 0 && number / 100 < 10)
        {
            return GetThreeDigitOrdinal(number);
        }

        if (number / 1000 > 0 && number / 1000 < 10)
        {
            return GetFourDigitOrdinal(number);
        }

        return string.Empty;
    }

    /// <summary>
    /// Gets the ordinal representation for one-digit numbers.
    /// </summary>
    /// <param name="number">The one-digit number.</param>
    /// <returns>The Greek ordinal word representation of the number.</returns>
    static string GetOneDigitOrdinal(int number)
    {
        if (ΟrdinalMap.TryGetValue(number, out var output))
        {
            return output;
        }

        return string.Empty;
    }

    /// <summary>
    /// Gets the ordinal representation for two-digit numbers.
    /// </summary>
    /// <param name="number">The two-digit number.</param>
    /// <returns>The Greek ordinal word representation of the number.</returns>
    static string GetTwoDigitOrdinal(int number)
    {
        if (number == 11)
        {
            return "ενδέκατος";
        }

        if (number == 12)
        {
            return "δωδέκατος";
        }

        var decades = number / 10;

        if (!ΟrdinalMap.TryGetValue(decades * 10, out var decadesString))
        {
            return string.Empty;
        }

        if (number - decades * 10 > 0)
        {
            return decadesString + " " + GetOneDigitOrdinal(number - decades * 10);
        }

        return decadesString;
    }

    /// <summary>
    /// Gets the ordinal representation for three-digit numbers.
    /// </summary>
    /// <param name="number">The three-digit number.</param>
    /// <returns>The Greek ordinal word representation of the number.</returns>
    static string GetThreeDigitOrdinal(int number)
    {
        var hundreds = number / 100;

        if (!ΟrdinalMap.TryGetValue(hundreds * 100, out var hundredsString))
        {
            return string.Empty;
        }

        if (number - hundreds * 100 > 10)
        {
            return hundredsString + " " + GetTwoDigitOrdinal(number - hundreds * 100);
        }

        if (number - hundreds * 100 > 0)
        {
            return hundredsString + " " + GetOneDigitOrdinal(number - hundreds * 100);
        }

        return hundredsString;
    }

    /// <summary>
    /// Gets the ordinal representation for four-digit numbers.
    /// </summary>
    /// <param name="number">The four-digit number.</param>
    /// <returns>The Greek ordinal word representation of the number.</returns>
    static string GetFourDigitOrdinal(int number)
    {
        var thousands = number / 1000;

        if (!ΟrdinalMap.TryGetValue(thousands * 1000, out var thousandsString))
        {
            return string.Empty;
        }

        if (number - thousands * 1000 > 100)
        {
            return thousandsString + " " + GetThreeDigitOrdinal(number - thousands * 1000);
        }

        if (number - thousands * 1000 > 10)
        {
            return thousandsString + " " + GetTwoDigitOrdinal(number - thousands * 1000);
        }

        if (number - thousands * 1000 > 0)
        {
            return thousandsString + " " + GetOneDigitOrdinal(number - thousands * 1000);
        }

        return thousandsString;
    }

    /// <summary>
    /// Converts a number to its Greek word representation using the specified implementation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="returnPluralized">Indicates whether to return the pluralized form.</param>
    /// <returns>The Greek word representation of the number.</returns>
    string ConvertImpl(long number, bool returnPluralized)
    {
        if (number < 13)
        {
            return ConvertIntB13(number, returnPluralized);
        }

        if (number < 100)
        {
            return ConvertIntBH(number, returnPluralized);
        }

        if (number < 1000)
        {
            return ConvertIntBT(number, returnPluralized);
        }

        if (number < 1000000)
        {
            return ConvertIntBM(number);
        }

        if (number < 1000000000)
        {
            return ConvertIntBB(number);
        }

        if (number < 1000000000000)
        {
            return ConvertIntBTR(number);
        }

        return "";
    }

    /// <summary>
    /// Converts numbers less than 13 to their Greek word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="returnPluralized">Indicates whether to return the pluralized form.</param>
    /// <returns>The Greek word representation of the number.</returns>
    static string ConvertIntB13(long number, bool returnPluralized) =>
        returnPluralized ? UnitsMap[number] : UnitMap[number];

    /// <summary>
    /// Converts numbers in the range of 10 to 999 to their Greek word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="returnPluralized">Indicates whether to return the pluralized form.</param>
    /// <returns>The Greek word representation of the number.</returns>
    string ConvertIntBH(long number, bool returnPluralized)
    {
        var result = number / 10 == 1 ? TensNoDiacriticsMap[number / 10] : TensMap[number / 10];

        if (number % 10 != 0)
        {
            if (number / 10 != 1)
            {
                result += " ";
            }

            result += ConvertImpl(number % 10, returnPluralized)
                .ToLower();
        }

        return result;
    }

    /// <summary>
    /// Converts numbers in the range of 100 to 999 to their Greek word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="returnPluralized">Indicates whether to return the pluralized form.</param>
    /// <returns>The Greek word representation of the number.</returns>
    string ConvertIntBT(long number, bool returnPluralized)
    {
        string result;

        if (number / 100 == 1)
        {
            if (number % 100 == 0)
            {
                return HundredMap[number / 100];
            }

            result = HundredsMap[number / 100];
        }
        else
        {
            result = returnPluralized ? HundredsMap[number / 100] : HundredMap[number / 100];
        }

        if (number % 100 != 0)
        {
            result += $" {ConvertImpl(number % 100, returnPluralized).ToLower()}";
        }

        return result;
    }

    /// <summary>
    /// Converts numbers in the range of 1000 to 999999 to their Greek word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <returns>The Greek word representation of the number.</returns>
    string ConvertIntBM(long number)
    {
        if (number / 1000 == 1)
        {
            if (number % 1000 == 0)
            {
                return "χίλια";
            }

            return $"χίλια {ConvertImpl(number % 1000, false).ToLower()}";
        }

        var result = $"{ConvertImpl(number / 1000, true)} χιλιάδες";

        if (number % 1000 != 0)
        {
            result += $" {ConvertImpl(number % 1000, false).ToLower()}";
        }

        return result;
    }

    /// <summary>
    /// Converts numbers in the range of 1000000 to 999999999 to their Greek word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <returns>The Greek word representation of the number.</returns>
    string ConvertIntBB(long number)
    {
        if (number / 1000000 == 1)
        {
            if (number % 1000000 == 0)
            {
                return "ένα εκατομμύριο";
            }

            return $"ένα εκατομμύριο {ConvertImpl(number % 1000000, true).ToLower()}";
        }

        var result = $"{ConvertImpl(number / 1000000, false)} εκατομμύρια";

        if (number % 1000000 != 0)
        {
            result += $" {ConvertImpl(number % 1000000, false).ToLower()}";
        }

        return result;
    }

    /// <summary>
    /// Converts numbers in the range of 1000000000 to 999999999999 to their Greek word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <returns>The Greek word representation of the number.</returns>
    string ConvertIntBTR(long number)
    {
        if (number / 1000000000 == 1)
        {
            if (number % 1000000000 == 0)
            {
                return "ένα δισεκατομμύριο";
            }

            return $"ένα δισεκατομμύριο {ConvertImpl(number % 1000000000, true).ToLower()}";
        }

        var result = $"{ConvertImpl(number / 1000000000, false)} δισεκατομμύρια";

        if (number % 1000000000 != 0)
        {
            result += $" {ConvertImpl(number % 1000000000, false).ToLower()}";
        }

        return result;
    }
}