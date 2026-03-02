namespace Humanizer;

/// <summary>
/// Converts numbers to their Luxembourgish word representation.
/// </summary>
class LuxembourgishNumberToWordsConverter : GenderedNumberToWordsConverter
{
    /// <summary>
    /// The mapping of units in Luxembourgish.
    /// </summary>
    static readonly string[] UnitsMap = ["null", "een", "zwee", "dräi", "véier", "fënnef", "sechs", "siwen", "aacht", "néng", "zéng", "eelef", "zwielef", "dräizéng", "véierzéng", "fofzéng", "siechzéng", "siwwenzéng", "uechtzéng", "nonzéng"];
    
    /// <summary>
    /// The mapping of tens in Luxembourgish.
    /// </summary>
    static readonly string[] TensMap = ["null", "zéng", "zwanzeg", "drësseg", "véierzeg", "fofzeg", "sechzeg", "siwwenzeg", "achtzeg", "nonzeg"];
    
    /// <summary>
    /// The mapping of units in ordinal form in Luxembourgish.
    /// </summary>
    static readonly string[] UnitsOrdinal = [string.Empty, "éisch", "zwee", "drët", "véier", "fënnef", "sechs", "siwen", "aach", "néng", "zéng", "eelef", "zwielef", "dräizéng", "véierzéng", "fofzéng", "siechzéng", "siwwenzéng", "uechtzéng", "nonzéng"];
    
    /// <summary>
    /// The mapping of hundred ordinal forms in singular in Luxembourgish.
    /// </summary>
    static readonly string[] HundredOrdinalSingular = ["eenhonnert"];
    
    /// <summary>
    /// The mapping of hundred ordinal forms in plural in Luxembourgish.
    /// </summary>
    static readonly string[] HundredOrdinalPlural = ["{0}honnert"];
    
    /// <summary>
    /// The mapping of thousand ordinal forms in singular in Luxembourgish.
    /// </summary>
    static readonly string[] ThousandOrdinalSingular = ["eendausend"];
    
    /// <summary>
    /// The mapping of thousand ordinal forms in plural in Luxembourgish.
    /// </summary>
    static readonly string[] ThousandOrdinalPlural = ["{0}dausend"];
    
    /// <summary>
    /// The mapping of million ordinal forms in singular in Luxembourgish.
    /// </summary>
    static readonly string[] MillionOrdinalSingular = ["eemillioun", "engmillioun"];
    
    /// <summary>
    /// The mapping of million ordinal forms in plural in Luxembourgish.
    /// </summary>
    static readonly string[] MillionOrdinalPlural = ["{0}millioun", "{0}milliounen"];
    
    /// <summary>
    /// The mapping of billion ordinal forms in singular in Luxembourgish.
    /// </summary>
    static readonly string[] BillionOrdinalSingular = ["eemilliard", "engmilliard"];
    
    /// <summary>
    /// The mapping of billion ordinal forms in plural in Luxembourgish.
    /// </summary>
    static readonly string[] BillionOrdinalPlural = ["{0}milliard", "{0}milliarden"];

    /// <summary>
    /// Converts a number to its word representation in Luxembourgish.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender to use.</param>
    /// <param name="addAnd">Whether to add "and" in the output.</param>
    /// <returns>The word representation of the number.</returns>
    public override string Convert(long number, GrammaticalGender gender, bool addAnd = true)
        => Convert(number, WordForm.Normal, gender, addAnd);

    /// <summary>
    /// Converts a number to its word representation in Luxembourgish with specified word form.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="wordForm">The word form to use.</param>
    /// <param name="gender">The grammatical gender to use.</param>
    /// <param name="addAnd">Whether to add "and" in the output.</param>
    /// <returns>The word representation of the number.</returns>
    public override string Convert(long number, WordForm wordForm, GrammaticalGender gender, bool addAnd = true)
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

        CollectParts(parts, ref number, 1000000000000000000, true, "{0} Trilliounen", "eng Trillioun");
        CollectParts(parts, ref number, 1000000000000000, true, "{0} Billiarden", "eng Billiard");
        CollectParts(parts, ref number, 1000000000000, true, "{0} Billiounen", "eng Billioun");
        CollectParts(parts, ref number, 1000000000, true, "{0} Milliarden", "eng Milliard");
        CollectParts(parts, ref number, 1000000, true, "{0} Milliounen", "eng Millioun");
        CollectParts(parts, ref number, 1000, false, "{0}dausend", "eendausend");
        CollectParts(parts, ref number, 100, false, "{0}honnert", "eenhonnert");

        if (number <= 0)
        {
            return string.Concat(parts);
        }

        if (number < 20)
        {
            switch (number)
            {
                case 1 when gender == GrammaticalGender.Feminine:
                    parts.Add("eng");
                    break;
                case 2 when gender == GrammaticalGender.Feminine:
                    parts.Add("zwou");
                    break;
                case 1 or 7:
                    parts.Add(wordForm is WordForm.Eifeler
                        ? LuxembourgishFormatter.ApplyEifelerRule(UnitsMap[number])
                        : UnitsMap[number]);
                    break;
                default:
                    parts.Add(UnitsMap[number]);
                    break;
            }
        }
        else
        {
            var units = number % 10;
            var tens = TensMap[number / 10];

            if (units > 0)
            {
                var andPart = LuxembourgishFormatter.CheckForAndApplyEifelerRule("an", tens);
                parts.Add($"{UnitsMap[units]}{andPart}");
            }

            parts.Add(tens);
        }

        return string.Concat(parts);
    }

    /// <summary>
    /// Converts a number to its ordinal word representation in Luxembourgish.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender to use.</param>
    /// <returns>The ordinal word representation of the number.</returns>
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
    /// Collects parts of the number in word form.
    /// </summary>
    /// <param name="parts">The list of parts to add to.</param>
    /// <param name="number">The number to process.</param>
    /// <param name="divisor">The divisor to use for the current part.</param>
    /// <param name="addSpaceBeforeNextPart">Whether to add a space before the next part.</param>
    /// <param name="pluralFormat">The format for plural representation.</param>
    /// <param name="singular">The singular representation.</param>
    private void CollectParts(List<string> parts, ref long number, long divisor, bool addSpaceBeforeNextPart, string pluralFormat, string singular)
    {
        if (number / divisor <= 0)
        {
            return;
        }

        parts.Add(Part(pluralFormat, singular, number / divisor, divisor));
        number %= divisor;
        if (addSpaceBeforeNextPart && number > 0)
        {
            parts.Add(" ");
        }
    }

    /// <summary>
    /// Collects parts of the number in ordinal form.
    /// </summary>
    /// <param name="parts">The list of parts to add to.</param>
    /// <param name="number">The number to process.</param>
    /// <param name="divisor">The divisor to use for the current part.</param>
    /// <param name="evaluateNoRest">Whether to evaluate if there is no remainder.</param>
    /// <param name="pluralFormats">The plural formats to use.</param>
    /// <param name="singulars">The singular forms to use.</param>
    private void CollectOrdinalParts(List<string> parts, ref int number, int divisor, bool evaluateNoRest, string[] pluralFormats, string[] singulars)
    {
        if (number / divisor <= 0)
        {
            return;
        }

        var noRest = evaluateNoRest ? NoRestIndex(number % divisor) : 0;
        parts.Add(Part(pluralFormats[noRest], singulars[noRest], number / divisor, divisor));
        number %= divisor;
    }

    /// <summary>
    /// Formats a part of the number based on its value.
    /// </summary>
    /// <param name="pluralFormat">The format for plural representation.</param>
    /// <param name="singular">The singular representation.</param>
    /// <param name="number">The number to format.</param>
    /// <param name="divisor">The divisor used for formatting.</param>
    /// <returns>The formatted part as a string.</returns>
    private string Part(string pluralFormat, string singular, long number, long divisor) =>
        number switch
        {
            1 => singular,
            2 when divisor >= 1000000 => string.Format(pluralFormat, Convert(number, GrammaticalGender.Feminine)),
            7 => GetPartWithEifelerRule(pluralFormat, number, GrammaticalGender.Masculine),
            _ => string.Format(pluralFormat, Convert(number))
        };

    /// <summary>
    /// Gets the index for no remainder.
    /// </summary>
    /// <param name="number">The number to evaluate.</param>
    /// <returns>The index for no remainder.</returns>
    private static int NoRestIndex(int number) =>
        number == 0 ? 0 : 1;

    /// <summary>
    /// Gets the ending for the specified grammatical gender.
    /// </summary>
    /// <param name="gender">The grammatical gender.</param>
    /// <returns>The ending as a string.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the gender is out of range.</exception>
    private static string GetEndingForGender(GrammaticalGender gender) =>
        gender switch
        {
            GrammaticalGender.Masculine => "ten",
            GrammaticalGender.Feminine => "t",
            GrammaticalGender.Neuter => "t",
            _ => throw new ArgumentOutOfRangeException(nameof(gender))
        };

    /// <summary>
    /// Gets a part of the number with Eifeler rule applied.
    /// </summary>
    /// <param name="pluralFormat">The format for plural representation.</param>
    /// <param name="number">The number to format.</param>
    /// <param name="gender">The grammatical gender to use.</param>
    /// <returns>The formatted part as a string.</returns>
    private string GetPartWithEifelerRule(string pluralFormat, long number, GrammaticalGender gender)
    {
        var nextWord = pluralFormat
            .AsSpan(3, pluralFormat.Length - 3)
            .TrimStart();
        var wordForm = LuxembourgishFormatter.DoesEifelerRuleApply(nextWord)
            ? WordForm.Eifeler
            : WordForm.Normal;
        return string.Format(pluralFormat, Convert(number, wordForm, gender));
    }
}