namespace Humanizer;

/// <summary>
/// Converts numbers to their Swedish word representation.
/// </summary>
class SwedishNumberToWordsConverter : GenderlessNumberToWordsConverter
{
    /// <summary>
    /// Maps units to their Swedish word representation.
    /// </summary>
    static readonly string[] UnitsMap = ["noll", "ett", "två", "tre", "fyra", "fem", "sex", "sju", "åtta", "nio", "tio", "elva", "tolv", "tretton", "fjorton", "femton", "sexton", "sjutton", "arton", "nitton"];
    
    /// <summary>
    /// Maps tens to their Swedish word representation.
    /// </summary>
    static readonly string[] TensMap = ["noll", "tio", "tjugo", "trettio", "fyrtio", "femtio", "sextio", "sjuttio", "åttio", "nittio", "hundra"];

    /// <summary>
    /// Represents a fact about a number, including its value and grammatical properties.
    /// </summary>
    class Fact
    {
        /// <summary>
        /// Gets or sets the numeric value of the fact.
        /// </summary>
        public int Value { get; set; }

        /// <summary>
        /// Gets or sets the name of the fact in Swedish.
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Gets or sets the prefix to be used with the fact's name.
        /// </summary>
        public required string Prefix { get; set; }

        /// <summary>
        /// Gets or sets the postfix to be used with the fact's name.
        /// </summary>
        public required string Postfix { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to display the unit when its value is one.
        /// </summary>
        public bool DisplayOneUnit { get; set; }

        /// <summary>
        /// Gets or sets the grammatical gender of the fact.
        /// </summary>
        public GrammaticalGender Gender { get; set; } = GrammaticalGender.Neuter;
    }

    /// <summary>
    /// Maps hundreds to their Swedish word representation.
    /// </summary>
    static readonly Fact[] Hunderds =
    [
        new()
        {
            Value = 1000000000,
            Name = "miljard",
            Prefix = " ",
            Postfix = " ",
            DisplayOneUnit = true,
            Gender = GrammaticalGender.Masculine
        },
        new()
        {
            Value = 1000000,
            Name = "miljon",
            Prefix = " ",
            Postfix = " ",
            DisplayOneUnit = true,
            Gender = GrammaticalGender.Masculine
        },
        new()
        {
            Value = 1000,
            Name = "tusen",
            Prefix = " ",
            Postfix = " ",
            DisplayOneUnit = true
        },
        new()
        {
            Value = 100,
            Name = "hundra",
            Prefix = "",
            Postfix = "",
            DisplayOneUnit = false
        }
    };

    /// <summary>
    /// Converts a number to its Swedish word representation.
    /// </summary>
    /// <param name="input">The number to convert.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <param name="addAnd">Indicates whether to add "and" in the conversion.</param>
    /// <returns>The Swedish word representation of the number.</returns>
    /// <exception cref="NotImplementedException">Thrown when the input number is outside the range of int.</exception>
    public override string Convert(long input, GrammaticalGender gender, bool addAnd = true)
    {
        if (input is > int.MaxValue or < int.MinValue)
        {
            throw new NotImplementedException();
        }

        var number = (int)input;

        if (number == 0)
        {
            return UnitsMap[0];
        }

        if (number < 0)
        {
            return $"minus {Convert(-number, gender)}";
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
                word += Convert(divided, m.Gender) + m.Prefix + m.Name;
            }

            // pluralise 1M+
            if (divided > 1 && input >= 1_000_000)
            {
                word += "er";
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
                if (number == 1 && gender == GrammaticalGender.Masculine)
                {
                    word += "en";
                }
                else
                {
                    word += UnitsMap[number];
                }
            }
            else
            {
                var tens = TensMap[number / 10];
                var unit = number % 10;
                if (unit > 0)
                {
                    var units = UnitsMap[unit];
                    word += tens + units;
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
    /// Converts a number to its Swedish word representation using the neuter gender.
    /// </summary>
    /// <param name="input">The number to convert.</param>
    /// <returns>The Swedish word representation of the number.</returns>
    public override string Convert(long input) =>
        Convert(input, GrammaticalGender.Neuter);

    /// <summary>
    /// Maps ordinal numbers to their Swedish word representation.
    /// </summary>
    static readonly string[] OrdinalNumbers =
    [
        "nollte",
        "första",
        "andra",
        "tredje",
        "fjärde",
        "femte",
        "sjätte",
        "sjunde",
        "åttonde",
        "nionde",
        "tionde",
        "elfte",
        "tolfte",
        "trettonde",
        "fjortonde",
        "femtonde",
        "sextonde",
        "sjuttonde",
        "artonde",
        "nittonde",
        "tjugonde"
    ];

    /// <summary>
    /// Converts a number to its ordinal Swedish word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <returns>The Swedish ordinal word representation of the number.</returns>
    public override string ConvertToOrdinal(int number)
    {
        var word = "";

        if (number < 0)
        {
            return $"minus {ConvertToOrdinal(-number)}";
        }

        if (number <= 20)
        {
            return OrdinalNumbers[number];
        }

        // 21+
        if (number <= 100)
        {
            var tens = TensMap[number / 10];
            var unit = number % 10;
            if (unit > 0)
            {
                word += tens + ConvertToOrdinal(unit);
            }
            else if (number == 100)
            {
                word += tens + "de";
            }
            else
            {
                word += tens + "nde";
            }

            return word;
        }

        // 101+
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
                word += Convert(divided, m.Gender) + m.Prefix + m.Name;
            }

            // suffix -de/-te
            if (number % m.Value == 0)
            {
                word += number switch
                {
                    1_000_000 => "te",
                    _ => "de"
                };
            }

            number %= m.Value;
            if (number > 0)
            {
                word += ConvertToOrdinal(number);
            }
        }

        return word;
    }
}