namespace Humanizer
{
    /// <summary>
    /// Converts numbers to their French Belgian word representation.
    /// </summary>
    class FrenchBelgianNumberToWordsConverter : FrenchNumberToWordsConverterBase
    {
        /// <summary>
        /// Collects the parts of the number representation for numbers under one hundred.
        /// </summary>
        /// <param name="parts">The list of string parts that will hold the number words.</param>
        /// <param name="number">The number to convert, passed by reference.</param>
        /// <param name="gender">The grammatical gender to use for the conversion.</param>
        /// <param name="pluralize">Indicates whether the number should be pluralized.</param>
        protected override void CollectPartsUnderAHundred(List<string> parts, ref long number, GrammaticalGender gender, bool pluralize)
        {
            if (number == 80)
            {
                parts.Add(pluralize ? "quatre-vingts" : "quatre-vingt");
            }
            else if (number == 81)
            {
                parts.Add(gender == GrammaticalGender.Feminine ? "quatre-vingt-une" : "quatre-vingt-un");
            }
            else
            {
                base.CollectPartsUnderAHundred(parts, ref number, gender, pluralize);
            }
        }

        /// <summary>
        /// Gets the word representation of the tens place for the given number.
        /// </summary>
        /// <param name="tens">The tens value to convert.</param>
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
}