namespace Humanizer;

/// <summary>
/// Provides methods to obtain different types of truncators.
/// </summary>
public static class Truncator
{
    /// <summary>
    /// Gets a truncator that truncates text to a fixed length.
    /// </summary>
    public static ITruncator FixedLength { get; } = new FixedLengthTruncator();

    /// <summary>
    /// Gets a truncator that truncates text to a fixed number of characters.
    /// </summary>
    public static ITruncator FixedNumberOfCharacters { get; } = new FixedNumberOfCharactersTruncator();

    /// <summary>
    /// Gets a truncator that truncates text to a fixed number of words.
    /// </summary>
    public static ITruncator FixedNumberOfWords { get; } = new FixedNumberOfWordsTruncator();

    /// <summary>
    /// Gets a truncator that dynamically truncates text while preserving whole words.
    /// </summary>
    public static ITruncator DynamicLengthAndPreserveWords { get; } = new DynamicLengthAndPreserveWordsTruncator();

    /// <summary>
    /// Gets a truncator that dynamically truncates text to a fixed number of characters while preserving whole words.
    /// </summary>
    public static ITruncator DynamicNumberOfCharactersAndPreserveWords { get; } = new DynamicNumberOfCharactersAndPreserveWordsTruncator();
}