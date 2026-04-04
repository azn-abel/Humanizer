namespace Humanizer
{
    /// <summary>
    /// Converts numbers to their French word representation.
    /// </summary>
    class FrenchNumberToWordsConverter : FrenchNumberToWordsConverterBase
    {
        /// <summary>
        /// Collects the parts of the number representation for numbers under one hundred.
        /// </summary>
        /// <param name="parts">The list of string parts that represent the number in words.</param>
        /// <param name="number">The number to convert, passed by reference.</param>
        /// <param name="gender">The grammatical gender to use for the conversion.</param>
        /// <param name="pluralize">Indicates whether the number should be pluralized.</param>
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
        /// Gets the word representation of the tens place for a given number.
        /// </summary>
        /// <param name="tens">The tens value to convert to words.</param>
        /// <returns>The word representation of the tens place.</returns>
        protected override string GetTens(long tens)
        {
            if (tens == 8)
            {
                return "quatre-vingt";
            }

            return base.GetTens(tens);
        }
    }
}