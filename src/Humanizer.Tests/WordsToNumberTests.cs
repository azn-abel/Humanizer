namespace Humanizer.Tests;

/// <summary>
/// Tests for converting words to numbers in the US culture.
/// </summary>
[UseCulture("en-US")]
public class WordsToNumberTests_US
{
    /// <summary>
    /// Tests the conversion of words to numbers for valid inputs in US culture.
    /// </summary>
    /// <param name="words">The words representing a number.</param>
    /// <param name="expectedNumber">The expected numeric value.</param>
    public void ToNumber_US(string words, int expectedNumber) => Assert.Equal(expectedNumber, words.ToNumber(CultureInfo.CurrentCulture));

    /// <summary>
    /// Tests the TryToNumber method for valid inputs in US culture.
    /// </summary>
    /// <param name="words">The words representing a number.</param>
    /// <param name="expectedNumber">The expected numeric value.</param>
    /// <param name="expectedUnrecognizedWord">The expected unrecognized word, if any.</param>
    public void TryToNumber_ValidInput_US(string words, int expectedNumber, string? expectedUnrecognizedWord)
    {
        Assert.True(words.TryToNumber(out var parsedNumber, CultureInfo.CurrentCulture, out var unrecognizedWord));
        Assert.Equal(unrecognizedWord, expectedUnrecognizedWord);
        Assert.Equal(expectedNumber, parsedNumber);
    }

    /// <summary>
    /// Tests the TryToNumber method for invalid inputs in US culture.
    /// </summary>
    /// <param name="words">The words representing a number.</param>
    /// <param name="expectedNumber">The expected numeric value, which should be 0 for invalid inputs.</param>
    /// <param name="expectedUnrecognizedWord">The expected unrecognized word, if any.</param>
    public void TryToNumber_InvalidInput_US(string words, int expectedNumber, string? expectedUnrecognizedWord)
    {
        Assert.False(words.TryToNumber(out var parsedNumber, CultureInfo.CurrentCulture, out var unrecognizedWord));
        Assert.Equal(unrecognizedWord, expectedUnrecognizedWord);
        Assert.Equal(expectedNumber, parsedNumber);
    }
}

/// <summary>
/// Tests for converting words to numbers in the GB culture.
/// </summary>
[UseCulture("en-GB")]
public class WordsToNumberTests_GB
{
    /// <summary>
    /// Tests the TryToNumber method for valid inputs in GB culture.
    /// </summary>
    /// <param name="words">The words representing a number.</param>
    /// <param name="expectedNumber">The expected numeric value.</param>
    /// <param name="expectedUnrecognizedWord">The expected unrecognized word, if any.</param>
    public void TryToNumber_ValidInput_GB(string words, int expectedNumber, string? expectedUnrecognizedWord)
    {
        Assert.True(words.TryToNumber(out var parsedNumber, CultureInfo.CurrentCulture, out var unrecognizedWord));
        Assert.Equal(unrecognizedWord, expectedUnrecognizedWord);
        Assert.Equal(expectedNumber, parsedNumber);
    }

    /// <summary>
    /// Tests the TryToNumber method for invalid inputs in GB culture.
    /// </summary>
    /// <param name="words">The words representing a number.</param>
    /// <param name="expectedNumber">The expected numeric value, which should be 0 for invalid inputs.</param>
    /// <param name="expectedUnrecognizedWord">The expected unrecognized word, if any.</param>
    public void TryToNumber_InvalidInput_GB(string words, int expectedNumber, string? expectedUnrecognizedWord)
    {
        Assert.False(words.TryToNumber(out var parsedNumber, CultureInfo.CurrentCulture, out var unrecognizedWord));
        Assert.Equal(unrecognizedWord, expectedUnrecognizedWord);
        Assert.Equal(expectedNumber, parsedNumber);
    }
}

/// <summary>
/// Tests for handling non-English words in number conversion.
/// </summary>
public class WordsToNumberTests_NonEnglish
{
    /// <summary>
    /// Tests that an exception is thrown for non-English words.
    /// </summary>
    /// <param name="cultureName">The culture name for the test.</param>
    /// <param name="word">The non-English word to test.</param>
    /// <exception cref="NotSupportedException">Thrown when the culture is not supported.</exception>
    public void ThrowsForNonEnglishWords(string cultureName, string word)
    {
        var culture = new CultureInfo(cultureName);
        var ex = Assert.Throws<NotSupportedException>(() =>
            word.ToNumber(culture));

        Assert.Contains($"'{culture.TwoLetterISOLanguageName}'", ex.Message);
    }
}