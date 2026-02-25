namespace Humanizer
{
    /// <summary>
    /// Registry for formatting localizations.
    /// </summary>
    class FormatterRegistry : LocaliserRegistry<IFormatter>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FormatterRegistry"/> class.
        /// </summary>
        public FormatterRegistry()
            : base(c => new DefaultFormatter(c))
        {
            Register("ar", c => new ArabicFormatter(c));
            Register("de", c => new GermanFormatter(c));
            Register("he", c => new HebrewFormatter(c));
            Register("ro", c => new RomanianFormatter(c));
            Register("ru", c => new RussianFormatter(c));
            Register("sl", c => new SlovenianFormatter(c));
            Register("hr", c => new CroatianFormatter(c));
            Register("sr", c => new SerbianFormatter(c));
            Register("uk", c => new UkrainianFormatter(c));
            Register("fr", c => new FrenchFormatter(c));
            RegisterCzechSlovakPolishFormatter("cs");
            RegisterCzechSlovakPolishFormatter("pl");
            RegisterCzechSlovakPolishFormatter("sk");
            Register("bg", c => new BulgarianFormatter(c));
            RegisterDefaultFormatter("ku");
            RegisterDefaultFormatter("pt");
            RegisterDefaultFormatter("sv");
            RegisterDefaultFormatter("tr");
            RegisterDefaultFormatter("vi");
            RegisterDefaultFormatter("en");
            RegisterDefaultFormatter("af");
            RegisterDefaultFormatter("az");
            RegisterDefaultFormatter("da");
            RegisterDefaultFormatter("el");
            RegisterDefaultFormatter("es");
            RegisterDefaultFormatter("fa");
            RegisterDefaultFormatter("fi");
            RegisterDefaultFormatter("fil");
            RegisterDefaultFormatter("hu");
            RegisterDefaultFormatter("hy");
            RegisterDefaultFormatter("id");
            Register("is", c => new IcelandicFormatter(c));
            RegisterDefaultFormatter("ja");
            RegisterDefaultFormatter("ko");
            RegisterDefaultFormatter("lv");
            Register("mt", c => new MalteseFormatter(c));
            RegisterDefaultFormatter("ms");
            RegisterDefaultFormatter("nb");
            RegisterDefaultFormatter("nl");
            RegisterDefaultFormatter("bn");
            RegisterDefaultFormatter("it");
            RegisterDefaultFormatter("ta");
            RegisterDefaultFormatter("uz-Latn-UZ");
            RegisterDefaultFormatter("uz-Cyrl-UZ");
            RegisterDefaultFormatter("zh-CN");
            RegisterDefaultFormatter("zh-Hans");
            RegisterDefaultFormatter("zh-Hant");
            RegisterDefaultFormatter("th");
            Register("lt", c => new LithuanianFormatter(c));
            Register("lb", c => new LuxembourgishFormatter(c));
            Register("ca", c => new CatalanFormatter(c));
        }

        /// <summary>
        /// Registers a default formatter for the specified locale code.
        /// </summary>
        /// <param name="localeCode">The locale code for which to register the default formatter.</param>
        void RegisterDefaultFormatter(string localeCode) =>
            Register(localeCode, c => new DefaultFormatter(c));

        /// <summary>
        /// Registers a Czech, Slovak, or Polish formatter for the specified locale code.
        /// </summary>
        /// <param name="localeCode">The locale code for which to register the Czech, Slovak, or Polish formatter.</param>
        void RegisterCzechSlovakPolishFormatter(string localeCode) =>
            Register(localeCode, c => new CzechSlovakPolishFormatter(c));
    }
}