namespace Humanizer;

/// <summary>
/// Converts numbers to their Icelandic word representation, supporting different grammatical genders.
/// </summary>
class IcelandicNumberToWordsConverter : GenderedNumberToWordsConverter
{
    /// <summary>
    /// Maps units to their Icelandic word representation.
    /// </summary>
    static readonly string[] UnitsMap = ["núll", string.Empty, string.Empty, string.Empty, string.Empty, "fimm", "sex", "sjö", "átta", "níu", "tíu", "ellefu", "tólf", "þrettán", "fjórtán", "fimmtán", "sextán", "sautján", "átján", "nítján"];
    
    /// <summary>
    /// Maps feminine units to their Icelandic word representation.
    /// </summary>
    static readonly string[] FeminineUnitsMap = [string.Empty, "ein", "tvær", "þrjár", "fjórar"];
    
    /// <summary>
    /// Maps masculine units to their Icelandic word representation.
    /// </summary>
    static readonly string[] MasculineUnitsMap = [string.Empty, "einn", "tveir", "þrír", "fjórir"];
    
    /// <summary>
    /// Maps neuter units to their Icelandic word representation.
    /// </summary>
    static readonly string[] NeuterUnitsMap = [string.Empty, "eitt", "tvö", "þrjú", "fjögur"];
    
    /// <summary>
    /// Maps tens to their Icelandic word representation.
    /// </summary>
    static readonly string[] TensMap = [string.Empty, "tíu", "tuttugu", "þrjátíu", "fjörutíu", "fimmtíu", "sextíu", "sjötíu", "áttatíu", "níutíu"];
    
    /// <summary>
    /// Maps units ordinal prefixes to their Icelandic word representation.
    /// </summary>
    static readonly string[] UnitsOrdinalPrefixes = ["núllt", "fyrst", string.Empty, "þriðj", "fjórð", "fimmt", "sjött", "sjöund", "áttund", "níund", "tíund", "elleft", "tólft", "þrettánd", "fjórtánd", "fimmtánd", "sextánd", "sautjánd", "átjánd", "nítjánd"];
    
    /// <summary>
    /// Maps tens ordinal prefixes to their Icelandic word representation.
    /// </summary>
    static readonly string[] TensOrdinalPrefixes = [string.Empty, "tíund", "tuttugast", "þrítugast", "fertugast", "fimmtugast", "sextugast", "sjötugast", "áttugast", "nítugast"];
    
    /// <summary>
    /// The string used to separate parts of the number when needed.
    /// </summary>
    const string AndSplit = "og";

    /// <summary>
    /// Represents a fact about a power of ten, including its grammatical gender and word forms.
    /// </summary>
    class Fact
    {
        /// <summary>
        /// Gets or sets the power of ten.
        /// </summary>
        public long Power { get; set; }

        /// <summary>
        /// Gets or sets the grammatical gender of the number.
        /// </summary>
        public GrammaticalGender Gender { get; set; }

        /// <summary>
        /// Gets or sets the plural form of the number.
        /// </summary>
        public required string Plural { get; set; }

        /// <summary>
        /// Gets or sets the singular form of the number.
        /// </summary>
        public required string Single { get; set; }

        /// <summary>
        /// Gets or sets the ordinal prefix for the number.
        /// </summary>
        public required string OrdinalPrefix { get; set; }
    }

    /// <summary>
    /// Maps powers of ten to their corresponding facts.
    /// </summary>
    static readonly Dictionary<int, Fact> PowerOfTenMap = new()
    {
        {
            0, new()
            {
                Power = 0,
                Single = string.Empty,
                Plural = string.Empty,
                OrdinalPrefix = string.Empty,
                Gender = GrammaticalGender.Neuter
            }
        },
        {
            2, new()
            {
                Power = 2,
                Single = "hundrað",
                Plural = "hundruð",
                OrdinalPrefix = "hundruðast",
                Gender = GrammaticalGender.Neuter
            }
        },
        {
            3, new()
            {
                Power = 1000,
                Single = "eitt þúsund",
                Plural = "þúsund",
                OrdinalPrefix = "þúsundast",
                Gender = GrammaticalGender.Neuter
            }
        },
        {
            6, new()
            {
                Power = 1000000,
                Single = "ein milljón",
                Plural = "milljónir",
                OrdinalPrefix = "milljónast",
                Gender = GrammaticalGender.Feminine
            }
        },
        {
            9, new()
            {
                Power = 1000000000,
                Single = "einn milljarður",
                Plural = "milljarðar",
                OrdinalPrefix = "milljarðast",
                Gender = GrammaticalGender.Masculine
            }
        },
        {
            12, new()
            {
                Power = 1000000000000,
                Single = "ein billjón",
                Plural = "billjónir",
                OrdinalPrefix = "billjónast",
                Gender = GrammaticalGender.Feminine
            }
        },
        {
            15, new()
            {
                Power = 1000000000000000,
                Single = "einn billjarður",
                Plural = "billjarðar",
                OrdinalPrefix = "billjarðast",
                Gender = GrammaticalGender.Masculine
            }
        },
        {
            18, new()
            {
                Power = 1000000000000000000,
                Single = "ein trilljón",
                Plural = "trilljónir",
                OrdinalPrefix = "trilljónast",
                Gender = GrammaticalGender.Feminine
            }
        }
    };

    /// <summary>
    /// Determines if "and" should be split in the Icelandic number representation.
    /// </summary>
    /// <param name="number">The number to check.</param>
    /// <returns>True if "and" should be split; otherwise, false.</returns>
    static bool IsAndSplitNeeded(int number) =>
        number <= 20 || number % 10 == 0 && number < 100 || number % 100 == 0;

    /// <summary>
    /// Gets the ordinal ending based on the grammatical gender.
    /// </summary>
    /// <param name="gender">The grammatical gender.</param>
    /// <returns>The ordinal ending as a string.</returns>
    static string GetOrdinalEnding(GrammaticalGender gender) =>
        gender == GrammaticalGender.Masculine ? "i" : "a";

    /// <summary>
    /// Gets the units of a number and adds them to the builder.
    /// </summary>
    /// <param name="builder">The list to which the units will be added.</param>
    /// <param name="number">The number to convert to units.</param>
    /// <param name="gender">The grammatical gender for the units.</param>
    static void GetUnits(List<string?> builder, long number, GrammaticalGender gender)
    {
        if (number is > 0 and < 5)
        {
            var genderedForm = gender switch
            {
                GrammaticalGender.Masculine => MasculineUnitsMap[number],
                GrammaticalGender.Neuter => NeuterUnitsMap[number],
                GrammaticalGender.Feminine => FeminineUnitsMap[number],
                _ => throw new ArgumentOutOfRangeException(nameof(gender))
            };
            builder.Add(genderedForm);
        }
        else
        {
            builder.Add(UnitsMap[number]);
        }
    }

    /// <summary>
    /// Collects the ordinal parts of a number and adds them to the builder.
    /// </summary>
    /// <param name="builder">The list to which the ordinal parts will be added.</param>
    /// <param name="threeDigitPart">The three-digit part of the number.</param>
    /// <param name="conversionRule">The conversion rule for the current part.</param>
    /// <param name="partGender">The grammatical gender of the part.</param>
    /// <param name="ordinalGender">The grammatical gender for the ordinal representation.</param>
    static void CollectOrdinalParts(List<string?> builder, int threeDigitPart, Fact conversionRule, GrammaticalGender partGender, GrammaticalGender ordinalGender)
    {
        var hundreds = threeDigitPart / 100;
        var hundredRemainder = threeDigitPart % 100;
        var units = hundredRemainder % 10;
        var decade = hundredRemainder / 10 * 10;
        var hasThousand = conversionRule.Power > 100;

        if (hundreds != 0)
        {
            GetUnits(builder, hundreds, GrammaticalGender.Neuter);
            var hundredPrefix = hundreds == 1 ? PowerOfTenMap[2].Single : PowerOfTenMap[2].Plural;
            if (hundredRemainder < 20 && false == hasThousand)
            {
                var genderedFormWithPostfix = partGender switch
                {
                    GrammaticalGender.Masculine => hundredPrefix + "asti",
                    GrammaticalGender.Neuter => hundredPrefix + "asta",
                    GrammaticalGender.Feminine => hundredPrefix + "asta",
                    _ => throw new ArgumentOutOfRangeException(nameof(partGender))
                };
                builder.Add(genderedFormWithPostfix);
            }
            else
            {
                builder.Add(hundredPrefix);
            }
        }

        if (decade >= 20)
        {
            if (units != 0)
            {
                builder.Add(CollectOrdinalPartsUnderAHundred(decade, partGender));
                builder.Add(AndSplit);
                builder.Add(CollectOrdinalPartsUnderAHundred(units, partGender));
            }
            else
            {
                if (hundreds != 0)
                {
                    builder.Add(AndSplit);
                }

                builder.Add(CollectOrdinalPartsUnderAHundred(decade, partGender));
            }
        }
        else if (hundredRemainder != 0)
        {
            if (hundreds != 0)
            {
                builder.Add(AndSplit);
            }

            if (hasThousand)
            {
                GetUnits(builder, hundredRemainder, conversionRule.Gender);
            }
            else
            {
                builder.Add(CollectOrdinalPartsUnderAHundred(hundredRemainder, partGender));
            }
        }

        if (hasThousand)
        {
            builder.Add(conversionRule.OrdinalPrefix + GetOrdinalEnding(ordinalGender));
        }
    }

    /// <summary>
    /// Collects the ordinal parts of a number that are under one hundred.
    /// </summary>
    /// <param name="number">The number to collect parts from.</param>
    /// <param name="gender">The grammatical gender for the parts.</param>
    /// <returns>The collected ordinal parts as a string.</returns>
    static string? CollectOrdinalPartsUnderAHundred(int number, GrammaticalGender gender)
    {
        if (number is >= 0 and < 20)
        {
            if (number == 2)
            {
                return gender switch
                {
                    GrammaticalGender.Masculine => "annar",
                    GrammaticalGender.Feminine => "önnur",
                    GrammaticalGender.Neuter => "annað",
                    _ => throw new ArgumentOutOfRangeException(nameof(gender))
                };
            }

            return UnitsOrdinalPrefixes[number] + GetOrdinalEnding(gender);
        }

        if (number < 100 && number % 10 == 0)
        {
            return TensOrdinalPrefixes[number / 10] + GetOrdinalEnding(gender);
        }

        return null;
    }

    /// <summary>
    /// Collects parts of a number based on the given rule and updates the parts list.
    /// </summary>
    /// <param name="parts">The list of parts to update.</param>
    /// <param name="number">The number to collect parts from.</param>
    /// <param name="needsAnd">Indicates if "and" is needed in the representation.</param>
    /// <param name="rule">The conversion rule for the current part.</param>
    static void CollectParts(List<string?> parts, ref long number, ref bool needsAnd, Fact rule)
    {
        var remainder = number / rule.Power;
        if (remainder > 0)
        {
            number %= rule.Power;
            var prevLen = parts.Count;
            CollectPart(parts, remainder, rule);
            if (number == 0 && needsAnd && false == parts
                    .Skip(prevLen)
                    .Contains(AndSplit))
            {
                parts.Insert(prevLen, AndSplit);
            }

            needsAnd = true;
        }
    }

    /// <summary>
    /// Collects a part of a number and adds it to the parts list.
    /// </summary>
    /// <param name="parts">The list of parts to update.</param>
    /// <param name="number">The number to collect the part from.</param>
    /// <param name="rule">The conversion rule for the current part.</param>
    static void CollectPart(List<string?> parts, long number, Fact rule)
    {
        if (number == 1)
        {
            parts.Add(rule.Single);
        }
        else
        {
            CollectPartUnderOneThousand(parts, number, rule.Gender);
            parts.Add(rule.Plural);
        }
    }

    /// <summary>
    /// Collects a part of a number that is under one thousand and adds it to the parts list.
    /// </summary>
    /// <param name="builder">The list to which the part will be added.</param>
    /// <param name="number">The number to collect the part from.</param>
    /// <param name="gender">The grammatical gender for the part.</param>
    static void CollectPartUnderOneThousand(List<string?> builder, long number, GrammaticalGender gender)
    {
        var hundreds = number / 100;
        var hundredRemainder = number % 100;
        var units = hundredRemainder % 10;
        var tens = hundredRemainder / 10;

        if (hundreds != 0)
        {
            GetUnits(builder, hundreds, GrammaticalGender.Neuter);
            builder.Add(hundreds == 1 ? PowerOfTenMap[2].Single : PowerOfTenMap[2].Plural);
        }

        if (tens >= 2)
        {
            if (units != 0)
            {
                builder.Add(TensMap[tens]);
                builder.Add(AndSplit);
                GetUnits(builder, units, gender);
            }
            else
            {
                if (hundreds != 0)
                {
                    builder.Add(AndSplit);
                }

                builder.Add(TensMap[tens]);
            }
        }
        else if (hundredRemainder != 0)
        {
            if (hundreds != 0)
            {
                builder.Add(AndSplit);
            }

            GetUnits(builder, hundredRemainder, gender);
        }
    }

    /// <summary>
    /// Collects the ordinal representation of a number and adds it to the parts list.
    /// </summary>
    /// <param name="parts">The list of parts to update.</param>
    /// <param name="number">The number to collect the ordinal from.</param>
    /// <param name="needsAnd">Indicates if "and" is needed in the representation.</param>
    /// <param name="rule">The conversion rule for the current part.</param>
    /// <param name="gender">The grammatical gender for the ordinal representation.</param>
    static void CollectOrdinal(List<string?> parts, ref int number, ref bool needsAnd, Fact rule, GrammaticalGender gender)
    {
        var remainder = number / rule.Power;
        if (remainder > 0)
        {
            number %= (int)rule.Power;

            // https://malfar.arnastofnun.is/grein/65658
            if (number > 0 && (number > 19 || (number % 100 > 10 && number % 100 % 10 == 0)))
            {
                if (remainder == 1)
                {
                    parts.Add(rule.Single);
                }
                else
                {
                    CollectPartUnderOneThousand(parts, remainder, rule.Gender);
                    if (rule.Power > 0)
                    {
                        parts.Add(rule.Plural);
                    }
                }
            }
            else
            {
                var prevLen = parts.Count;
                CollectOrdinalParts(parts, (int)remainder, rule, rule.Gender, gender);
                if (number == 0 && needsAnd && false == parts
                        .Skip(prevLen)
                        .Contains(AndSplit))
                {
                    parts.Insert(prevLen, AndSplit);
                }
            }

            needsAnd = true;
        }
    }

    /// <summary>
    /// Converts a number to its Icelandic word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <param name="addAnd">Indicates if "and" should be added in the representation.</param>
    /// <returns>The Icelandic word representation of the number.</returns>
    public override string Convert(long number, GrammaticalGender gender, bool addAnd = true)
    {
        if (number == 0)
        {
            return UnitsMap[number];
        }

        var parts = new List<string?>();
        if (number < 0)
        {
            parts.Add("mínus");
            number = -number;
        }

        var needsAnd = false;
        CollectParts(parts, ref number, ref needsAnd, PowerOfTenMap[18]);
        CollectParts(parts, ref number, ref needsAnd, PowerOfTenMap[15]);
        CollectParts(parts, ref number, ref needsAnd, PowerOfTenMap[12]);
        CollectParts(parts, ref number, ref needsAnd, PowerOfTenMap[9]);
        CollectParts(parts, ref number, ref needsAnd, PowerOfTenMap[6]);
        CollectParts(parts, ref number, ref needsAnd, PowerOfTenMap[3]);

        if (number > 0)
        {
            if (needsAnd && IsAndSplitNeeded((int)number))
            {
                parts.Add(AndSplit);
            }

            CollectPartUnderOneThousand(parts, number, gender);
        }

        return string.Join(" ", parts);
    }

    /// <summary>
    /// Converts a number to its Icelandic ordinal word representation.
    /// </summary>
    /// <param name="number">The number to convert to ordinal.</param>
    /// <param name="gender">The grammatical gender for the ordinal conversion.</param>
    /// <returns>The Icelandic ordinal word representation of the number.</returns>
    public override string ConvertToOrdinal(int number, GrammaticalGender gender)
    {
        if (number == 0)
        {
            return UnitsOrdinalPrefixes[number] + GetOrdinalEnding(gender);
        }

        var parts = new List<string?>();
        var needsAnd = false;

        CollectOrdinal(parts, ref number, ref needsAnd, PowerOfTenMap[12], gender);
        CollectOrdinal(parts, ref number, ref needsAnd, PowerOfTenMap[9], gender);
        CollectOrdinal(parts, ref number, ref needsAnd, PowerOfTenMap[6], gender);
        CollectOrdinal(parts, ref number, ref needsAnd, PowerOfTenMap[3], gender);

        if (number > 0)
        {
            if (needsAnd && IsAndSplitNeeded(number))
            {
                parts.Add(AndSplit);
            }

            CollectOrdinalParts(parts, number, PowerOfTenMap[0], gender, gender);
        }

        return string.Join(" ", parts);
    }
}