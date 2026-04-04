namespace Humanizer;

/// <summary>
/// Default implementation of the <see cref="IFormatter"/> interface.
/// </summary>
public class DefaultFormatter : IFormatter
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DefaultFormatter"/> class with the specified culture.
    /// </summary>
    /// <param name="culture">The culture information to use for formatting.</param>
    protected CultureInfo Culture { get; } 

    /// <summary>
    /// Initializes a new instance of the <see cref="DefaultFormatter"/> class with the specified locale code.
    /// </summary>
    /// <param name="localeCode">The locale code to use for formatting.</param>
    public DefaultFormatter(string localeCode)
        : this(new CultureInfo(localeCode))
    {
    }

    /// <summary>
    /// Returns a human-readable representation of the current time (now).
    /// </summary>
    /// <returns>A string representing the current time in a human-readable format.</returns>
    public virtual string DateHumanize_Now() =>
        GetResourceForDate(TimeUnit.Millisecond, Tense.Past, 0);

    /// <summary>
    /// Returns a human-readable representation of "never".
    /// </summary>
    /// <returns>A string representing "never" in a human-readable format.</returns>
    public virtual string DateHumanize_Never() =>
        Format(ResourceKeys.DateHumanize.Never);

    /// <summary>
    /// Returns the string representation of the provided DateTime.
    /// </summary>
    /// <param name="timeUnit">The time unit to use for the representation.</param>
    /// <param name="timeUnitTense">The tense of the time unit.</param>
    /// <param name="unit">The unit value to represent.</param>
    /// <returns>A string representing the provided DateTime in a human-readable format.</returns>
    public virtual string DateHumanize(TimeUnit timeUnit, Tense timeUnitTense, int unit) =>
        GetResourceForDate(timeUnit, timeUnitTense, unit);

    /// <summary>
    /// Returns a human-readable representation of zero seconds.
    /// </summary>
    /// <returns>Returns "0 seconds" as the string representation of a zero TimeSpan.</returns>
    public virtual string TimeSpanHumanize_Zero() =>
        GetResourceForTimeSpan(TimeUnit.Millisecond, 0, true);

    /// <summary>
    /// Returns the string representation of the provided TimeSpan.
    /// </summary>
    /// <param name="timeUnit">A time unit to represent.</param>
    /// <param name="unit">The unit value to represent.</param>
    /// <param name="toWords">Indicates whether to convert the number to words.</param>
    /// <returns>A string representing the provided TimeSpan in a human-readable format.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Is thrown when timeUnit is larger than TimeUnit.Week.</exception>
    public virtual string TimeSpanHumanize(TimeUnit timeUnit, int unit, bool toWords = false) =>
        GetResourceForTimeSpan(timeUnit, unit, toWords);

    /// <inheritdoc/>
    /// <summary>
    /// Returns a human-readable representation of age.
    /// </summary>
    /// <returns>A string representing age in a human-readable format.</returns>
    public virtual string TimeSpanHumanize_Age()
    {
        if (Resources.TryGetResource("TimeSpanHumanize_Age", Culture, out var ageFormat))
        {
            return ageFormat;
        }

        return "{0}";
    }

    /// <inheritdoc cref="IFormatter.DataUnitHumanize(DataUnit, double, bool)"/>
    /// <summary>
    /// Returns a human-readable representation of the specified data unit.
    /// </summary>
    /// <param name="dataUnit">The data unit to represent.</param>
    /// <param name="count">The count of the data unit.</param>
    /// <param name="toSymbol">Indicates whether to use the symbol representation.</param>
    /// <returns>A string representing the specified data unit in a human-readable format.</returns>
    public virtual string DataUnitHumanize(DataUnit dataUnit, double count, bool toSymbol = true)
    {
        var resourceKey = (toSymbol, dataUnit) switch
        {
            (true, DataUnit.Bit) => "DataUnit_BitSymbol",
            (true, DataUnit.Byte) => "DataUnit_ByteSymbol",
            (true, DataUnit.Kilobyte) => "DataUnit_KilobyteSymbol",
            (true, DataUnit.Megabyte) => "DataUnit_MegabyteSymbol",
            (true, DataUnit.Gigabyte) => "DataUnit_GigabyteSymbol",
            (true, DataUnit.Terabyte) => "DataUnit_TerabyteSymbol",
            (true, _) => $"DataUnit_{dataUnit}Symbol",

            (false, DataUnit.Bit) => "DataUnit_Bit",
            (false, DataUnit.Byte) => "DataUnit_Byte",
            (false, DataUnit.Kilobyte) => "DataUnit_Kilobyte",
            (false, DataUnit.Megabyte) => "DataUnit_Megabyte",
            (false, DataUnit.Gigabyte) => "DataUnit_Gigabyte",
            (false, DataUnit.Terabyte) => "DataUnit_Terabyte",
            (false, _) => $"DataUnit_{dataUnit}",
        };

        var resourceValue = Format(resourceKey);

        if (!toSymbol && count > 1)
        {
            resourceValue += "s";
        }

        return resourceValue;
    }

    /// <inheritdoc />
    /// <summary>
    /// Returns a human-readable representation of the specified time unit.
    /// </summary>
    /// <param name="timeUnit">The time unit to represent.</param>
    /// <returns>A string representing the specified time unit in a human-readable format.</returns>
    public virtual string TimeUnitHumanize(TimeUnit timeUnit)
    {
        var resourceKey = ResourceKeys.TimeUnitSymbol.GetResourceKey(timeUnit);
        return Format(resourceKey);
    }

    /// <summary>
    /// Retrieves the resource string for the specified date.
    /// </summary>
    /// <param name="unit">The time unit to use for the representation.</param>
    /// <param name="timeUnitTense">The tense of the time unit.</param>
    /// <param name="count">The unit value to represent.</param>
    /// <returns>A string representing the provided date in a human-readable format.</returns>
    private string GetResourceForDate(TimeUnit unit, Tense timeUnitTense, int count)
    {
        var resourceKey = ResourceKeys.DateHumanize.GetResourceKey(unit, timeUnitTense: timeUnitTense, count: count);
        return count == 1 ? Format(resourceKey) : Format(unit, resourceKey, count);
    }

    /// <summary>
    /// Retrieves the resource string for the specified time span.
    /// </summary>
    /// <param name="unit">The time unit to use for the representation.</param>
    /// <param name="count">The unit value to represent.</param>
    /// <param name="toWords">Indicates whether to convert the number to words.</param>
    /// <returns>A string representing the provided time span in a human-readable format.</returns>
    private string GetResourceForTimeSpan(TimeUnit unit, int count, bool toWords = false)
    {
        var resourceKey = ResourceKeys.TimeSpanHumanize.GetResourceKey(unit, count, toWords);
        return count == 1 ? Format(resourceKey + (toWords ? "_Words" : "")) : Format(unit, resourceKey, count, toWords);
    }

    /// <summary>
    /// Formats the specified resource key.
    /// </summary>
    /// <param name="resourceKey">The resource key.</param>
    /// <returns>A formatted string based on the resource key.</returns>
    /// <exception cref="ArgumentException">If the resource does not exist for the specified culture.</exception>
    protected virtual string Format(string resourceKey)
    {
        var resolvedKey = GetResourceKey(resourceKey);
        return Resources.GetResource(resolvedKey, Culture);
    }

    /// <summary>
    /// Formats the specified resource key with the given parameters.
    /// </summary>
    /// <param name="unit">The time unit to use for the representation.</param>
    /// <param name="resourceKey">The resource key.</param>
    /// <param name="number">The number to format.</param>
    /// <param name="toWords">Indicates whether to convert the number to words.</param>
    /// <returns>A formatted string based on the resource key and parameters.</returns>
    /// <exception cref="ArgumentException">If the resource does not exist for the specified culture.</exception>
    protected virtual string Format(TimeUnit unit, string resourceKey, int number, bool toWords = false)
    {
        var resolvedKey = GetResourceKey(resourceKey, number);
        var resourceString = Resources.GetResource(resolvedKey, Culture);

        return string.Format(resourceString, toWords ? NumberToWords(unit, number, Culture) : number);
    }

    /// <summary>
    /// Converts a number to its word representation based on the specified time unit and culture.
    /// </summary>
    /// <param name="unit">The time unit associated with the number.</param>
    /// <param name="number">The number to convert to words.</param>
    /// <param name="culture">The culture information to use for conversion.</param>
    /// <returns>The word representation of the number.</returns>
    protected virtual string NumberToWords(TimeUnit unit, int number, CultureInfo culture) =>
        number.ToWords(culture);

    /// <summary>
    /// Override this method if your locale has complex rules around multiple units; e.g. Arabic, Russian.
    /// </summary>
    /// <param name="resourceKey">The resource key that's being formatted.</param>
    /// <param name="number">The number of the units being used in formatting.</param>
    /// <returns>The resolved resource key based on the number.</returns>
    protected virtual string GetResourceKey(string resourceKey, int number) =>
        resourceKey;

    /// <summary>
    /// Retrieves the resource key for the specified resource.
    /// </summary>
    /// <param name="resourceKey">The resource key to retrieve.</param>
    /// <returns>The resolved resource key.</returns>
    protected virtual string GetResourceKey(string resourceKey) =>
        resourceKey;
}