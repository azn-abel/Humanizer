namespace Humanizer;

/// <summary>
/// Abstract base class for converting numbers to words in German.
/// </summary>
abstract class GermanNumberToWordsConverterBase : GenderedNumberToWordsConverter
{
    /// <summary>
    /// Mapping of units in German.
    /// </summary>
    static readonly string[] UnitsMap = ["null", "ein", "zwei", "drei", "vier", "fünf", "sechs", "sieben", "acht", "neun", "zehn", "elf", "zwölf", "dreizehn", "vierzehn", "fünfzehn", "sechzehn", "siebzehn", "achtzehn", "neunzehn"];
    
    /// <summary>
    /// Mapping of tens in German.
    /// </summary>
    static readonly string[] TensMap = ["null", "zehn", "zwanzig", "dreißig", "vierzig", "fünfzig", "sechzig", "siebzig", "achtzig", "neunzig"];
    
    /// <summary>
    /// Mapping of ordinal units in German.
    /// </summary>
    static readonly string[] UnitsOrdinal = [string.Empty, "ers", "zwei", "drit", "vier", "fünf", "sechs", "sieb", "ach", "neun", "zehn", "elf", "zwölf", "dreizehn", "vierzehn", "fünfzehn", "sechzehn", "siebzehn", "achtzehn", "neunzehn"];
    
    /// <summary>
    /// Mapping of singular hundred ordinals in German.
    /// </summary>
    static readonly string[] HundredOrdinalSingular = ["einhundert"];
    
    /// <summary>
    /// Mapping of plural hundred ordinals in German.
    /// </summary>
    static readonly string[] HundredOrdinalPlural = ["{0}hundert"];
    
    /// <summary>
    /// Mapping of singular thousand ordinals in German.
    /// </summary>
    static readonly string[] ThousandOrdinalSingular = ["eintausend"];
    
    /// <summary>
    /// Mapping of plural thousand ordinals in German.
    /// </summary>
    static readonly string[] ThousandOrdinalPlural = ["{0}tausend"];
    
    /// <summary>
    /// Mapping of singular million ordinals in German.
    /// </summary>
    static readonly string[] MillionOrdinalSingular = ["einmillion", "einemillion"];
    
    /// <summary>
    /// Mapping of plural million ordinals in German.
    /// </summary>
    static readonly string[] MillionOrdinalPlural = ["{0}million", "{0}millionen"];
    
    /// <summary>
    /// Mapping of singular billion ordinals in German.
    /// </summary>
    static readonly string[] BillionOrdinalSingular = ["einmilliard", "einemilliarde"];
    
    /// <summary>
    /// Mapping of plural billion ordinals in German.
    /// </summary>
    static readonly string[] BillionOrdinalPlural = ["{0}milliard", "{0}milliarden"];

    /// <summary>
    /// Converts a number to its German word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <param name="addAnd">Indicates whether to add "und" for numbers less than twenty.</param>
    /// <returns>The German word representation of the number.</returns>
    public override string Convert(long number, GrammaticalGender gender, bool addAnd = true)
    {
        if (number == 0)
        {
            return UnitsMap[number];
        }

        var parts = new List<string>();
        if (number < 0)
        {
            parts.Add("minus ");
            number = -number;
        }

        CollectParts(parts, ref number, 1000000000000000000, true, "{0} Trillionen", "eine Trillion");
        CollectParts(parts, ref number, 1000000000000000, true, "{0} Billiarden", "eine Billiarde");
        CollectParts(parts, ref number, 1000000000000, true, "{0} Billionen", "eine Billion");
        CollectParts(parts, ref number, 1000000000, true, "{0} Milliarden", "eine Milliarde");
        CollectParts(parts, ref number, 1000000, true, "{0} Millionen", "eine Million");
        CollectParts(parts, ref number, 1000, false, "{0}tausend", "eintausend");
        CollectParts(parts, ref number, 100, false, "{0}hundert", "einhundert");

        if (number > 0)
        {
            if (number < 20)
            {
                if (number == 1 && gender == GrammaticalGender.Feminine)
                {
                    parts.Add("eine");
                }
                else if (number == 1)
                {
                    parts.Add($"{UnitsMap[number]}s");
                }
                else
                {
                    parts.Add(UnitsMap[number]);
                }
            }
            else
            {
                var units = number % 10;
                if (units > 0)
                {
                    parts.Add($"{UnitsMap[units]}und");
                }

                parts.Add(GetTens(number / 10));
            }
        }

        return string.Concat(parts);
    }

    /// <summary>
    /// Converts a number to its ordinal representation in German.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <returns>The German ordinal representation of the number.</returns>
    public override string ConvertToOrdinal(int number, GrammaticalGender gender)
    {
        if (number == 0)
        {
            return UnitsMap[number] + GetEndingForGender(gender);
        }

        var parts = new List<string>();
        if (number < 0)
        {
            parts.Add("minus ");
            number = -number;
        }

        CollectOrdinalParts(parts, ref number, 1000000000, true, BillionOrdinalPlural, BillionOrdinalSingular);
        CollectOrdinalParts(parts, ref number, 1000000, true, MillionOrdinalPlural, MillionOrdinalSingular);
        CollectOrdinalParts(parts, ref number, 1000, false, ThousandOrdinalPlural, ThousandOrdinalSingular);
        CollectOrdinalParts(parts, ref number, 100, false, HundredOrdinalPlural, HundredOrdinalSingular);

        if (number > 0)
        {
            parts.Add(number < 20 ? UnitsOrdinal[number] : Convert(number));
        }

        if (number is 0 or >= 20)
        {
            parts.Add("s");
        }

        parts.Add(GetEndingForGender(gender));

        return string.Concat(parts);
    }

    /// <summary>
    /// Collects parts of the number in words.
    /// </summary>
    /// <param name="parts">The list of parts to add to.</param>
    /// <param name="number">The number to process.</param>
    /// <param name="divisor">The divisor to use for the current part.</param>
    /// <param name="addSpaceBeforeNextPart">Indicates whether to add a space before the next part.</param>
    /// <param name="pluralFormat">The format for plural representation.</param>
    /// <param name="singular">The singular representation.</param>
    void CollectParts(List<string> parts, ref long number, long divisor, bool addSpaceBeforeNextPart, string pluralFormat, string singular)
    {
        if (number / divisor > 0)
        {
            parts.Add(Part(pluralFormat, singular, number / divisor));
            number %= divisor;
            if (addSpaceBeforeNextPart && number > 0)
            {
                parts.Add(" ");
            }
        }
    }

    /// <summary>
    /// Collects ordinal parts of the number in words.
    /// </summary>
    /// <param name="parts">The list of parts to add to.</param>
    /// <param name="number">The number to process.</param>
    /// <param name="divisor">The divisor to use for the current part.</param>
    /// <param name="evaluateNoRest">Indicates whether to evaluate the remainder.</param>
    /// <param name="pluralFormats">The formats for plural representation.</param>
    /// <param name="singulars">The singular representations.</param>
    void CollectOrdinalParts(List<string> parts, ref int number, int divisor, bool evaluateNoRest, string[] pluralFormats, string[] singulars)
    {
        if (number / divisor > 0)
        {
            var noRest = evaluateNoRest ? NoRestIndex(number % divisor) : 0;
            parts.Add(Part(pluralFormats[noRest], singulars[noRest], number / divisor));
            number %= divisor;
        }
    }

    /// <summary>
    /// Gets the part of the number in words based on the format.
    /// </summary>
    /// <param name="pluralFormat">The format for plural representation.</param>
    /// <param name="singular">The singular representation.</param>
    /// <param name="number">The number to convert.</param>
    /// <returns>The part of the number in words.</returns>
    string Part(string pluralFormat, string singular, long number)
    {
        if (number == 1)
        {
            return singular;
        }

        return string.Format(pluralFormat, Convert(number));
    }

    /// <summary>
    /// Gets the index for no remainder.
    /// </summary>
    /// <param name="number">The number to evaluate.</param>
    /// <returns>The index for no remainder.</returns>
    static int NoRestIndex(int number) =>
        number == 0 ? 0 : 1;

    /// <summary>
    /// Gets the ending for the specified grammatical gender.
    /// </summary>
    /// <param name="gender">The grammatical gender.</param>
    /// <returns>The ending for the gender.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the gender is out of range.</exception>
    static string GetEndingForGender(GrammaticalGender gender) =>
        gender switch
        {
            GrammaticalGender.Masculine => "ter",
            GrammaticalGender.Feminine => "te",
            GrammaticalGender.Neuter => "tes",
            _ => throw new ArgumentOutOfRangeException(nameof(gender))
        };

    /// <summary>
    /// Gets the tens in words for the specified value.
    /// </summary>
    /// <param name="tens">The tens value to convert.</param>
    /// <returns>The German word representation of the tens.</returns>
    protected virtual string GetTens(long tens) =>
        TensMap[tens];
}