namespace Humanizer;

/// <summary>
/// A static class that provides methods to detect the grammatical number in Russian based on a given number.
/// </summary>
static class RussianGrammaticalNumberDetector
{
    /// <summary>
    /// Detects the grammatical number (Singular, Paucal, or Plural) for a given number in Russian.
    /// </summary>
    /// <param name="number">The number to analyze for grammatical number detection.</param>
    /// <returns>
    /// Returns <see cref="RussianGrammaticalNumber.Singular"/> if the number is singular,
    /// <see cref="RussianGrammaticalNumber.Paucal"/> if the number is paucal,
    /// and <see cref="RussianGrammaticalNumber.Plural"/> if the number is plural.
    /// </returns>
    /// <remarks>
    /// The method uses the rules of Russian grammar to determine the correct grammatical number.
    /// </remarks>
    public static RussianGrammaticalNumber Detect(long number)
    {
        var tens = number % 100 / 10;
        if (tens != 1)
        {
            var unity = number % 10;

            if (unity == 1) // 1, 21, 31, 41 ... 91, 101, 121 ...
            {
                return RussianGrammaticalNumber.Singular;
            }

            if (unity is > 1 and < 5) // 2, 3, 4, 22, 23, 24 ...
            {
                return RussianGrammaticalNumber.Paucal;
            }
        }

        return RussianGrammaticalNumber.Plural;
    }
}