namespace Humanizer;

/// <summary>
/// Provides localization formatting for the Icelandic language.
/// </summary>
class IcelandicFormatter(CultureInfo culture) :
    DefaultFormatter(culture)
{
    /// <summary>
    /// Humanizes a data unit to a string representation.
    /// </summary>
    /// <param name="dataUnit">The data unit to be humanized.</param>
    /// <param name="count">The count of the data unit.</param>
    /// <param name="toSymbol">Indicates whether to convert to symbol.</param>
    /// <returns>A humanized string representation of the data unit.</returns>
    public override string DataUnitHumanize(DataUnit dataUnit, double count, bool toSymbol = true) =>
        base.DataUnitHumanize(dataUnit, count, toSymbol).TrimEnd('s');

    /// <summary>
    /// Converts a number to its word representation in Icelandic for a given time unit.
    /// </summary>
    /// <param name="unit">The time unit for which the number is being converted.</param>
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
            TimeUnit.Day or TimeUnit.Month => GrammaticalGender.Masculine,
            TimeUnit.Year => GrammaticalGender.Neuter,
            _ => GrammaticalGender.Feminine
        };
}