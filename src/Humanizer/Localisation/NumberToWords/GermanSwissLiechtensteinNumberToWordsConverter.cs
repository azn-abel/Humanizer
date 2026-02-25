namespace Humanizer;

/// <summary>
/// Converts numbers to their German words representation specifically for Swiss and Liechtenstein dialects.
/// </summary>
class GermanSwissLiechtensteinNumberToWordsConverter : GermanNumberToWordsConverterBase
{
    /// <summary>
    /// Gets the German words representation of the tens place for a given number.
    /// </summary>
    /// <param name="tens">The tens place value to convert.</param>
    /// <returns>The German words representation of the tens place.</returns>
    protected override string GetTens(long tens)
    {
        if (tens == 3)
        {
            return "dreissig";
        }

        return base.GetTens(tens);
    }
}