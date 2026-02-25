namespace Humanizer;

/// <summary>
/// Transforms a string to lower case based on the specified culture.
/// </summary>
class ToLowerCase : ICulturedStringTransformer
{
    /// <summary>
    /// Transforms the input string to lower case using the current culture.
    /// </summary>
    /// <param name="input">The string to be transformed.</param>
    /// <returns>The input string converted to lower case.</returns>
    public string Transform(string input) =>
        Transform(input, CultureInfo.CurrentCulture);

    /// <summary>
    /// Transforms the input string to lower case using the specified culture.
    /// </summary>
    /// <param name="input">The string to be transformed.</param>
    /// <param name="culture">The culture to use for the transformation.</param>
    /// <returns>The input string converted to lower case based on the specified culture.</returns>
    public string Transform(string input, CultureInfo culture)
    {
        return culture.TextInfo.ToLower(input);
    }
}