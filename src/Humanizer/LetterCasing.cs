namespace Humanizer;

/// <summary>
/// Options for specifying the desired letter casing for the output string
/// </summary>
public enum LetterCasing
{
    /// <summary>
    /// Transforms the input string to title case.
    /// Example: SomeString -> Some String
    /// </summary>
    Title,
    
    /// <summary>
    /// Transforms the input string to all uppercase letters.
    /// Example: SomeString -> SOME STRING
    /// </summary>
    AllCaps,
    
    /// <summary>
    /// Transforms the input string to all lowercase letters.
    /// Example: SomeString -> some string
    /// </summary>
    LowerCase,
    
    /// <summary>
    /// Transforms the input string to sentence case.
    /// Example: SomeString -> Some string
    /// </summary>
    Sentence,
}