namespace Humanizer;

/// <summary>
/// Formatter for French localization.
/// </summary>
class FrenchFormatter(CultureInfo culture) :
    DefaultFormatter(culture)
{
    const string DualPostfix = "_Dual";

    /// <summary>
    /// Gets the resource key based on the provided resource key and number.
    /// </summary>
    /// <param name="resourceKey">The resource key to format.</param>
    /// <param name="number">The number to determine the appropriate resource key.</param>
    /// <returns>The formatted resource key.</returns>
    /// <remarks>
    /// If the number is 2 and the resource key is either "DateHumanize_MultipleDaysAgo" or "DateHumanize_MultipleDaysFromNow",
    /// the method appends "_Dual" to the resource key. If the number is 0 and the resource key starts with "TimeSpanHumanize_Multiple",
    /// it appends "_Singular" to the resource key. Otherwise, it returns the original resource key.
    /// </remarks>
    protected override string GetResourceKey(string resourceKey, int number)
    {
        if (number == 2 && resourceKey is "DateHumanize_MultipleDaysAgo" or "DateHumanize_MultipleDaysFromNow")
        {
            return resourceKey + DualPostfix;
        }

        if (number == 0 && resourceKey.StartsWith("TimeSpanHumanize_Multiple"))
        {
            return resourceKey + "_Singular";
        }

        return resourceKey;
    }
}