namespace Humanizer;

/// <summary>
/// Converts numbers to their Polish word representation.
/// </summary>
class PolishNumberToWordsConverter(CultureInfo culture) :
    GenderedNumberToWordsConverter
{
    /// <summary>
    /// Maps hundreds in Polish.
    /// </summary>
    static readonly string[] HundredsMap =
    [
        "zero", "sto", "dwieście", "trzysta", "czterysta", "pięćset", "sześćset", "siedemset", "osiemset", "dziewięćset"
    ];

    /// <summary>
    /// Maps tens in Polish.
    /// </summary>
    static readonly string[] TensMap =
    [
        "zero", "dziesięć", "dwadzieścia", "trzydzieści", "czterdzieści", "pięćdziesiąt", "sześćdziesiąt",
        "siedemdziesiąt", "osiemdziesiąt", "dziewięćdziesiąt"
    ];

    /// <summary>
    /// Maps units in Polish.
    /// </summary>
    static readonly string[] UnitsMap =
    [
        "zero", "jeden", "dwa", "trzy", "cztery", "pięć", "sześć", "siedem", "osiem", "dziewięć", "dziesięć",
        "jedenaście", "dwanaście", "trzynaście", "czternaście", "piętnaście", "szesnaście", "siedemnaście",
        "osiemnaście", "dziewiętnaście"
    ];

    /// <summary>
    /// Maps powers of thousand in Polish.
    /// </summary>
    static readonly string[][] PowersOfThousandMap =
    [
        ["tysiąc", "tysiące", "tysięcy"],
        ["milion", "miliony", "milionów"],
        ["miliard", "miliardy", "miliardów"],
        ["bilion", "biliony", "bilionów"],
        ["biliard", "biliardy", "biliardów"],
        ["trylion", "tryliony", "trylionów"]
    ];

    /// <summary>
    /// The maximum possible divisor for the conversion.
    /// </summary>
    const long MaxPossibleDivisor = 1_000_000_000_000_000_000;

    /// <summary>
    /// Converts a number to its word representation in Polish.
    /// </summary>
    /// <param name="input">The number to convert.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <param name="addAnd">Indicates whether to add "and" in the output.</param>
    /// <returns>The word representation of the number.</returns>
    public override string Convert(long input, GrammaticalGender gender, bool addAnd = true)
    {
        if (input == 0)
        {
            return "zero";
        }

        var parts = new List<string>();
        CollectParts(parts, input, gender);

        return string.Join(" ", parts);
    }

    /// <summary>
    /// Converts a number to its ordinal representation in Polish.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <returns>The ordinal representation of the number.</returns>
    public override string ConvertToOrdinal(int number, GrammaticalGender gender) =>
        number.ToString(culture);

    /// <summary>
    /// Collects parts of the number for conversion.
    /// </summary>
    /// <param name="parts">The list to collect parts into.</param>
    /// <param name="input">The number to convert.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    static void CollectParts(List<string> parts, long input, GrammaticalGender gender)
    {
        var inputSign = 1;
        if (input < 0)
        {
            parts.Add("minus");
            inputSign = -1;
        }

        var number = input;
        var divisor = MaxPossibleDivisor;
        var power = PowersOfThousandMap.Length - 1;
        while (divisor > 0)
        {
            var multiplier = (int)Math.Abs(number / divisor);
            if (divisor > 1)
            {
                if (multiplier > 1)
                {
                    CollectPartsUnderThousand(parts, multiplier, GrammaticalGender.Masculine);
                }

                if (multiplier > 0)
                {
                    parts.Add(GetPowerOfThousandNameForm(multiplier, power));
                }
            }
            else if (multiplier > 0)
            {
                if (multiplier == 1 && Math.Abs(input) != 1)
                {
                    gender = GrammaticalGender.Masculine;
                }

                CollectPartsUnderThousand(parts, multiplier, gender);
            }

            number -= multiplier * divisor * inputSign;
            divisor /= 1000;
            power--;
        }
    }

    /// <summary>
    /// Collects parts of a number under one thousand for conversion.
    /// </summary>
    /// <param name="parts">The list to collect parts into.</param>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    static void CollectPartsUnderThousand(List<string> parts, int number, GrammaticalGender gender)
    {
        var hundredsDigit = number / 100;
        var tensDigit = number % 100 / 10;
        var unitsDigit = number % 10;

        if (hundredsDigit >= 1)
        {
            parts.Add(HundredsMap[hundredsDigit]);
        }

        if (tensDigit >= 2)
        {
            parts.Add(TensMap[tensDigit]);
        }

        if (tensDigit != 1 && unitsDigit == 2)
        {
            var genderedForm = gender == GrammaticalGender.Feminine ? "dwie" : "dwa";
            parts.Add(genderedForm);
        }
        else if (number == 1)
        {
            var genderedForm = gender switch
            {
                GrammaticalGender.Masculine => "jeden",
                GrammaticalGender.Feminine => "jedna",
                GrammaticalGender.Neuter => "jedno",
                _ => throw new ArgumentOutOfRangeException(nameof(gender))
            };
            parts.Add(genderedForm);
        }
        else
        {
            var unit = unitsDigit + 10 * (tensDigit == 1 ? 1 : 0);
            if (unit > 0)
            {
                parts.Add(UnitsMap[unit]);
            }
        }
    }

    /// <summary>
    /// Gets the name form of a power of thousand based on the multiplier.
    /// </summary>
    /// <param name="multiplier">The multiplier for the power of thousand.</param>
    /// <param name="power">The index of the power of thousand.</param>
    /// <returns>The name form of the power of thousand.</returns>
    static string GetPowerOfThousandNameForm(int multiplier, int power)
    {
        const int singularIndex = 0;
        const int pluralIndex = 1;
        const int genitiveIndex = 2;
        if (multiplier == 1)
        {
            return PowersOfThousandMap[power][singularIndex];
        }

        var multiplierUnitsDigit = multiplier % 10;
        var multiplierTensDigit = multiplier % 100 / 10;
        if (multiplierTensDigit == 1 || multiplierUnitsDigit <= 1 || multiplierUnitsDigit >= 5)
        {
            return PowersOfThousandMap[power][genitiveIndex];
        }

        return PowersOfThousandMap[power][pluralIndex];
    }
}