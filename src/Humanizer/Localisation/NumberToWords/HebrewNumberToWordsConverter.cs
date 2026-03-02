namespace Humanizer;

/// <summary>
/// Converts numbers to their Hebrew word representation.
/// </summary>
class HebrewNumberToWordsConverter(CultureInfo culture) :
    GenderedNumberToWordsConverter(GrammaticalGender.Feminine)
{
    static readonly string[] UnitsFeminine = ["אפס", "אחת", "שתיים", "שלוש", "ארבע", "חמש", "שש", "שבע", "שמונה", "תשע", "עשר"];
    static readonly string[] UnitsMasculine = ["אפס", "אחד", "שניים", "שלושה", "ארבעה", "חמישה", "שישה", "שבעה", "שמונה", "תשעה", "עשרה"];
    static readonly string[] TensUnit = ["עשר", "עשרים", "שלושים", "ארבעים", "חמישים", "שישים", "שבעים", "שמונים", "תשעים"];

    /// <summary>
    /// Attribute to describe fields with a description.
    /// </summary>
    /// <param name="description">The description of the field.</param>
    [AttributeUsage(AttributeTargets.Field)]
    class DescriptionAttribute(string description) :
        Attribute
    {
        /// <summary>
        /// Gets or sets the description of the field.
        /// </summary>
        public string Description { get; set; } = description;
    }

    /// <summary>
    /// Represents the groups of numbers in Hebrew.
    /// </summary>
    enum Group
    {
        /// <summary>
        /// Represents hundreds (100).
        /// </summary>
        Hundreds = 100,

        /// <summary>
        /// Represents thousands (1000).
        /// </summary>
        Thousands = 1000,

        /// <summary>
        /// Represents millions (1,000,000).
        /// </summary>
        [Description("מיליון")]
        Millions = 1000000,

        /// <summary>
        /// Represents billions (1,000,000,000).
        /// </summary>
        [Description("מיליארד")]
        Billions = 1000000000
    }

    /// <summary>
    /// Converts a number to its Hebrew word representation.
    /// </summary>
    /// <param name="input">The number to convert.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <param name="addAnd">Indicates whether to add "and" in the output.</param>
    /// <returns>The Hebrew word representation of the number.</returns>
    /// <exception cref="NotImplementedException">Thrown when the input number is out of range.</exception>
    public override string Convert(long input, GrammaticalGender gender, bool addAnd = true)
    {
        if (input is > int.MaxValue or < int.MinValue)
        {
            throw new NotImplementedException();
        }

        var number = (int)input;

        if (number < 0)
        {
            return $"מינוס {Convert(-number, gender)}";
        }

        if (number == 0)
        {
            return UnitsFeminine[0];
        }

        var parts = new List<string>();
        if (number >= (int)Group.Billions)
        {
            ToBigNumber(number, Group.Billions, parts);
            number %= (int)Group.Billions;
        }

        if (number >= (int)Group.Millions)
        {
            ToBigNumber(number, Group.Millions, parts);
            number %= (int)Group.Millions;
        }

        if (number >= (int)Group.Thousands)
        {
            ToThousands(number, parts);
            number %= (int)Group.Thousands;
        }

        if (number >= (int)Group.Hundreds)
        {
            ToHundreds(number, parts);
            number %= (int)Group.Hundreds;
        }

        if (number > 0)
        {
            var appendAnd = parts.Count != 0;

            if (number <= 10)
            {
                var unit = gender == GrammaticalGender.Masculine ? UnitsMasculine[number] : UnitsFeminine[number];
                if (appendAnd)
                {
                    unit = "ו" + unit;
                }

                parts.Add(unit);
            }
            else if (number < 20)
            {
                var unit = Convert(number % 10, gender);
                unit = unit.Replace("יי", "י");
                unit = $"{unit} {(gender == GrammaticalGender.Masculine ? "עשר" : "עשרה")}";
                if (appendAnd)
                {
                    unit = "ו" + unit;
                }

                parts.Add(unit);
            }
            else
            {
                var tenUnit = TensUnit[number / 10 - 1];
                if (number % 10 == 0)
                {
                    parts.Add(tenUnit);
                }
                else
                {
                    var unit = Convert(number % 10, gender);
                    parts.Add($"{tenUnit} ו{unit}");
                }
            }
        }

        return string.Join(" ", parts);
    }

    /// <summary>
    /// Converts a number to its ordinal representation in Hebrew.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender for the conversion.</param>
    /// <returns>The ordinal representation of the number in Hebrew.</returns>
    public override string ConvertToOrdinal(int number, GrammaticalGender gender) =>
        number.ToString(culture);

    /// <summary>
    /// Converts a large number (million and above) to its Hebrew word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="group">The group of the number (e.g., millions, billions).</param>
    /// <param name="parts">The list of parts to which the converted number will be added.</param>
    void ToBigNumber(int number, Group group, List<string> parts)
    {
        // Big numbers (million and above) always use the masculine form
        // See https://www.safa-ivrit.org/dikduk/numbers.php

        var digits = number / (int)group;
        if (digits == 2)
        {
            parts.Add("שני");
        }
        else if (digits > 2)
        {
            parts.Add(Convert(digits, GrammaticalGender.Masculine));
        }

        parts.Add(group.Humanize());
    }

    /// <summary>
    /// Converts a number in the thousands to its Hebrew word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="parts">The list of parts to which the converted number will be added.</param>
    void ToThousands(int number, List<string> parts)
    {
        var thousands = number / (int)Group.Thousands;

        if (thousands == 1)
        {
            parts.Add("אלף");
        }
        else if (thousands == 2)
        {
            parts.Add("אלפיים");
        }
        else if (thousands == 8)
        {
            parts.Add("שמונת אלפים");
        }
        else if (thousands <= 10)
        {
            parts.Add(UnitsFeminine[thousands] + "ת" + " אלפים");
        }
        else
        {
            parts.Add(Convert(thousands) + " אלף");
        }
    }

    /// <summary>
    /// Converts a number in the hundreds to its Hebrew word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="parts">The list of parts to which the converted number will be added.</param>
    static void ToHundreds(int number, List<string> parts)
    {
        // For hundreds, Hebrew is using the feminine form
        // See https://www.safa-ivrit.org/dikduk/numbers.php

        var hundreds = number / (int)Group.Hundreds;

        if (hundreds == 1)
        {
            parts.Add("מאה");
        }
        else if (hundreds == 2)
        {
            parts.Add("מאתיים");
        }
        else
        {
            parts.Add(UnitsFeminine[hundreds] + " מאות");
        }
    }
}