#if NET6_0_OR_GREATER

namespace Humanizer
{
    /// <summary>
    /// A registry for converting <see cref="TimeOnly"/> to clock notation for different cultures.
    /// </summary>
    class TimeOnlyToClockNotationConvertersRegistry : LocaliserRegistry<ITimeOnlyToClockNotationConverter>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TimeOnlyToClockNotationConvertersRegistry"/> class.
        /// </summary>
        /// <remarks>
        /// This constructor registers the default and culture-specific converters for time representation.
        /// </remarks>
        public TimeOnlyToClockNotationConvertersRegistry() : base(_ => new DefaultTimeOnlyToClockNotationConverter())
        {
            Register("pt-BR", _ => new BrazilianPortugueseTimeOnlyToClockNotationConverter());
            Register("fr", _ => new FrTimeOnlyToClockNotationConverter());
            Register("de", _ => new GermanTimeOnlyToClockNotationConverter());
            Register("es", _ => new EsTimeOnlyToClockNotationConverter());
            Register("lb", _ => new LbTimeOnlyToClockNotationConverter());
            Register("pt", _ => new PortugueseTimeOnlyToClockNotationConverter());
            Register("ca", _ => new CaTimeOnlyToClockNotationConverter());
        }
    }
}

#endif