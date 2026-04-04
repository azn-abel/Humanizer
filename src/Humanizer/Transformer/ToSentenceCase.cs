namespace Humanizer;

/// <summary>
/// Transforms a string to sentence case based on the specified culture.
/// </summary>
class ToSentenceCase : ICulturedStringTransformer
{
    /// <summary>
    /// Transforms the input string to sentence case using the current culture.
    /// </summary>
    /// <param name="input">The input string to transform.</param>
    /// <returns>The transformed string in sentence case.</returns>
    public string Transform(string input) =>
        Transform(input, CultureInfo.CurrentCulture);

    /// <summary>
    /// Transforms the input string to sentence case using the specified culture.
    /// </summary>
    /// <param name="input">The input string to transform.</param>
    /// <param name="culture">The culture to use for the transformation.</param>
    /// <returns>The transformed string in sentence case.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the input string is null.</exception>
    public string Transform(string input, CultureInfo culture)
    {
        if (input.Length >= 1)
        {
            if (char.IsUpper(input[0]))
            {
                return input;
            }

            return StringHumanizeExtensions.Concat(culture.TextInfo.ToUpper(input[0]), input.AsSpan(1));
        }

        return culture.TextInfo.ToUpper(input);
    }
}