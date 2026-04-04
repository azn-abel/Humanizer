namespace Humanizer;

/// <summary>
/// A static class that provides functionality to detect the grammatical number form in Lithuanian based on a given number.
/// </summary>
static class LithuanianNumberFormDetector
{
    /// <summary>
    /// Detects the Lithuanian number form for a given number.
    /// </summary>
    /// <param name="number">The number to analyze for grammatical number form.</param>
    /// <returns>
    /// The detected <see cref="LithuanianNumberForm"/> which can be Singular, Plural, or GenitivePlural.
    /// </returns>
    /// <remarks>
    /// The method uses the rules of Lithuanian grammar to determine the appropriate number form.
    /// </remarks>
    public static LithuanianNumberForm Detect(long number)
    {
        var tens = number % 100 / 10;
        var units = number % 10;

        if (tens == 1 || units == 0) // 10-19, 20, 30, 40 ... 100, 110 ..
        {
            return LithuanianNumberForm.GenitivePlural;
        }

        if (units == 1) // 1, 21, 31, 41 ... 91, 101, 121 ...
        {
            return LithuanianNumberForm.Singular;
        }

        // 2-9, 22-29, 32 ...
        return LithuanianNumberForm.Plural;
    }
}