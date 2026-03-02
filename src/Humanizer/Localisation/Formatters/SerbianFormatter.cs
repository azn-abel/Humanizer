namespace Humanizer;

/// <summary>
/// Provides localization formatting for the Serbian language.
/// </summary>
class SerbianFormatter(CultureInfo culture) :
    DefaultFormatter(culture)
{
    const string PaucalPostfix = "_Paucal";

    /// <summary>
    /// Gets the resource key based on the provided resource key and number.
    /// </summary>
    /// <param name="resourceKey">The base resource key to format.</param>
    /// <param name="number">The number to determine the appropriate resource key.</param>
    /// <returns>The formatted resource key based on the number.</returns>
    protected override string GetResourceKey(string resourceKey, int number)
    {
        var mod10 = number % 10;
        if (mod10 is > 1 and < 5)
        {
            return resourceKey + PaucalPostfix;
        }

        return resourceKey;
    }
}