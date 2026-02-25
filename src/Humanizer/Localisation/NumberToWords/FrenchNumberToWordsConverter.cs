namespace Humanizer;

/// <summary>
/// Converts numbers to their French word representation.
/// </summary>
class FrenchNumberToWordsConverter : FrenchNumberToWordsConverterBase
{
    /// <summary>
    /// Collects the parts of the number in words for numbers under one hundred.
    /// </summary>
    /// <param name="parts">The list to collect the parts of the number in words.</param>
    /// <param name="number">The number to convert to words.</param>
    /// <param name="gender">The grammatical gender to use for the conversion.</param>
    /// <param name="pluralize">Indicates whether to pluralize the result.</param>
    protected override void CollectPartsUnderAHundred(List<string> parts, ref long number, GrammaticalGender gender, bool pluralize)
    {
        if (number == 71)
        {
            parts.Add("soixante et onze");
        }
        else if (number == 80)
        {
            parts.Add(pluralize ? "quatre-vingts" : "quatre-vingt");
        }
        else if (number >= 70)
        {
            var @base = number < 80 ? 60 : 80;
            var units = number - @base;
            var tens = @base / 10;
            parts.Add($"{GetTens(tens)}-{GetUnits(units, gender)}");
        }
        else
        {
            base.CollectPartsUnderAHundred(parts, ref number, gender, pluralize);
        }
    }

    /// <summary>
    /// Gets the word representation of the tens for the given number.
    /// </summary>
    /// <param name="tens">The tens part of the number.</param>
    /// <returns>The word representation of the tens.</returns>
    protected override string GetTens(long tens)
    {
        if (tens == 8)
        {
            return "quatre-vingt";
        }

        return base.GetTens(tens);
    }
}