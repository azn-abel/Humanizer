#if NET6_0_OR_GREATER

namespace Humanizer;

/// <summary>
/// Converts a DateOnly to its ordinal words representation in Spanish.
/// </summary>
class EsDateOnlyToOrdinalWordsConverter : DefaultDateOnlyToOrdinalWordConverter
{
    /// <summary>
    /// Converts the specified DateOnly to its ordinal words representation.
    /// </summary>
    /// <param name="date">The DateOnly value to convert.</param>
    /// <returns>A string representing the ordinal words of the specified date.</returns>
    public override string Convert(DateOnly date)
    {
        var equivalentDateTime = date.ToDateTime(TimeOnly.MinValue);
        return Configurator.DateToOrdinalWordsConverter.Convert(equivalentDateTime);
    }
}

#endif