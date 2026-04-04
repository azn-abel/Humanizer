namespace Humanizer;

/// <summary>
/// Converts numbers to their German words representation specifically for Swiss and Liechtenstein dialects.
/// </summary>
class GermanSwissLiechtensteinNumberToWordsConverter : GermanNumberToWordsConverterBase
{
    /// <summary>
    /// Gets the German words representation of the specified tens value.
    /// </summary>
    /// <param name="tens">The tens value to convert to words.</param>
    /// <returns>The German words representation of the tens value.</returns>
    protected override string GetTens(long tens)
    {
        if (tens == 3)
        {
            return "dreissig";
        }

        return base.GetTens(tens);
    }
}