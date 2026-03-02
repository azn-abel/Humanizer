namespace Humanizer;

/// <summary>
/// Can transform a string with the given culture
/// </summary>
public interface ICulturedStringTransformer : IStringTransformer
{
    /// <summary>
    /// Transform the input
    /// </summary>
    /// <param name="input">String to be transformed</param>
    /// <param name="culture">The culture information to use for the transformation</param>
    /// <returns>The transformed string</returns>
    /// <exception cref="ArgumentNullException">Thrown when input or culture is null</exception>
    string Transform(string input, CultureInfo culture);
}