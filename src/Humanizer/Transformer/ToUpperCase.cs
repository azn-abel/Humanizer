namespace Humanizer
{
    /// <summary>
    /// Transforms a string to uppercase based on the specified culture.
    /// </summary>
    class ToUpperCase : ICulturedStringTransformer
    {
        /// <summary>
        /// Transforms the specified input string to uppercase using the current culture.
        /// </summary>
        /// <param name="input">The input string to transform.</param>
        /// <returns>The input string converted to uppercase.</returns>
        public string Transform(string input) =>
            Transform(input, CultureInfo.CurrentCulture);

        /// <summary>
        /// Transforms the specified input string to uppercase using the specified culture.
        /// </summary>
        /// <param name="input">The input string to transform.</param>
        /// <param name="culture">The culture to use for the transformation.</param>
        /// <returns>The input string converted to uppercase based on the specified culture.</returns>
        public string Transform(string input, CultureInfo culture)
        {
            return culture.TextInfo.ToUpper(input);
        }
    }
}