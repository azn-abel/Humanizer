namespace ca
{
    /// <summary>
    /// Contains unit tests for converting numbers to words in the feminine form for the Catalan language.
    /// </summary>
    [UseCulture("ca")]
    public class NumberToWordsFeminineTests
    {
        /// <summary>
        /// Tests the conversion of a number to its corresponding words in the feminine form.
        /// </summary>
        /// <param name="number">The number to convert to words.</param>
        /// <param name="expected">The expected string representation of the number in words.</param>
        [Theory]
        [InlineData(1, "una")]
        [InlineData(21, "vint-i-una")]
        [InlineData(31, "trenta-una")]
        [InlineData(81, "vuitanta-una")]
        [InlineData(500, "cinc-centes")]
        [InlineData(701, "set-centes una")]
        [InlineData(3500, "tres mil cinc-centes")]
        [InlineData(200121, "dues-centes mil cent vint-i-una")]
        [InlineData(200000121, "dos-cents milions cent vint-i-una")]
        [InlineData(1000001, "un milió una")]
        public void ToWords(int number, string expected) =>
            Assert.Equal(expected, number.ToWords(GrammaticalGender.Feminine));
    }
}