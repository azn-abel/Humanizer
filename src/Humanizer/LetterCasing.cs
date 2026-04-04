namespace Humanizer;

/// <summary>
/// Options for specifying the desired letter casing for the output string.
/// </summary>
public enum LetterCasing
{
    /// <summary>
    /// Converts the input string to title case (e.g., SomeString -> Some String).
    /// </summary>
    Title,
    
    /// <summary>
    /// Converts the input string to all uppercase letters (e.g., SomeString -> SOME STRING).
    /// </summary>
    AllCaps,
    
    /// <summary>
    /// Converts the input string to all lowercase letters (e.g., SomeString -> some string).
    /// </summary>
    LowerCase,
    
    /// <summary>
    /// Converts the input string to sentence case (e.g., SomeString -> Some string).
    /// </summary>
    Sentence,
}