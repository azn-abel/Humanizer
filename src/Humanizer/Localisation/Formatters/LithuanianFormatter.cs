namespace Humanizer;

/// <summary>
/// Provides localization formatting for the Lithuanian language.
/// </summary>
class LithuanianFormatter(CultureInfo culture) :
    DefaultFormatter(culture)
{
    private static readonly HashSet<string> KeysWithoutNumberForms = ["TimeSpanHumanize_Zero", "DateHumanize_Now"];

    /// <summary>
    /// Retrieves the resource key based on the provided resource key and number.
    /// </summary>
    /// <param name="resourceKey">The key of the resource to be formatted.</param>
    /// <param name="number">The number to determine the grammatical form.</param>
    /// <returns>The formatted resource key based on the grammatical number.</returns>
    protected override string GetResourceKey(string resourceKey, int number)
    {
        if (KeysWithoutNumberForms.Contains(resourceKey))
        {
            return resourceKey;
        }

        var grammaticalNumber = LithuanianNumberFormDetector.Detect(number);
        var suffix = GetSuffix(grammaticalNumber);
        return resourceKey + suffix;
    }

    /// <summary>
    /// Gets the suffix for the resource key based on the grammatical number form.
    /// </summary>
    /// <param name="form">The grammatical number form to determine the suffix.</param>
    /// <returns>The appropriate suffix for the given grammatical number form.</returns>
    static string GetSuffix(LithuanianNumberForm form)
    {
        if (form == LithuanianNumberForm.Singular)
        {
            return "_Singular";
        }

        if (form == LithuanianNumberForm.GenitivePlural)
        {
            return "_Plural";
        }

        return "";
    }
}