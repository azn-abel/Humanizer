#if NET6_0_OR_GREATER
namespace Humanizer
{
    /// <summary>
    /// Registry for converting DateOnly values to ordinal words based on locale.
    /// </summary>
    class DateOnlyToOrdinalWordsConverterRegistry : LocaliserRegistry<IDateOnlyToOrdinalWordConverter>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DateOnlyToOrdinalWordsConverterRegistry"/> class.
        /// </summary>
        /// <remarks>
        /// This constructor registers the default DateOnly to ordinal word converters for various locales.
        /// </remarks>
        public DateOnlyToOrdinalWordsConverterRegistry() : base(_ => new DefaultDateOnlyToOrdinalWordConverter())
        {
            Register("en-US", _ => new UsDateOnlyToOrdinalWordsConverter());
            Register("fr", _ => new FrDateOnlyToOrdinalWordsConverter());
            Register("es", _ => new EsDateOnlyToOrdinalWordsConverter());
            Register("lt", _ => new LtDateOnlyToOrdinalWordsConverter());
            Register("ca", _ => new CaDateOnlyToOrdinalWordsConverter());
        }
    }
}
#endif