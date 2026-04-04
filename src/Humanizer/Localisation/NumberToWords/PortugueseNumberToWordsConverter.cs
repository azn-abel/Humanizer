namespace Humanizer;

/// <summary>
/// Converts numbers to their Portuguese word representation.
/// </summary>
class PortugueseNumberToWordsConverter : GenderedNumberToWordsConverter
{
    /// <summary>
    /// The mapping of Portuguese units.
    /// </summary>
    static readonly string[] PortugueseUnitsMap = ["zero", "um", "dois", "três", "quatro", "cinco", "seis", "sete", "oito", "nove", "dez", "onze", "doze", "treze", "quatorze", "quinze", "dezasseis", "dezassete", "dezoito", "dezanove"];
    
    /// <summary>
    /// The mapping of Portuguese tens.
    /// </summary>
    static readonly string[] PortugueseTensMap = ["zero", "dez", "vinte", "trinta", "quarenta", "cinquenta", "sessenta", "setenta", "oitenta", "noventa"];
    
    /// <summary>
    /// The mapping of Portuguese hundreds.
    /// </summary>
    static readonly string[] PortugueseHundredsMap = ["zero", "cento", "duzentos", "trezentos", "quatrocentos", "quinhentos", "seiscentos", "setecentos", "oitocentos", "novecentos"];

    /// <summary>
    /// The mapping of Portuguese ordinal units.
    /// </summary>
    static readonly string[] PortugueseOrdinalUnitsMap = ["zero", "primeiro", "segundo", "terceiro", "quarto", "quinto", "sexto", "sétimo", "oitavo", "nono"];
    
    /// <summary>
    /// The mapping of Portuguese ordinal tens.
    /// </summary>
    static readonly string[] PortugueseOrdinalTensMap = ["zero", "décimo", "vigésimo", "trigésimo", "quadragésimo", "quinquagésimo", "sexagésimo", "septuagésimo", "octogésimo", "nonagésimo"];
    
    /// <summary>
    /// The mapping of Portuguese ordinal hundreds.
    /// </summary>
    static readonly string[] PortugueseOrdinalHundredsMap = ["zero", "centésimo", "ducentésimo", "trecentésimo", "quadringentésimo", "quingentésimo", "sexcentésimo", "septingentésimo", "octingentésimo", "noningentésimo"];

    /// <summary>
    /// Converts a number to its word representation in Portuguese.
    /// </summary>
    /// <param name="input">The number to convert.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <param name="addAnd">Indicates whether to add "and" in the output.</param>
    /// <returns>The word representation of the number in Portuguese.</returns>
    /// <exception cref="NotImplementedException">Thrown when the input number is out of the supported range.</exception>
    public override string Convert(long input, GrammaticalGender gender, bool addAnd = true)
    {
        if (input is > 999999999999 or < -999999999999)
        {
            throw new NotImplementedException();
        }

        var number = input;

        if (number == 0)
        {
            return "zero";
        }

        if (number < 0)
        {
            return $"menos {Convert(Math.Abs(number), gender)}";
        }

        var parts = new List<string>();

        if (number / 1000000000 > 0)
        {
            // gender is not applied for billions
            parts.Add(number / 1000000000 == 1
                ? "mil milhões"
                : $"{Convert(number / 1000000000)} mil milhões");

            number %= 1000000000;
        }

        if (number / 1000000 > 0)
        {
            // gender is not applied for millions
            parts.Add(number / 1000000 >= 2
                ? $"{Convert(number / 1000000, GrammaticalGender.Masculine)} milhões"
                : $"{Convert(number / 1000000, GrammaticalGender.Masculine)} milhão");

            number %= 1000000;
        }

        if (number / 1000 > 0)
        {
            // gender is not applied for thousands
            parts.Add(number / 1000 == 1 ? "mil" : $"{Convert(number / 1000, GrammaticalGender.Masculine)} mil");
            number %= 1000;
        }

        if (number / 100 > 0)
        {
            if (number == 100)
            {
                parts.Add(parts.Count > 0 ? "e cem" : "cem");
            }
            else
            {
                // Gender is applied to hundreds starting from 200
                parts.Add(ApplyGender(PortugueseHundredsMap[number / 100], gender));
            }

            number %= 100;
        }

        if (number > 0)
        {
            if (parts.Count != 0)
            {
                parts.Add("e");
            }

            if (number < 20)
            {
                parts.Add(ApplyGender(PortugueseUnitsMap[number], gender));
            }
            else
            {
                var lastPart = PortugueseTensMap[number / 10];
                if (number % 10 > 0)
                {
                    lastPart += $" e {ApplyGender(PortugueseUnitsMap[number % 10], gender)}";
                }

                parts.Add(lastPart);
            }
        }

        return string.Join(" ", parts);
    }

    /// <summary>
    /// Converts a number to its ordinal word representation in Portuguese.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <returns>The ordinal word representation of the number in Portuguese.</returns>
    public override string ConvertToOrdinal(int number, GrammaticalGender gender)
    {
        // N/A in Portuguese ordinal
        if (number == 0)
        {
            return "zero";
        }

        var parts = new List<string>();

        if (number / 1000000000 > 0)
        {
            parts.Add(number / 1000000000 == 1
                ? $"{ApplyOrdinalGender("milésimo", gender)} {ApplyOrdinalGender("milionésimo", gender)}"
                : $"{Convert(number / 1000000000)} {ApplyOrdinalGender("milésimo", gender)} {ApplyOrdinalGender("milionésimo", gender)}");

            number %= 1000000000;
        }

        if (number / 1000000 > 0)
        {
            parts.Add(number / 1000000 == 1
                ? ApplyOrdinalGender("milionésimo", gender)
                : string.Format("{0} " + ApplyOrdinalGender("milionésimo", gender), ConvertToOrdinal(number / 1000000000, gender)));

            number %= 1000000;
        }

        if (number / 1000 > 0)
        {
            parts.Add(number / 1000 == 1
                ? ApplyOrdinalGender("milésimo", gender)
                : string.Format("{0} " + ApplyOrdinalGender("milésimo", gender), ConvertToOrdinal(number / 1000, gender)));

            number %= 1000;
        }

        if (number / 100 > 0)
        {
            parts.Add(ApplyOrdinalGender(PortugueseOrdinalHundredsMap[number / 100], gender));
            number %= 100;
        }

        if (number / 10 > 0)
        {
            parts.Add(ApplyOrdinalGender(PortugueseOrdinalTensMap[number / 10], gender));
            number %= 10;
        }

        if (number > 0)
        {
            parts.Add(ApplyOrdinalGender(PortugueseOrdinalUnitsMap[number], gender));
        }

        return string.Join(" ", parts);
    }

    /// <summary>
    /// Applies grammatical gender to a given word in Portuguese.
    /// </summary>
    /// <param name="toWords">The word to apply gender to.</param>
    /// <param name="gender">The grammatical gender to apply.</param>
    /// <returns>The word with the appropriate grammatical gender applied.</returns>
    static string ApplyGender(string toWords, GrammaticalGender gender)
    {
        if (gender != GrammaticalGender.Feminine)
        {
            return toWords;
        }

        if (toWords.EndsWith("os"))
        {
            return StringHumanizeExtensions.Concat(toWords.AsSpan(0, toWords.Length - 2), "as".AsSpan());
        }

        if (toWords.EndsWith("um"))
        {
            return StringHumanizeExtensions.Concat(toWords.AsSpan(0, toWords.Length - 2), "uma".AsSpan());
        }

        if (toWords.EndsWith("dois"))
        {
            return StringHumanizeExtensions.Concat(toWords.AsSpan(0, toWords.Length - 4), "duas".AsSpan());
        }

        return toWords;
    }

    /// <summary>
    /// Applies grammatical gender to a given ordinal word in Portuguese.
    /// </summary>
    /// <param name="toWords">The ordinal word to apply gender to.</param>
    /// <param name="gender">The grammatical gender to apply.</param>
    /// <returns>The ordinal word with the appropriate grammatical gender applied.</returns>
    static string ApplyOrdinalGender(string toWords, GrammaticalGender gender)
    {
        if (gender == GrammaticalGender.Feminine)
        {
            return toWords.TrimEnd('o') + 'a';
        }

        return toWords;
    }
}