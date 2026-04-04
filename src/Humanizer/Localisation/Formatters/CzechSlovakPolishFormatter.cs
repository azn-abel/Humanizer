namespace Humanizer;

/// <summary>
/// Provides localization formatting for Czech, Slovak, and Polish languages.
/// </summary>
class CzechSlovakPolishFormatter(CultureInfo culture) :
    DefaultFormatter(culture)
{
    /// <summary>
    /// The postfix used for paucal forms in localization.
    /// </summary>
    const string PaucalPostfix = "_Paucal";

    /// <summary>
    /// Gets the resource key based on the provided resource key and number.
    /// </summary>
    /// <param name="resourceKey">The base resource key to format.</param>
    /// <param name="number">The number to determine the appropriate resource key.</param>
    /// <returns>
    /// The formatted resource key, which may include a paucal postfix if the number is between 2 and 4.
    /// </returns>
    protected override string GetResourceKey(string resourceKey, int number)
    {
        if (number is > 1 and < 5)
        {
            return resourceKey + PaucalPostfix;
        }

        return resourceKey;
    }
}