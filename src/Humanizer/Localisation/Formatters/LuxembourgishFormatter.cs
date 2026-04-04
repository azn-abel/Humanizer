namespace Humanizer
{
    /// <summary>
    /// Provides localization formatting for the Luxembourgish language.
    /// </summary>
    class LuxembourgishFormatter : DefaultFormatter
    {
        private const string DualPostfix = "_Dual";

        // https://lb.wikipedia.org/wiki/Eifeler_Reegel
        private const char EifelerRuleSuffix = 'n';

#if NET8_0_OR_GREATER
        private static readonly SearchValues<char> EifelerRuleCharacters = SearchValues.Create("unitedzohay");
#else
        private const string EifelerRuleCharacters = "unitedzohay";
#endif

        /// <summary>
        /// Humanizes a data unit based on the specified count and format options.
        /// </summary>
        /// <param name="dataUnit">The data unit to humanize.</param>
        /// <param name="count">The count of the data unit.</param>
        /// <param name="toSymbol">Indicates whether to convert to symbol.</param>
        /// <returns>A humanized string representation of the data unit.</returns>
        public override string DataUnitHumanize(DataUnit dataUnit, double count, bool toSymbol = true) =>
            base
                .DataUnitHumanize(dataUnit, count, toSymbol)
                .TrimEnd('s');

        /// <summary>
        /// Applies the Eifeler rule to the specified word.
        /// </summary>
        /// <param name="word">The word to apply the Eifeler rule to.</param>
        /// <returns>The word after applying the Eifeler rule.</returns>
        public static string ApplyEifelerRule(string word)
            => word.TrimEnd(EifelerRuleSuffix);

        /// <summary>
        /// Checks for and applies the Eifeler rule based on the next word.
        /// </summary>
        /// <param name="word">The current word.</param>
        /// <param name="nextWord">The next word to check against.</param>
        /// <returns>The original word or the word after applying the Eifeler rule.</returns>
        public static string CheckForAndApplyEifelerRule(string word, string nextWord)
            => DoesEifelerRuleApply(nextWord.AsSpan())
                ? word.TrimEnd(EifelerRuleSuffix)
                : word;

        /// <summary>
        /// Determines if the Eifeler rule applies based on the next word.
        /// </summary>
        /// <param name="nextWord">The next word as a character span.</param>
        /// <returns><c>true</c> if the Eifeler rule applies; otherwise, <c>false</c>.</returns>
        public static bool DoesEifelerRuleApply(CharSpan nextWord)
            => !nextWord.IsWhiteSpace()
               && !EifelerRuleCharacters.Contains(nextWord[0]);

        /// <summary>
        /// Formats the specified time unit into a localized string.
        /// </summary>
        /// <param name="unit">The time unit to format.</param>
        /// <param name="resourceKey">The resource key for localization.</param>
        /// <param name="number">The number associated with the time unit.</param>
        /// <param name="toWords">Indicates whether to convert the number to words.</param>
        /// <returns>A formatted string representation of the time unit.</returns>
        protected override string Format(TimeUnit unit, string resourceKey, int number, bool toWords = false)
        {
            var resourceString = Resources.GetResource(GetResourceKey(resourceKey, number), Culture);
            var numberAsWord = number.ToWords(GetUnitGender(unit), Culture);

            return string.Format(resourceString,
                toWords ? numberAsWord : number,
                DoesEifelerRuleApply(numberAsWord.AsSpan()) ? "" : EifelerRuleSuffix);
        }

        /// <summary>
        /// Gets the resource key based on the specified resource key and number.
        /// </summary>
        /// <param name="resourceKey">The original resource key.</param>
        /// <param name="number">The number to check for special cases.</param>
        /// <returns>The modified resource key if applicable; otherwise, the original resource key.</returns>
        protected override string GetResourceKey(string resourceKey, int number)
        {
            if (number == 2 &&
                resourceKey is "DateHumanize_MultipleDaysAgo" or "DateHumanize_MultipleDaysFromNow")
            {
                return resourceKey + DualPostfix;
            }

            return resourceKey;
        }

        /// <summary>
        /// Gets the grammatical gender for the specified time unit.
        /// </summary>
        /// <param name="unit">The time unit to determine the gender for.</param>
        /// <returns>The grammatical gender of the time unit.</returns>
        private static GrammaticalGender GetUnitGender(TimeUnit unit) =>
            unit switch
            {
                TimeUnit.Day or TimeUnit.Month or TimeUnit.Year => GrammaticalGender.Masculine,
                _ => GrammaticalGender.Feminine
            };
    }
}