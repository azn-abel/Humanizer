namespace Humanizer;

/// <summary>
/// Provides localization formatting for the Lithuanian language.
/// </summary>
class LithuanianFormatter : DefaultFormatter
{
    private static readonly HashSet<string> KeysWithoutNumberForms = new HashSet<string> { "TimeSpanHumanize_Zero", "DateHumanize_Now" };

    /// <summary>
    /// Initializes a new instance of the <see cref="LithuanianFormatter"/> class.
    /// </summary>
    /// <param name="culture">The culture information associated with the formatter.</param>
    public LithuanianFormatter(CultureInfo culture) : base(culture) { }

    /// <summary>
    /// Gets the resource key based on the provided resource key and number.
    /// </summary>
    /// <param name="resourceKey">The resource key to format.</param>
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
    /// Gets the suffix for the given grammatical number form.
    /// </summary>
    /// <param name="form">The grammatical number form.</param>
    /// <returns>The corresponding suffix for the grammatical number form.</returns>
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

        return string.Empty;
    }
}