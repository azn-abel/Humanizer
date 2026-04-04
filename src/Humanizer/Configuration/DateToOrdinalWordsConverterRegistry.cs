namespace Humanizer;

/// <summary>
/// Registry for date to ordinal words converters, allowing for localization of date formats.
/// </summary>
class DateToOrdinalWordsConverterRegistry : LocaliserRegistry<IDateToOrdinalWordConverter>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DateToOrdinalWordsConverterRegistry"/> class.
    /// </summary>
    /// <remarks>
    /// This constructor registers default and localized date to ordinal words converters for various cultures.
    /// </remarks>
    public DateToOrdinalWordsConverterRegistry()
        : base(_ => new DefaultDateToOrdinalWordConverter())
    {
        Register("en-US", _ => new UsDateToOrdinalWordsConverter());
        Register("fr", _ => new FrDateToOrdinalWordsConverter());
        Register("es", _ => new EsDateToOrdinalWordsConverter());
        Register("lt", _ => new LtDateToOrdinalWordsConverter());
        Register("ca", _ => new CaDateToOrdinalWordsConverter());
    }
}