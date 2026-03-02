namespace Humanizer;

/// <summary>
/// A container for exceptions to simple pluralization/singularization rules.
/// Vocabularies.Default contains an extensive list of rules for US English.
/// At this time, multiple vocabularies and removing existing rules are not supported.
/// </summary>
public partial class Vocabulary
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Vocabulary"/> class.
    /// </summary>
    internal Vocabulary()
    {
    }

    /// <summary>
    /// A list of pluralization rules.
    /// </summary>
    readonly List<Rule> plurals = [];

    /// <summary>
    /// A list of singularization rules.
    /// </summary>
    readonly List<Rule> singulars = [];

    /// <summary>
    /// A set of uncountable words that will be ignored when plurality is changed.
    /// </summary>
    readonly HashSet<string> uncountables = new(StringComparer.CurrentCultureIgnoreCase);

    private const string LetterSPattern = "^([sS])[sS]*$";

#if NET7_0_OR_GREATER
    [GeneratedRegex(LetterSPattern)]
    private static partial Regex LetterSRegexGenerated();
    
    /// <summary>
    /// Gets the generated regex for matching the letter 's'.
    /// </summary>
    /// <returns>A <see cref="Regex"/> instance for matching the letter 's'.</returns>
    private static Regex LetterSRegex() => LetterSRegexGenerated();
#else
    /// <summary>
    /// A compiled regex for matching the letter 's'.
    /// </summary>
    private static readonly Regex LetterSRegexField = new(LetterSPattern, RegexOptions.Compiled);

    /// <summary>
    /// Gets the regex for matching the letter 's'.
    /// </summary>
    /// <returns>A <see cref="Regex"/> instance for matching the letter 's'.</returns>
    private static Regex LetterSRegex() => LetterSRegexField;
#endif

    /// <summary>
    /// Adds a word to the vocabulary which cannot easily be pluralized/singularized by RegEx, e.g. "person" and "people".
    /// </summary>
    /// <param name="singular">The singular form of the irregular word, e.g. "person".</param>
    /// <param name="plural">The plural form of the irregular word, e.g. "people".</param>
    /// <param name="matchEnding">True to match these words on their own as well as at the end of longer words. False, otherwise.</param>
    public void AddIrregular(string singular, string plural, bool matchEnding = true)
    {
        if (matchEnding)
        {
            var singularSubstring = singular[1..];
            var pluralSubString = plural[1..];
            AddPlural($"({singular[0]}){singularSubstring}$", $"$1{pluralSubString}");
            AddSingular($"({plural[0]}){pluralSubString}$", $"$1{singularSubstring}");
        }
        else
        {
            AddPlural($"^{singular}$", plural);
            AddSingular($"^{plural}$", singular);
        }
    }

    /// <summary>
    /// Adds an uncountable word to the vocabulary, e.g. "fish". Will be ignored when plurality is changed.
    /// </summary>
    /// <param name="word">Word to be added to the list of uncountables.</param>
    public void AddUncountable(string word) =>
        uncountables.Add(word);

    /// <summary>
    /// Adds a rule to the vocabulary that does not follow trivial rules for pluralization, e.g. "bus" -> "buses".
    /// </summary>
    /// <param name="rule">RegEx to be matched, case insensitive, e.g. "(bus)es$".</param>
    /// <param name="replacement">RegEx replacement, e.g. "$1".</param>
    public void AddPlural(string rule, string replacement) =>
        plurals.Add(new(rule, replacement));

    /// <summary>
    /// Adds a rule to the vocabulary that does not follow trivial rules for singularization, e.g. "vertices/indices -> "vertex/index".
    /// </summary>
    /// <param name="rule">RegEx to be matched, case insensitive, e.g. "(vert|ind)ices$".</param>
    /// <param name="replacement">RegEx replacement, e.g. "$1ex".</param>
    public void AddSingular(string rule, string replacement) =>
        singulars.Add(new(rule, replacement));

    /// <summary>
    /// Pluralizes the provided input considering irregular words.
    /// </summary>
    /// <param name="word">Word to be pluralized.</param>
    /// <param name="inputIsKnownToBeSingular">Normally you call Pluralize on singular words; but if you're unsure call it with false.</param>
    /// <returns>The pluralized form of the word, or null if the input is null.</returns>
    [return: NotNullIfNotNull(nameof(word))]
    public string? Pluralize(string? word, bool inputIsKnownToBeSingular = true)
    {
        if (word == null)
        {
            return null;
        }

        var s = LetterS(word);
        if (s != null)
        {
            return s + "s";
        }

        var result = ApplyRules(plurals, word, false);

        if (inputIsKnownToBeSingular)
        {
            return result ?? word;
        }

        var asSingular = ApplyRules(singulars, word, false);
        var asSingularAsPlural = ApplyRules(plurals, asSingular, false);
        if (asSingular != null &&
            asSingular != word &&
            asSingular + "s" != word &&
            asSingularAsPlural == word &&
            result != word)
        {
            return word;
        }

        return result!;
    }

    /// <summary>
    /// Singularizes the provided input considering irregular words.
    /// </summary>
    /// <param name="word">Word to be singularized.</param>
    /// <param name="inputIsKnownToBePlural">Normally you call Singularize on plural words; but if you're unsure call it with false.</param>
    /// <param name="skipSimpleWords">Skip singularizing single words that have an 's' on the end.</param>
    /// <returns>The singularized form of the word, or null if the input is null.</returns>
    [return: NotNullIfNotNull(nameof(word))]
    public string? Singularize(string? word, bool inputIsKnownToBePlural = true, bool skipSimpleWords = false)
    {
        if (word == null)
        {
            return null;
        }
        var s = LetterS(word);
        if (s != null)
        {
            return s;
        }

        var result = ApplyRules(singulars, word, skipSimpleWords);

        if (inputIsKnownToBePlural)
        {
            return result ?? word;
        }

        // the Plurality is unknown so we should check all possibilities
        var asPlural = ApplyRules(plurals, word, false);
        if (asPlural == word ||
            word + "s" == asPlural)
        {
            return result ?? word;
        }

        var asPluralAsSingular = ApplyRules(singulars, asPlural, false);
        if (asPluralAsSingular != word ||
            result == word)
        {
            return result ?? word;
        }

        return word;
    }

    /// <summary>
    /// Applies the specified rules to the given word.
    /// </summary>
    /// <param name="rules">The list of rules to apply.</param>
    /// <param name="word">The word to which the rules will be applied.</param>
    /// <param name="skipFirstRule">Indicates whether to skip the first rule.</param>
    /// <returns>The modified word, or null if no rules matched.</returns>
    string? ApplyRules(IList<Rule> rules, string? word, bool skipFirstRule)
    {
        if (word == null)
        {
            return null;
        }

        if (word.Length < 1)
        {
            return word;
        }

        if (IsUncountable(word))
        {
            return word;
        }

        var result = word;
        var end = skipFirstRule ? 1 : 0;
        for (var i = rules.Count - 1; i >= end; i--)
        {
            if ((result = rules[i].Apply(word)) != null)
            {
                break;
            }
        }

        if (result == null)
        {
            return null;
        }

        return MatchUpperCase(word, result);
    }

    /// <summary>
    /// Determines whether the specified word is uncountable.
    /// </summary>
    /// <param name="word">The word to check.</param>
    /// <returns>True if the word is uncountable; otherwise, false.</returns>
    bool IsUncountable(string word) =>
        uncountables.Contains(word);

    /// <summary>
    /// Matches the case of the original word with the replacement.
    /// </summary>
    /// <param name="word">The original word.</param>
    /// <param name="replacement">The replacement word.</param>
    /// <returns>The replacement word with the same case as the original word.</returns>
    static string MatchUpperCase(string word, string replacement) =>
        char.IsUpper(word[0]) &&
        char.IsLower(replacement[0]) ? StringHumanizeExtensions.Concat(char.ToUpper(replacement[0]), replacement.AsSpan(1)) : replacement;

    /// <summary>
    /// If the word is the letter s, singular or plural, return the letter s singular.
    /// </summary>
    /// <param name="word">The word to check.</param>
    /// <returns>The letter 's' if the word matches; otherwise, null.</returns>
    static string? LetterS(string word)
    {
        var s = LetterSRegex().Match(word);
        return s.Groups.Count > 1 ? s.Groups[1].Value : null;
    }

    /// <summary>
    /// Represents a rule for pluralization or singularization.
    /// </summary>
    class Rule
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Rule"/> class.
        /// </summary>
        /// <param name="pattern">The regex pattern for the rule.</param>
        /// <param name="replacement">The replacement string for the rule.</param>
        public Rule(string pattern, string replacement)
        {
            readonly Regex regex = new(pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled);
        }

        /// <summary>
        /// Applies the rule to the specified word.
        /// </summary>
        /// <param name="word">The word to apply the rule to.</param>
        /// <returns>The modified word, or null if the rule does not match.</returns>
        public string? Apply(string word)
        {
            if (!regex.IsMatch(word))
            {
                return null;
            }

            return regex.Replace(word, replacement);
        }
    }
}