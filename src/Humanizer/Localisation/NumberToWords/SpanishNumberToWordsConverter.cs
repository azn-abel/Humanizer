namespace Humanizer;

/// <summary>
/// Converts numbers to their Spanish word representation, including support for gendered forms and ordinals.
/// </summary>
class SpanishNumberToWordsConverter : GenderedNumberToWordsConverter
{
    /// <summary>
    /// The root map for hundreds in Spanish.
    /// </summary>
    static readonly string[] HundredsRootMap =
    [
        "cero", "ciento", "doscient", "trescient", "cuatrocient", "quinient", "seiscient", "setecient",
        "ochocient", "novecient"
    ];

    /// <summary>
    /// The root map for hundredths in Spanish.
    /// </summary>
    static readonly string[] HundredthsRootMap =
    [
        "", "centésim", "ducentésim", "tricentésim", "cuadringentésim", "quingentésim", "sexcentésim",
        "septingentésim", "octingentésim", "noningentésim"
    ];

    /// <summary>
    /// The root map for ordinals in Spanish.
    /// </summary>
    static readonly string[] OrdinalsRootMap =
    [
        "", "primer", "segund", "tercer", "cuart", "quint", "sext",
        "séptim", "octav", "noven"
    ];

    /// <summary>
    /// The map for tens in Spanish.
    /// </summary>
    static readonly string[] TensMap =
    [
        "cero", "diez", "veinte", "treinta", "cuarenta", "cincuenta", "sesenta", "setenta", "ochenta", "noventa"
    ];

    /// <summary>
    /// The root map for tenths in Spanish.
    /// </summary>
    static readonly string[] TenthsRootMap =
    [
        "", "décim", "vigésim", "trigésim", "cuadragésim", "quincuagésim", "sexagésim", "septuagésim",
        "octogésim", "nonagésim"
    ];

    /// <summary>
    /// The root map for thousandths in Spanish.
    /// </summary>
    static readonly string[] ThousandthsRootMap =
    [
        "", "milésim", "dosmilésim", "tresmilésim", "cuatromilésim", "cincomilésim", "seismilésim",
        "sietemilésim", "ochomilésim", "nuevemilésim"
    ];

    /// <summary>
    /// The map for tuples in Spanish.
    /// </summary>
    static readonly string[] TupleMap =
    [
        "cero veces", "una vez", "doble", "triple", "cuádruple", "quíntuple", "séxtuple", "séptuple", "óctuple",
        "nonuplo", "décuplo", "undécuplo", "duodécuplo", "terciodécuplo"
    ];

    /// <summary>
    /// The map for units in Spanish.
    /// </summary>
    static readonly string[] UnitsMap =
    [
        "cero", "uno", "dos", "tres", "cuatro", "cinco", "seis", "siete", "ocho", "nueve", "diez", "once", "doce",
        "trece", "catorce", "quince", "dieciséis", "diecisiete", "dieciocho", "diecinueve", "veinte", "veintiuno",
        "veintidós", "veintitrés", "veinticuatro", "veinticinco", "veintiséis", "veintisiete", "veintiocho", "veintinueve"
    ];

    /// <summary>
    /// Converts a number to its Spanish word representation.
    /// </summary>
    /// <param name="input">The number to convert.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <param name="addAnd">Indicates whether to include "y" in the output.</param>
    /// <returns>The Spanish word representation of the number.</returns>
    public override string Convert(long input, GrammaticalGender gender, bool addAnd = true) =>
        Convert(input, WordForm.Normal, gender, addAnd);

    /// <summary>
    /// Converts a number to its Spanish word representation with specified word form and gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="wordForm">The form of the word to use (normal or abbreviation).</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <param name="addAnd">Indicates whether to include "y" in the output.</param>
    /// <returns>The Spanish word representation of the number.</returns>
    public override string Convert(long number, WordForm wordForm, GrammaticalGender gender, bool addAnd = true)
    {
        List<string> wordBuilder = [];

        if (number == 0)
        {
            return "cero";
        }

        if (number == long.MinValue)
        {
            return
                "menos nueve trillones doscientos veintitrés mil trescientos setenta y dos billones treinta y seis mil " +
                "ochocientos cincuenta y cuatro millones setecientos setenta y cinco mil ochocientos ocho";
        }

        if (number < 0)
        {
            return $"menos {Convert(-number)}";
        }

        wordBuilder.Add(ConvertGreaterThanMillion(number, out var remainder));
        wordBuilder.Add(ConvertThousands(remainder, out remainder, gender));
        wordBuilder.Add(ConvertHundreds(remainder, out remainder, gender));
        wordBuilder.Add(ConvertUnits(remainder, gender, wordForm));

        return BuildWord(wordBuilder);
    }

    /// <summary>
    /// Converts a number to its ordinal representation in Spanish.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The Spanish ordinal representation of the number.</returns>
    public override string ConvertToOrdinal(int number, GrammaticalGender gender) =>
        ConvertToOrdinal(number, gender, WordForm.Normal);

    /// <summary>
    /// Converts a number to its ordinal representation in Spanish with specified word form and gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <param name="wordForm">The form of the word to use (normal or abbreviation).</param>
    /// <returns>The Spanish ordinal representation of the number.</returns>
    public override string ConvertToOrdinal(int number, GrammaticalGender gender, WordForm wordForm)
    {
        List<string> wordBuilder = [];

        if (number is 0 or int.MinValue)
        {
            return "cero";
        }

        if (number < 0)
        {
            return ConvertToOrdinal(Math.Abs(number), gender);
        }

        if (IsRoundBillion(number))
        {
            return ConvertRoundBillionths(number, gender);
        }

        if (IsRoundMillion(number))
        {
            return ConvertToOrdinal(number / 1000, gender)
                .Replace("milésim", "millonésim");
        }

        wordBuilder.Add(ConvertTensAndHunderdsOfThousandths(number, out var remainder, gender));
        wordBuilder.Add(ConvertThousandths(remainder, out remainder, gender));
        wordBuilder.Add(ConvertHundredths(remainder, out remainder, gender));
        wordBuilder.Add(ConvertTenths(remainder, out remainder, gender));
        wordBuilder.Add(ConvertOrdinalUnits(remainder, gender, wordForm));

        return BuildWord(wordBuilder);
    }

    /// <summary>
    /// Converts a number to its tuple representation in Spanish.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <returns>The Spanish tuple representation of the number.</returns>
    public override string ConvertToTuple(int number)
    {
        number = Math.Abs(number);

        if (number < TupleMap.Length)
        {
            return TupleMap[number];
        }

        return Convert(number) + " veces";
    }

    /// <summary>
    /// Builds a word from the provided parts.
    /// </summary>
    /// <param name="wordParts">The parts of the word to combine.</param>
    /// <returns>The combined word.</returns>
    static string BuildWord(List<string> wordParts)
    {
        wordParts.RemoveAll(string.IsNullOrEmpty);
        return string.Join(" ", wordParts);
    }

    /// <summary>
    /// Converts hundreds of a number to its Spanish word representation.
    /// </summary>
    /// <param name="inputNumber">The input number to convert.</param>
    /// <param name="remainder">The remainder after converting hundreds.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The Spanish word representation of the hundreds.</returns>
    static string ConvertHundreds(in long inputNumber, out long remainder, GrammaticalGender gender)
    {
        var wordPart = string.Empty;
        remainder = inputNumber;

        if (inputNumber / 100 > 0)
        {
            wordPart = inputNumber == 100 ? "cien" : GetGenderedHundredsMap(gender)[(int)(inputNumber / 100)];

            remainder = inputNumber % 100;
        }

        return wordPart;
    }

    /// <summary>
    /// Converts hundredths of a number to its Spanish word representation.
    /// </summary>
    /// <param name="number">The input number to convert.</param>
    /// <param name="remainder">The remainder after converting hundredths.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The Spanish word representation of the hundredths.</returns>
    static string ConvertHundredths(in int number, out int remainder, GrammaticalGender gender) =>
        ConvertMappedOrdinalNumber(number, 100, HundredthsRootMap, out remainder, gender);

    /// <summary>
    /// Converts a mapped ordinal number to its Spanish word representation.
    /// </summary>
    /// <param name="number">The input number to convert.</param>
    /// <param name="divisor">The divisor to use for the conversion.</param>
    /// <param name="map">The map of words to use for conversion.</param>
    /// <param name="remainder">The remainder after conversion.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The Spanish word representation of the mapped ordinal number.</returns>
    static string ConvertMappedOrdinalNumber(
        in int number,
        in int divisor,
        string[] map,
        out int remainder,
        GrammaticalGender gender)
    {
        var wordPart = string.Empty;
        remainder = number;

        if (number / divisor > 0)
        {
            var genderedEnding = gender == GrammaticalGender.Feminine ? "a" : "o";
            wordPart = map[number / divisor] + genderedEnding;
            remainder = number % divisor;
        }

        return wordPart;
    }

    /// <summary>
    /// Converts the units of a number to its Spanish ordinal representation.
    /// </summary>
    /// <param name="number">The input number to convert.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <param name="wordForm">The form of the word to use (normal or abbreviation).</param>
    /// <returns>The Spanish word representation of the ordinal units.</returns>
    static string ConvertOrdinalUnits(in int number, GrammaticalGender gender, WordForm wordForm)
    {
        if (number is <= 0 or >= 10)
        {
            return string.Empty;
        }

        switch (gender)
        {
            case GrammaticalGender.Masculine:
            case GrammaticalGender.Neuter:
                if (HasOrdinalAbbreviation(number, wordForm))
                {
                    return OrdinalsRootMap[number];
                }

                return OrdinalsRootMap[number] + 'o';
            case GrammaticalGender.Feminine:
                return OrdinalsRootMap[number] + "a";
            default:
                throw new ArgumentOutOfRangeException(nameof(gender), gender, null);
        }
    }

    /// <summary>
    /// Converts tenths of a number to its Spanish word representation.
    /// </summary>
    /// <param name="number">The input number to convert.</param>
    /// <param name="remainder">The remainder after converting tenths.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The Spanish word representation of the tenths.</returns>
    static string ConvertTenths(in int number, out int remainder, GrammaticalGender gender) =>
        ConvertMappedOrdinalNumber(number, 10, TenthsRootMap, out remainder, gender);

    /// <summary>
    /// Converts thousandths of a number to its Spanish word representation.
    /// </summary>
    /// <param name="number">The input number to convert.</param>
    /// <param name="remainder">The remainder after converting thousandths.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The Spanish word representation of the thousandths.</returns>
    static string ConvertThousandths(in int number, out int remainder, GrammaticalGender gender) =>
        ConvertMappedOrdinalNumber(number, 1000, ThousandthsRootMap, out remainder, gender);

    /// <summary>
    /// Converts units of a number to its Spanish word representation.
    /// </summary>
    /// <param name="inputNumber">The input number to convert.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <param name="wordForm">The form of the word to use (normal or abbreviation).</param>
    /// <returns>The Spanish word representation of the units.</returns>
    static string ConvertUnits(long inputNumber, GrammaticalGender gender, WordForm wordForm = WordForm.Normal)
    {
        if (inputNumber <= 0)
        {
            return string.Empty;
        }

        UnitsMap[1] = GetGenderedOne(gender, wordForm);
        UnitsMap[21] = GetGenderedTwentyOne(gender, wordForm);

        if (inputNumber < 30)
        {
            return UnitsMap[inputNumber];
        }

        var wordPart = TensMap[inputNumber / 10];
        if (inputNumber % 10 <= 0)
        {
            return wordPart;
        }

        return wordPart + $" y {UnitsMap[inputNumber % 10]}";
    }

    /// <summary>
    /// Gets the gendered map for hundreds based on the specified grammatical gender.
    /// </summary>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>A list of gendered hundreds in Spanish.</returns>
    static List<string> GetGenderedHundredsMap(GrammaticalGender gender)
    {
        var genderedEnding = gender == GrammaticalGender.Feminine ? "as" : "os";
        var map = new List<string>();
        map.AddRange(HundredsRootMap.Take(2));

        for (var i = 2; i < HundredsRootMap.Length; i++)
        {
            map.Add(HundredsRootMap[i] + genderedEnding);
        }

        return map;
    }

    /// <summary>
    /// Gets the gendered representation of the number one based on the specified grammatical gender and word form.
    /// </summary>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <param name="wordForm">The form of the word to use (normal or abbreviation).</param>
    /// <returns>The gendered representation of one in Spanish.</returns>
    static string GetGenderedOne(GrammaticalGender gender, WordForm wordForm = WordForm.Normal)
    {
        return gender switch
        {
            GrammaticalGender.Masculine or GrammaticalGender.Neuter => wordForm == WordForm.Abbreviation ? "un" : "uno",
            GrammaticalGender.Feminine => "una",
            _ => throw new ArgumentOutOfRangeException(nameof(gender), gender, null),
        };
    }

    /// <summary>
    /// Gets the gendered representation of twenty-one based on the specified grammatical gender and word form.
    /// </summary>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <param name="wordForm">The form of the word to use (normal or abbreviation).</param>
    /// <returns>The gendered representation of twenty-one in Spanish.</returns>
    static string GetGenderedTwentyOne(GrammaticalGender gender, WordForm wordForm = WordForm.Normal)
    {
        return gender switch
        {
            GrammaticalGender.Masculine or GrammaticalGender.Neuter => wordForm == WordForm.Abbreviation ? "veintiún" : "veintiuno",
            GrammaticalGender.Feminine => "veintiuna",
            _ => throw new ArgumentOutOfRangeException(nameof(gender), gender, null),
        };
    }

    /// <summary>
    /// Determines if the number has an ordinal abbreviation based on the specified word form.
    /// </summary>
    /// <param name="number">The number to check.</param>
    /// <param name="wordForm">The form of the word to use (normal or abbreviation).</param>
    /// <returns>True if the number has an ordinal abbreviation; otherwise, false.</returns>
    static bool HasOrdinalAbbreviation(int number, WordForm wordForm) =>
        number is 1 or 3 && wordForm == WordForm.Abbreviation;

    /// <summary>
    /// Determines if the number is a round billion.
    /// </summary>
    /// <param name="number">The number to check.</param>
    /// <returns>True if the number is a round billion; otherwise, false.</returns>
    static bool IsRoundBillion(int number) =>
        number >= 1000_000_000 && number % 1_000_000 == 0;

    /// <summary>
    /// Determines if the number is a round million.
    /// </summary>
    /// <param name="number">The number to check.</param>
    /// <returns>True if the number is a round million; otherwise, false.</returns>
    static bool IsRoundMillion(int number) =>
        number >= 1000000 && number % 1000000 == 0;

    /// <summary>
    /// Pluralizes a word representing a quantity greater than a million.
    /// </summary>
    /// <param name="singularWord">The singular word to pluralize.</param>
    /// <returns>The pluralized form of the word.</returns>
    static string PluralizeGreaterThanMillion(string singularWord) =>
        singularWord.TrimEnd('ó', 'n') + "ones";

    /// <summary>
    /// A dictionary mapping Spanish words to their corresponding numeric values.
    /// </summary>
    static readonly KeyValuePair<string, long>[] NumbersAndWordsDict =
    [
        new("trillón", 1_000_000_000_000_000_000),
        new("billón", 1_000_000_000_000),
        new("millón", 1_000_000),
    ];

    /// <summary>
    /// Converts numbers greater than a million to their Spanish word representation.
    /// </summary>
    /// <param name="inputNumber">The input number to convert.</param>
    /// <param name="remainder">The remainder after conversion.</param>
    /// <returns>The Spanish word representation of the number greater than a million.</returns>
    string ConvertGreaterThanMillion(in long inputNumber, out long remainder)
    {
        List<string> wordBuilder = [];

        remainder = inputNumber;
        foreach (var numberAndWord in NumbersAndWordsDict)
        {
            if (remainder / numberAndWord.Value > 0)
            {
                if (remainder / numberAndWord.Value == 1)
                {
                    wordBuilder.Add($"un {numberAndWord.Key}");
                }
                else
                {
                    wordBuilder.Add(remainder / numberAndWord.Value % 10 == 1 ? $"{Convert(remainder / numberAndWord.Value, WordForm.Abbreviation, GrammaticalGender.Masculine)} {PluralizeGreaterThanMillion(numberAndWord.Key)}" : $"{Convert(remainder / numberAndWord.Value)} {PluralizeGreaterThanMillion(numberAndWord.Key)}");
                }

                remainder %= numberAndWord.Value;
            }
        }

        return BuildWord(wordBuilder);
    }

    /// <summary>
    /// Converts round billionths to their Spanish word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The Spanish word representation of the round billionths.</returns>
    string ConvertRoundBillionths(int number, GrammaticalGender gender)
    {
        var cardinalPart = Convert(number / 1_000_000, WordForm.Abbreviation, gender);
        var sep = number == 1_000_000_000 ? "" : " ";
        var ordinalPart = ConvertToOrdinal(1_000_000, gender);
        return cardinalPart + sep + ordinalPart;
    }

    /// <summary>
    /// Converts tens and hundreds of thousandths to their Spanish word representation.
    /// </summary>
    /// <param name="number">The input number to convert.</param>
    /// <param name="remainder">The remainder after conversion.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The Spanish word representation of the tens and hundreds of thousandths.</returns>
    string ConvertTensAndHunderdsOfThousandths(in int number, out int remainder, GrammaticalGender gender)
    {
        var wordPart = string.Empty;
        remainder = number;

        if (number / 10000 > 0)
        {
            wordPart = Convert(number / 1000 * 1000, gender);

            if (number < 30000 || IsRoundNumber(number))
            {
                if (number == 21000)
                {
                    wordPart = wordPart
                        .Replace("a", "")
                        .Replace("ú", "u");
                }

                wordPart = wordPart.Remove(wordPart.LastIndexOf(' '), 1);
            }

            wordPart += "ésim" + (gender == GrammaticalGender.Masculine ? "o" : "a");

            remainder = number % 1000;
        }

        return wordPart;

        static bool IsRoundNumber(int number) =>
            (number % 10000 == 0 && number < 100000)
            || (number % 100000 == 0 && number < 1000000)
            || (number % 1000000 == 0 && number < 10000000)
            || (number % 10000000 == 0 && number < 100000000)
            || (number % 100000000 == 0 && number < 1000000000)
            || (number % 1000000000 == 0 && number < int.MaxValue);
    }

    /// <summary>
    /// Converts thousands of a number to its Spanish word representation.
    /// </summary>
    /// <param name="inputNumber">The input number to convert.</param>
    /// <param name="remainder">The remainder after conversion.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The Spanish word representation of the thousands.</returns>
    string ConvertThousands(in long inputNumber, out long remainder, GrammaticalGender gender)
    {
        var wordPart = string.Empty;
        remainder = inputNumber;

        if (inputNumber / 1000 > 0)
        {
            if (inputNumber / 1000 == 1)
            {
                wordPart = "mil";
            }
            else
            {
                wordPart = gender == GrammaticalGender.Feminine ? $"{Convert(inputNumber / 1000, GrammaticalGender.Feminine)} mil" : $"{Convert(inputNumber / 1000, WordForm.Abbreviation, gender)} mil";
            }

            remainder = inputNumber % 1000;
        }

        return wordPart;
    }
}