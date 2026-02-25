namespace Humanizer;

/// <summary>
/// Converts numbers to their Lithuanian word representation.
/// </summary>
class LithuanianNumberToWordsConverter : GenderedNumberToWordsConverter
{
    /// <summary>
    /// Maps units to their Lithuanian word representation.
    /// </summary>
    static readonly string[] UnitsMap = ["nulis", "vienas", "du", "trys", "keturi", "penki", "šeši", "septyni", "aštuoni", "devyni", "dešimt", "vienuolika", "dvylika", "trylika", "keturiolika", "penkiolika", "šešiolika", "septyniolika", "aštuoniolika", "devyniolika"];
    
    /// <summary>
    /// Maps tens to their Lithuanian word representation.
    /// </summary>
    static readonly string[] TensMap = [string.Empty, "dešimt", "dvidešimt", "trisdešimt", "keturiasdešimt", "penkiasdešimt", "šešiasdešimt", "septyniasdešimt", "aštuoniasdešimt", "devyniasdešimt"];
    
    /// <summary>
    /// Maps hundreds to their Lithuanian word representation.
    /// </summary>
    static readonly string[] HundredsMap = [string.Empty, "šimtas", "du šimtai", "trys šimtai", "keturi šimtai", "penki šimtai", "šeši šimtai", "septyni šimtai", "aštuoni šimtai", "devyni šimtai"];

    /// <summary>
    /// Maps ordinal units to their Lithuanian word representation.
    /// </summary>
    static readonly string[] OrdinalUnitsMap = [string.Empty, "pirm", "antr", "treči", "ketvirt", "penkt", "šešt", "septint", "aštunt", "devint", "dešimt", "vienuolikt", "dvylikt", "trylikt", "keturiolikt", "penkiolikt", "šešiolikt", "septyniolikt", "aštuoniolikt", "devyniolikt", "dvidešimt"];
    
    /// <summary>
    /// Maps ordinal tens to their Lithuanian word representation.
    /// </summary>
    static readonly string[] OrdinalTensMap = [string.Empty, "dešimt", "dvidešimt", "trisdešimt", "keturiasdešimt", "penkiasdešimt", "šešiasdešimt", "septyniasdešimt", "aštuoniasdešimt", "devyniasdešimt"];
    
    /// <summary>
    /// Maps ordinal hundreds to their Lithuanian word representation.
    /// </summary>
    static readonly string[] OrdinalHundredsMap = [string.Empty, "šimt", "du šimt", "trys šimt", "keturi šimt", "penki šimt", "šeši šimt", "septyni šimt", "aštuoni šimt", "devyni šimt"];

    /// <summary>
    /// Converts a number to its Lithuanian word representation.
    /// </summary>
    /// <param name="input">The number to convert.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <param name="addAnd">Indicates whether to add "and" in the conversion.</param>
    /// <returns>The Lithuanian word representation of the number.</returns>
    /// <exception cref="NotSupportedException">Thrown when the gender is Neuter.</exception>
    public override string Convert(long input, GrammaticalGender gender, bool addAnd = true)
    {
        if (gender == GrammaticalGender.Neuter)
        {
            throw new NotSupportedException();
        }

        var parts = new List<string>();
        var number = input;

        HandleNegative(parts, ref number);
        CollectParts(parts, ref number, 1000000000000000000, GrammaticalGender.Masculine, "kvintilijonas", "kvintilijonai", "kvintilijonų");
        CollectParts(parts, ref number, 1000000000000000, GrammaticalGender.Masculine, "kvadrilijonas", "kvadrilijonai", "kvadrilijonų");
        CollectParts(parts, ref number, 1000000000000, GrammaticalGender.Masculine, "trilijonas", "trilijonai", "trilijonų");
        CollectParts(parts, ref number, 1000000000, GrammaticalGender.Masculine, "milijardas", "milijardai", "milijardų");
        CollectParts(parts, ref number, 1000000, GrammaticalGender.Masculine, "milijonas", "milijonai", "milijonų");
        CollectParts(parts, ref number, 1000, GrammaticalGender.Masculine, "tūkstantis", "tūkstančiai", "tūkstančių");
        CollectPartsUnderOneThousand(parts, number, gender);

        return string.Join(" ", parts);
    }

    /// <summary>
    /// Converts a number to its ordinal Lithuanian word representation.
    /// </summary>
    /// <param name="input">The number to convert.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <returns>The ordinal Lithuanian word representation of the number.</returns>
    /// <exception cref="NotSupportedException">Thrown when the gender is Neuter.</exception>
    public override string ConvertToOrdinal(int input, GrammaticalGender gender)
    {
        if (gender == GrammaticalGender.Neuter)
        {
            throw new NotSupportedException();
        }

        var parts = new List<string>();
        var number = (long)input;

        HandleNegative(parts, ref number);
        CollectOrdinalParts(parts, ref number, 1000000000, GrammaticalGender.Masculine, "milijard" + GetOrdinalEndingForGender(gender), "milijardas", "milijardai", "milijardų");
        CollectOrdinalParts(parts, ref number, 1000000, GrammaticalGender.Masculine, "milijon" + GetOrdinalEndingForGender(gender), "milijonas", "milijonai", "milijonų");
        CollectOrdinalParts(parts, ref number, 1000, GrammaticalGender.Masculine, "tūkstant" + GetOrdinalEndingForGender(gender), "tūkstantis", "tūkstančiai", "tūkstančių");
        CollectOrdinalPartsUnderOneThousand(parts, number, gender, true);

        return string.Join(" ", parts);
    }

    /// <summary>
    /// Handles negative numbers by adding "minus" to the parts.
    /// </summary>
    /// <param name="parts">The list of parts to add to.</param>
    /// <param name="number">The number to check and modify if negative.</param>
    static void HandleNegative(List<string> parts, ref long number)
    {
        if (number < 0)
        {
            parts.Add("minus");
            number = -number;
        }
    }

    /// <summary>
    /// Collects parts of the number based on the divisor and adds them to the parts list.
    /// </summary>
    /// <param name="parts">The list of parts to add to.</param>
    /// <param name="number">The number to process.</param>
    /// <param name="divisor">The divisor to use for the current part.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <param name="forms">The forms to choose from based on the result.</param>
    static void CollectParts(List<string> parts, ref long number, long divisor,
        GrammaticalGender gender, params string[] forms)
    {
        var result = number / divisor;
        if (result == 0)
        {
            return;
        }

        number %= divisor;

        if (result > 1)
        {
            CollectPartsUnderOneThousand(parts, result, gender);
        }

        parts.Add(ChooseForm(result, forms));
    }

    /// <summary>
    /// Collects ordinal parts of the number based on the divisor and adds them to the parts list.
    /// </summary>
    /// <param name="parts">The list of parts to add to.</param>
    /// <param name="number">The number to process.</param>
    /// <param name="divisor">The divisor to use for the current part.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <param name="ordinalForm">The ordinal form to use.</param>
    /// <param name="forms">The forms to choose from based on the result.</param>
    static void CollectOrdinalParts(List<string> parts, ref long number, long divisor,
        GrammaticalGender gender, string ordinalForm, params string[] forms)
    {
        var result = number / divisor;
        if (result == 0)
        {
            return;
        }

        number %= divisor;

        if (result > 1)
        {
            CollectOrdinalPartsUnderOneThousand(parts, result, gender);
        }

        parts.Add(ChooseCardinalOrOrdinalForm(result, ordinalForm, forms, useOrdinalForm: number == 0));
    }

    /// <summary>
    /// Collects parts of the number that are less than one thousand and adds them to the parts list.
    /// </summary>
    /// <param name="parts">The list of parts to add to.</param>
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

        if (number > 0 || parts.Count == 0)
        {
            parts.Add(GetCardinalNumberForGender(UnitsMap[number], gender));
        }
    }

    /// <summary>
    /// Collects ordinal parts of the number that are less than one thousand and adds them to the parts list.
    /// </summary>
    /// <param name="parts">The list of parts to add to.</param>
    /// <param name="number">The number to process.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <param name="lastNumber">Indicates if this is the last number being processed.</param>
    static void CollectOrdinalPartsUnderOneThousand(List<string> parts, long number,
        GrammaticalGender gender, bool lastNumber = false)
    {
        if (number >= 100)
        {
            var hundreds = number / 100;
            number %= 100;

            parts.Add(!lastNumber || number > 0
                ? HundredsMap[hundreds]
                : OrdinalHundredsMap[hundreds] + GetOrdinalEndingForGender(gender));
        }

        if (number >= 20)
        {
            var tens = number / 10;
            number %= 10;

            parts.Add(!lastNumber || number > 0
                ? TensMap[tens]
                : OrdinalTensMap[tens] + GetOrdinalEndingForGender(gender));
        }

        if (number > 0)
        {
            parts.Add(!lastNumber
                ? UnitsMap[number]
                : OrdinalUnitsMap[number] + GetOrdinalEndingForGender(gender));
        }
        else if (number == 0 && parts.Count == 0)
        {
            parts.Add(gender == GrammaticalGender.Masculine ? "nulinis" : "nulinė");
        }
    }

    /// <summary>
    /// Chooses the appropriate form based on the number.
    /// </summary>
    /// <param name="number">The number to determine the form for.</param>
    /// <param name="forms">The forms to choose from.</param>
    /// <returns>The chosen form.</returns>
    static string ChooseForm(long number, string[] forms) =>
        forms[GetFormIndex(number)];

    /// <summary>
    /// Chooses either a cardinal or ordinal form based on the number.
    /// </summary>
    /// <param name="number">The number to determine the form for.</param>
    /// <param name="ordinalForm">The ordinal form to use.</param>
    /// <param name="cardinalForms">The cardinal forms to choose from.</param>
    /// <param name="useOrdinalForm">Indicates whether to use the ordinal form.</param>
    /// <returns>The chosen form.</returns>
    static string ChooseCardinalOrOrdinalForm(long number, string ordinalForm, string[] cardinalForms,
        bool useOrdinalForm = false)
    {
        if (useOrdinalForm)
        {
            return ordinalForm;
        }

        return ChooseForm(number, cardinalForms);
    }

    /// <summary>
    /// Gets the index of the form based on the number.
    /// </summary>
    /// <param name="number">The number to determine the form index for.</param>
    /// <returns>The index of the form.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the number is out of range.</exception>
    static int GetFormIndex(long number)
    {
        var form = LithuanianNumberFormDetector.Detect(number);
        return form switch
        {
            LithuanianNumberForm.Singular => 0,
            LithuanianNumberForm.Plural => 1,
            LithuanianNumberForm.GenitivePlural => 2,
            _ => throw new ArgumentOutOfRangeException(nameof(number))
        };
    }

    /// <summary>
    /// Gets the cardinal number for the specified gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <returns>The cardinal number in the appropriate form.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the gender is out of range.</exception>
    static string GetCardinalNumberForGender(string number, GrammaticalGender gender)
    {
        if (gender == GrammaticalGender.Masculine)
        {
            return number;
        }

        if (gender == GrammaticalGender.Feminine)
        {
            if (number == "du")
            {
                return "dvi";
            }

            if (number.EndsWith("as"))
            {
                return number[..^1];
            }

            if (number.EndsWith('i'))
            {
                return number + "os";
            }

            return number;
        }

        throw new ArgumentOutOfRangeException(nameof(gender));
    }

    /// <summary>
    /// Gets the ordinal ending for the specified gender.
    /// </summary>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <returns>The ordinal ending in the appropriate form.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the gender is out of range.</exception>
    static string GetOrdinalEndingForGender(GrammaticalGender gender) =>
        gender switch
        {
            GrammaticalGender.Masculine => "as",
            GrammaticalGender.Feminine => "a",
            _ => throw new ArgumentOutOfRangeException(nameof(gender))
        };
}