namespace Humanizer;

/// <summary>
/// Converts numbers to their Czech word representation.
/// </summary>
class CzechNumberToWordsConverter(CultureInfo culture) :
    GenderedNumberToWordsConverter
{
    /// <summary>
    /// Maps for billions in Czech.
    /// </summary>
    static readonly string[] BillionsMap = ["miliarda", "miliardy", "miliard"];
    
    /// <summary>
    /// Maps for millions in Czech.
    /// </summary>
    static readonly string[] MillionsMap = ["milion", "miliony", "milionů"];
    
    /// <summary>
    /// Maps for thousands in Czech.
    /// </summary>
    static readonly string[] ThousandsMap = ["tisíc", "tisíce", "tisíc"];
    
    /// <summary>
    /// Maps for hundreds in Czech.
    /// </summary>
    static readonly string[] HundredsMap = ["nula", "sto", "dvě stě", "tři sta", "čtyři sta", "pět set", "šest set", "sedm set", "osm set", "devět set"];
    
    /// <summary>
    /// Maps for tens in Czech.
    /// </summary>
    static readonly string[] TensMap = ["nula", "deset", "dvacet", "třicet", "čtyřicet", "padesát", "šedesát", "sedmdesát", "osmdesát", "devadesát"];
    
    /// <summary>
    /// Maps for units in Czech.
    /// </summary>
    static readonly string[] UnitsMap = ["nula", "jeden", "dva", "tři", "čtyři", "pět", "šest", "sedm", "osm", "devět", "deset", "jedenáct", "dvanáct", "třináct", "čtrnáct", "patnáct", "šestnáct", "sedmnáct", "osmnáct", "devatenáct"];

    /// <summary>
    /// Override map for masculine units.
    /// </summary>
    static readonly string[] UnitsMasculineOverrideMap = ["jeden", "dva"];
    
    /// <summary>
    /// Override map for feminine units.
    /// </summary>
    static readonly string[] UnitsFeminineOverrideMap = ["jedna", "dvě"];
    
    /// <summary>
    /// Override map for neuter units.
    /// </summary>
    static readonly string[] UnitsNeuterOverride = ["jedno", "dvě"];
    
    /// <summary>
    /// Override map for intra units.
    /// </summary>
    static readonly string[] UnitsIntraOverride = ["jedna", "dva"];

    /// <summary>
    /// Converts a number to its word representation in Czech.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <param name="addAnd">Indicates whether to add "and" in the output.</param>
    /// <returns>The word representation of the number.</returns>
    public override string Convert(long number, GrammaticalGender gender, bool addAnd = true)
    {
        if (number == 0)
        {
            return UnitByGender(number, gender);
        }

        var parts = new List<string>();
        if (number < 0)
        {
            parts.Add("mínus");
            number = -number;
        }

        CollectThousandAndAbove(parts, ref number, 1_000_000_000, GrammaticalGender.Feminine, BillionsMap);
        CollectThousandAndAbove(parts, ref number, 1_000_000, GrammaticalGender.Masculine, MillionsMap);
        CollectThousandAndAbove(parts, ref number, 1_000, GrammaticalGender.Masculine, ThousandsMap);

        CollectLessThanThousand(parts, number, gender);

        return string.Join(" ", parts);
    }

    /// <summary>
    /// Converts a number to its ordinal representation in Czech.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <returns>The ordinal representation of the number.</returns>
    public override string ConvertToOrdinal(int number, GrammaticalGender gender) =>
        number.ToString(culture);

    /// <summary>
    /// Gets the unit representation of a number based on its gender.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <returns>The unit representation of the number.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the gender is out of range.</exception>
    static string UnitByGender(long number, GrammaticalGender? gender)
    {
        if (number != 1 && number != 2)
        {
            return UnitsMap[number];
        }

        return gender switch
        {
            GrammaticalGender.Masculine => UnitsMasculineOverrideMap[number - 1],
            GrammaticalGender.Feminine => UnitsFeminineOverrideMap[number - 1],
            GrammaticalGender.Neuter => UnitsNeuterOverride[number - 1],
            null => UnitsIntraOverride[number - 1],
            _ => throw new ArgumentOutOfRangeException(nameof(gender)),
        };
    }

    /// <summary>
    /// Collects the word representation for numbers less than a thousand.
    /// </summary>
    /// <param name="parts">The list of parts to add the words to.</param>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    static void CollectLessThanThousand(List<string> parts, long number, GrammaticalGender? gender)
    {
        if (number >= 100)
        {
            parts.Add(HundredsMap[number / 100]);
            number %= 100;
        }

        if (number >= 20)
        {
            parts.Add(TensMap[number / 10]);
            number %= 10;
        }

        if (number > 0)
        {
            parts.Add(UnitByGender(number, gender));
        }
    }

    /// <summary>
    /// Collects the word representation for numbers thousand and above.
    /// </summary>
    /// <param name="parts">The list of parts to add the words to.</param>
    /// <param name="number">The number to convert.</param>
    /// <param name="divisor">The divisor for the current scale (thousand, million, billion).</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <param name="map">The map of words for the current scale.</param>
    static void CollectThousandAndAbove(List<string> parts, ref long number, long divisor, GrammaticalGender gender, string[] map)
    {
        var n = number / divisor;

        if (n <= 0)
        {
            return;
        }

        CollectLessThanThousand(parts, n, n < 19 ? gender : null);

        var units = n % 1000;

        if (units == 1)
        {
            parts.Add(map[0]);
        }
        else if (units is > 1 and < 5)
        {
            parts.Add(map[1]);
        }
        else
        {
            parts.Add(map[2]);
        }

        number %= divisor;
    }
}