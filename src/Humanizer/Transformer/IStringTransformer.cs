namespace Humanizer;

/// <summary>
/// Defines a contract for transforming strings.
/// </summary>
public interface IStringTransformer
{
    /// <summary>
    /// Transforms the specified input string.
    /// </summary>
    /// <param name="input">The string to be transformed.</param>
    /// <returns>The transformed string.</returns>
    string Transform(string input);
}