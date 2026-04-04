namespace Humanizer;

/// <summary>
/// Provides formatting for Russian language localization.
/// </summary>
class RussianFormatter(CultureInfo culture) :
    DefaultFormatter(culture)
{
    /// <inheritdoc />
    /// <summary>
    /// Humanizes a data unit based on the count and returns a string representation.
    /// </summary>
    /// <param name="dataUnit">The data unit to be humanized.</param>
    /// <param name="count">The count associated with the data unit.</param>
    /// <param name="toSymbol">Indicates whether to convert to symbol.</param>
    /// <returns>A humanized string representation of the data unit.</returns>
    public override string DataUnitHumanize(DataUnit dataUnit, double count, bool toSymbol = true) =>
        base.DataUnitHumanize(dataUnit, count, toSymbol).TrimEnd('s');

    /// <summary>
    /// Retrieves the resource key based on the grammatical number.
    /// </summary>
    /// <param name="resourceKey">The base resource key.</param>
    /// <param name="number">The number to determine the grammatical form.</param>
    /// <returns>The resource key modified according to the grammatical number.</returns>
    protected override string GetResourceKey(string resourceKey, int number)
    {
        var grammaticalNumber = RussianGrammaticalNumberDetector.Detect(number);
        return grammaticalNumber switch
        {
            RussianGrammaticalNumber.Singular => resourceKey + "_Singular",
            RussianGrammaticalNumber.Paucal => resourceKey + "_Paucal",
            _ => resourceKey
        };
    }

    /// <summary>
    /// Converts a number to its word representation based on the time unit and culture.
    /// </summary>
    /// <param name="unit">The time unit to be converted.</param>
    /// <param name="number">The number to convert to words.</param>
    /// <param name="culture">The culture information for localization.</param>
    /// <returns>The word representation of the number.</returns>
    protected override string NumberToWords(TimeUnit unit, int number, CultureInfo culture) =>
        number.ToWords(GetUnitGender(unit), culture);

    /// <summary>
    /// Determines the grammatical gender of a time unit.
    /// </summary>
    /// <param name="unit">The time unit to determine the gender for.</param>
    /// <returns>The grammatical gender of the specified time unit.</returns>
    static GrammaticalGender GetUnitGender(TimeUnit unit) =>
        unit switch
        {
            TimeUnit.Hour or TimeUnit.Day or TimeUnit.Month or TimeUnit.Year => GrammaticalGender.Masculine,
            _ => GrammaticalGender.Feminine
        };
}