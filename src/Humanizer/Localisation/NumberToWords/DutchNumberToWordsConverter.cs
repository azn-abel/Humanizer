namespace Humanizer;

/// <summary>
/// Dutch spelling of numbers is not really officially regulated.
/// There are a few different rules that can be applied.
/// Used the rules as stated here.
/// http://www.beterspellen.nl/website/?pag=110
/// </summary>
class DutchNumberToWordsConverter :
    GenderlessNumberToWordsConverter
{
    /// <summary>
    /// Maps single-digit and teen numbers to their Dutch word representations.
    /// </summary>
    static readonly string[] UnitsMap = ["nul", "een", "twee", "drie", "vier", "vijf", "zes", "zeven", "acht", "negen", "tien", "elf", "twaalf", "dertien", "veertien", "vijftien", "zestien", "zeventien", "achttien", "negentien"];
    
    /// <summary>
    /// Maps tens to their Dutch word representations.
    /// </summary>
    static readonly string[] TensMap = ["nul", "tien", "twintig", "dertig", "veertig", "vijftig", "zestig", "zeventig", "tachtig", "negentig"];

    /// <summary>
    /// Represents a fact about a number, including its value and how it should be displayed in words.
    /// </summary>
    class Fact
    {
        /// <summary>
        /// Gets or sets the numeric value of the fact.
        /// </summary>
        public long Value { get; set; }

        /// <summary>
        /// Gets or sets the name of the fact in Dutch.
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Gets or sets the prefix to be used when displaying the fact.
        /// </summary>
        public required string Prefix { get; set; }

        /// <summary>
        /// Gets or sets the postfix to be used when displaying the fact.
        /// </summary>
        public required string Postfix { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to display the unit for the number one.
        /// </summary>
        public bool DisplayOneUnit { get; set; }
    }

    /// <summary>
    /// An array of facts representing large number values and their corresponding names in Dutch.
    /// </summary>
    static readonly Fact[] Hunderds =
    [
        new()
        {
            Value = 1_000_000_000_000_000_000L,
            Name = "triljoen",
            Prefix = " ",
            Postfix = " ",
            DisplayOneUnit = true
        },
        new()
        {
            Value = 1_000_000_000_000_000L,
            Name = "biljard",
            Prefix = " ",
            Postfix = " ",
            DisplayOneUnit = true
        },
        new()
        {
            Value = 1_000_000_000_000L,
            Name = "biljoen",
            Prefix = " ",
            Postfix = " ",
            DisplayOneUnit = true
        },
        new()
        {
            Value = 1000000000,
            Name = "miljard",
            Prefix = " ",
            Postfix = " ",
            DisplayOneUnit = true
        },
        new()
        {
            Value = 1000000,
            Name = "miljoen",
            Prefix = " ",
            Postfix = " ",
            DisplayOneUnit = true
        },
        new()
        {
            Value = 1000,
            Name = "duizend",
            Prefix = "",
            Postfix = " ",
            DisplayOneUnit = false
        },
        new()
        {
            Value = 100,
            Name = "honderd",
            Prefix = "",
            Postfix = "",
            DisplayOneUnit = false
        }
    ];

    /// <summary>
    /// Converts a given number into its Dutch word representation.
    /// </summary>
    /// <param name="input">The number to convert.</param>
    /// <returns>The Dutch word representation of the number.</returns>
    public override string Convert(long input)
    {
        var number = input;

        if (number == 0)
        {
            return UnitsMap[0];
        }

        if (number < 0)
        {
            return $"min {Convert(-number)}";
        }

        var word = "";

        foreach (var m in Hunderds)
        {
            var divided = number / m.Value;

            if (divided <= 0)
            {
                continue;
            }

            if (divided == 1 && !m.DisplayOneUnit)
            {
                word += m.Name;
            }
            else
            {
                word += Convert(divided) + m.Prefix + m.Name;
            }

            number %= m.Value;
            if (number > 0)
            {
                word += m.Postfix;
            }
        }

        if (number > 0)
        {
            if (number < 20)
            {
                word += UnitsMap[number];
            }
            else
            {
                var tens = TensMap[number / 10];
                var unit = number % 10;
                if (unit > 0)
                {
                    var units = UnitsMap[unit];
                    var trema = units.EndsWith('e');
                    word += units + (trema ? "ën" : "en") + tens;
                }
                else
                {
                    word += tens;
                }
            }
        }

        return word;
    }

    /// <summary>
    /// A dictionary of exceptions for ordinal number conversions.
    /// </summary>
    static readonly Dictionary<string, string> OrdinalExceptions = new()
    {
        {
            "een", "eerste"
        },
        {
            "drie", "derde"
        },
        {
            "miljoen", "miljoenste"
        },
    };

#if NET8_0_OR_GREATER
    /// <summary>
    /// Represents the ending characters for ordinal numbers in .NET 8.0 or greater.
    /// </summary>
    static readonly SearchValues<char> EndingCharForSte = SearchValues.Create(['t', 'g', 'd']);
#else
    /// <summary>
    /// Represents the ending characters for ordinal numbers in earlier versions of .NET.
    /// </summary>
    static readonly char[] EndingCharForSte = ['t', 'g', 'd'];
#endif

    /// <summary>
    /// Converts a given number into its Dutch ordinal word representation.
    /// </summary>
    /// <param name="number">The number to convert to ordinal.</param>
    /// <returns>The Dutch ordinal word representation of the number.</returns>
    public override string ConvertToOrdinal(int number)
    {
        var word = Convert(number);

        foreach (var kv in OrdinalExceptions.Where(kv => word.EndsWith(kv.Key)))
        {
            // replace word with exception
            return StringHumanizeExtensions.Concat(word.AsSpan(0, word.Length - kv.Key.Length), kv.Value.AsSpan());
        }

        // achtste
        // twintigste, dertigste, veertigste, ...
        // honderdste, duizendste, ...
#if NET8_0_OR_GREATER
        if (word.AsSpan().LastIndexOfAny(EndingCharForSte) == word.Length - 1)
#else
        if (word.LastIndexOfAny(EndingCharForSte) == word.Length - 1)
#endif
        {
            return word + "ste";
        }

        return word + "de";
    }
}