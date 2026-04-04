namespace Humanizer;

/// <summary>
/// Converts numbers to their Slovenian word representation.
/// </summary>
class SlovenianNumberToWordsConverter(CultureInfo culture) :
    GenderlessNumberToWordsConverter
{
    /// <summary>
    /// Maps units to their Slovenian word representation.
    /// </summary>
    static readonly string[] UnitsMap = ["nič", "ena", "dva", "tri", "štiri", "pet", "šest", "sedem", "osem", "devet", "deset", "enajst", "dvanajst", "trinajst", "štirinajst", "petnajst", "šestnajst", "sedemnajst", "osemnajst", "devetnajst"];
    
    /// <summary>
    /// Maps tens to their Slovenian word representation.
    /// </summary>
    static readonly string[] TensMap = ["nič", "deset", "dvajset", "trideset", "štirideset", "petdeset", "šestdeset", "sedemdeset", "osemdeset", "devetdeset"];

    /// <summary>
    /// Converts a number to its Slovenian word representation.
    /// </summary>
    /// <param name="input">The number to convert.</param>
    /// <returns>The Slovenian word representation of the number.</returns>
    /// <exception cref="NotImplementedException">Thrown when the input number is outside the range of int.</exception>
    public override string Convert(long input)
    {
        if (input is > int.MaxValue or < int.MinValue)
        {
            throw new NotImplementedException();
        }

        var number = (int)input;
        if (number == 0)
        {
            return "nič";
        }

        if (number < 0)
        {
            return $"minus {Convert(-number)}";
        }

        var parts = new List<string>();

        var billions = number / 1000000000;
        if (billions > 0)
        {
            parts.Add(Part("milijarda", "dve milijardi", "{0} milijarde", "{0} milijard", billions));
            number %= 1000000000;
            if (number > 0)
            {
                parts.Add(" ");
            }
        }

        var millions = number / 1000000;
        if (millions > 0)
        {
            parts.Add(Part("milijon", "dva milijona", "{0} milijone", "{0} milijonov", millions));
            number %= 1000000;
            if (number > 0)
            {
                parts.Add(" ");
            }
        }

        var thousands = number / 1000;
        if (thousands > 0)
        {
            parts.Add(Part("tisoč", "dva tisoč", "{0} tisoč", "{0} tisoč", thousands));
            number %= 1000;
            if (number > 0)
            {
                parts.Add(" ");
            }
        }

        var hundreds = number / 100;
        if (hundreds > 0)
        {
            parts.Add(Part("sto", "dvesto", "{0}sto", "{0}sto", hundreds));
            number %= 100;
            if (number > 0)
            {
                parts.Add(" ");
            }
        }

        if (number > 0)
        {
            if (number < 20)
            {
                if (number > 1)
                {
                    parts.Add(UnitsMap[number]);
                }
                else
                {
                    parts.Add("ena");
                }
            }
            else
            {
                var units = number % 10;
                if (units > 0)
                {
                    parts.Add($"{UnitsMap[units]}in");
                }

                parts.Add(TensMap[number / 10]);
            }
        }

        return string.Concat(parts);
    }

    /// <summary>
    /// Converts a number to its ordinal representation as a string.
    /// </summary>
    /// <param name="number">The number to convert to ordinal.</param>
    /// <returns>The ordinal representation of the number as a string.</returns>
    public override string ConvertToOrdinal(int number) =>
        number.ToString(culture);

    /// <summary>
    /// Helper method to get the correct word form based on the number.
    /// </summary>
    /// <param name="singular">The singular form of the word.</param>
    /// <param name="dual">The dual form of the word.</param>
    /// <param name="trialQuadral">The trial/quadral form of the word.</param>
    /// <param name="plural">The plural form of the word.</param>
    /// <param name="number">The number to determine the correct form.</param>
    /// <returns>The appropriate word form based on the number.</returns>
    string Part(string singular, string dual, string trialQuadral, string plural, int number)
    {
        if (number == 1)
        {
            return singular;
        }

        if (number == 2)
        {
            return dual;
        }

        if (number is 3 or 4)
        {
            return string.Format(trialQuadral, Convert(number));
        }

        return string.Format(plural, Convert(number));
    }
}