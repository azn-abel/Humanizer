namespace Humanizer;

/// <summary>
/// Provides formatting for German localization.
/// </summary>
class GermanFormatter : DefaultFormatter
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GermanFormatter"/> class.
    /// </summary>
    /// <param name="culture">The culture information for the formatter.</param>
    public GermanFormatter(CultureInfo culture) : base(culture)
    {
    }

    /// <inheritdoc />
    /// <summary>
    /// Humanizes a data unit to a string representation in German.
    /// </summary>
    /// <param name="dataUnit">The data unit to be humanized.</param>
    /// <param name="count">The count associated with the data unit.</param>
    /// <param name="toSymbol">Indicates whether to convert to symbol.</param>
    /// <returns>A humanized string representation of the data unit.</returns>
    public override string DataUnitHumanize(DataUnit dataUnit, double count, bool toSymbol = true) =>
        base.DataUnitHumanize(dataUnit, count, toSymbol).TrimEnd('s');
}