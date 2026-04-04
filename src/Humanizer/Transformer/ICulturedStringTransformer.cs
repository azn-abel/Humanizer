namespace Humanizer;

/// <summary>
/// Can transform a string with the given culture.
/// </summary>
public interface ICulturedStringTransformer : IStringTransformer
{
    /// <summary>
    /// Transforms the input string based on the specified culture.
    /// </summary>
    /// <param name="input">The string to be transformed.</param>
    /// <param name="culture">The culture information that dictates the transformation rules.</param>
    /// <returns>The transformed string.</returns>
    string Transform(string input, CultureInfo culture);
}