namespace Humanizer;

/// <summary>
/// A static class that provides methods to detect the grammatical number in Russian based on a given number.
/// </summary>
static class RussianGrammaticalNumberDetector
{
    /// <summary>
    /// Detects the grammatical number (Singular, Paucal, or Plural) for the specified number.
    /// </summary>
    /// <param name="number">The number to evaluate for grammatical number detection.</param>
    /// <returns>
    /// A <see cref="RussianGrammaticalNumber"/> value representing the detected grammatical number.
    /// </returns>
    /// <remarks>
    /// The method uses the rules of Russian grammar to determine the correct form based on the last digits of the number.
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