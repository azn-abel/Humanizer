namespace Humanizer;

/// <summary>
/// Transforms a string to its lowercase representation based on the specified culture.
/// </summary>
class ToLowerCase : ICulturedStringTransformer
{
    /// <summary>
    /// Transforms the specified input string to lowercase using the current culture.
    /// </summary>
    /// <param name="input">The input string to transform.</param>
    /// <returns>The lowercase representation of the input string.</returns>
    public string Transform(string input) =>
        Transform(input, CultureInfo.CurrentCulture);

    /// <summary>
    /// Transforms the specified input string to lowercase using the specified culture.
    /// </summary>
    /// <param name="input">The input string to transform.</param>
    /// <param name="culture">The culture to use for the transformation.</param>
    /// <returns>The lowercase representation of the input string based on the specified culture.</returns>
    public string Transform(string input, CultureInfo culture)
    {
        return culture.TextInfo.ToLower(input);
    }
}