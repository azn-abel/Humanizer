namespace Humanizer;

/// <summary>
/// Provides functionality to transform strings to title case based on cultural conventions.
/// </summary>
partial class ToTitleCase : ICulturedStringTransformer
{
    /// <summary>
    /// Transforms the specified input string to title case using the current culture.
    /// </summary>
    /// <param name="input">The input string to transform.</param>
    /// <returns>The transformed string in title case.</returns>
    public string Transform(string input) =>
        Transform(input, CultureInfo.CurrentCulture);

    private const string WordPattern = @"(\w|[^\u0000-\u007F])+'?\w*";

#if NET7_0_OR_GREATER
    [GeneratedRegex(WordPattern)]
    private static partial Regex WordRegexGenerated();
    
    /// <summary>
    /// Gets the generated regex for matching words.
    /// </summary>
    /// <returns>A <see cref="Regex"/> instance for word matching.</returns>
    private static Regex WordRegex() => WordRegexGenerated();
#else
    private static readonly Regex WordRegexDefinition = new(WordPattern, RegexOptions.Compiled);

    /// <summary>
    /// Gets the compiled regex for matching words.
    /// </summary>
    /// <returns>A <see cref="Regex"/> instance for word matching.</returns>
    private static Regex WordRegex() => WordRegexDefinition;
#endif

    /// <summary>
    /// Transforms the specified input string to title case using the specified culture.
    /// </summary>
    /// <param name="input">The input string to transform.</param>
    /// <param name="culture">The culture to use for the transformation.</param>
    /// <returns>The transformed string in title case.</returns>
    public string Transform(string input, CultureInfo culture)
    {
        var matches = WordRegex().Matches(input);
        var builder = new StringBuilder(input);
        var textInfo = culture.TextInfo;
        foreach (Match word in matches)
        {
            var value = word.Value;
            if (AllCapitals(value) || IsArticleOrConjunctionOrPreposition(value))
            {
                continue;
            }

            builder[word.Index] = textInfo.ToUpper(value[0]);
            Overwrite(builder, word.Index + 1, textInfo.ToLower(value[1..]));
        }

        return builder.ToString();
    }

    /// <summary>
    /// Overwrites a portion of the <see cref="StringBuilder"/> with the specified replacement string.
    /// </summary>
    /// <param name="builder">The <see cref="StringBuilder"/> to modify.</param>
    /// <param name="index">The starting index to overwrite.</param>
    /// <param name="replacement">The string to replace with.</param>
    static void Overwrite(StringBuilder builder, int index, string replacement)
    {
        // Directly overwrite characters instead of Remove + Insert
        for (var i = 0; i < replacement.Length; i++)
        {
            builder[index + i] = replacement[i];
        }
    }

    /// <summary>
    /// Determines whether the specified string consists entirely of uppercase characters.
    /// </summary>
    /// <param name="input">The input string to check.</param>
    /// <returns><c>true</c> if the input string is all uppercase; otherwise, <c>false</c>.</returns>
    static bool AllCapitals(string input)
    {
        foreach (var ch in input)
        {
            if (!char.IsUpper(ch))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Determines whether the specified word is an article, conjunction, or preposition.
    /// </summary>
    /// <param name="word">The word to check.</param>
    /// <returns><c>true</c> if the word is an article, conjunction, or preposition; otherwise, <c>false</c>.</returns>
    private static bool IsArticleOrConjunctionOrPreposition(string word) =>
        word is

            // articles
            "a" or "an" or "the" or

            // conjunctions
            "and" or "as" or "but" or "if" or "nor" or "or" or "so" or "yet" or

            // prepositions
            "as" or "at" or "by" or "for" or "in" or "of" or "off" or "on" or "to" or "up" or "via";
}