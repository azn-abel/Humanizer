namespace Humanizer;

/// <summary>
/// Implement this interface if your language has complex rules around dealing with numbers.
/// For example in Romanian "5 days" is "5 zile", while "24 days" is "24 de zile" and
/// in Arabic 2 days is يومين not 2 يوم
/// </summary>
public interface IFormatter
{
    /// <summary>
    /// Returns the string representation of the current time as "now".
    /// </summary>
    /// <returns>String representation of the current time.</returns>
    string DateHumanize_Now();

    /// <summary>
    /// Returns the string representation of "never".
    /// </summary>
    /// <returns>String representation of "never".</returns>
    string DateHumanize_Never();

    /// <summary>
    /// Returns the string representation of the provided DateTime.
    /// </summary>
    /// <param name="timeUnit">The time unit to be used for humanization.</param>
    /// <param name="timeUnitTense">The tense of the time unit.</param>
    /// <param name="unit">The numeric value of the time unit.</param>
    /// <returns>String representation of the provided DateTime.</returns>
    string DateHumanize(TimeUnit timeUnit, Tense timeUnitTense, int unit);

    /// <summary>
    /// Returns the string representation of 0 seconds as the string representation of Zero TimeSpan.
    /// </summary>
    /// <returns>Returns 0 seconds as the string representation of Zero TimeSpan.</returns>
    string TimeSpanHumanize_Zero();

    /// <summary>
    /// Returns the string representation of the provided TimeSpan.
    /// </summary>
    /// <param name="timeUnit">The time unit to be used for humanization.</param>
    /// <param name="unit">The numeric value of the time unit.</param>
    /// <param name="toWords">Indicates whether the TimeSpan should be expressed in words.</param>
    /// <returns>String representation of the provided TimeSpan.</returns>
    string TimeSpanHumanize(TimeUnit timeUnit, int unit, bool toWords = false);

    /// <summary>
    /// Returns the age format that converts a humanized TimeSpan string to an age expression.
    /// For instance, in English that format adds the " old" suffix, so that "40 years" becomes "40 years old".
    /// </summary>
    /// <returns>Age format as a string.</returns>
    string TimeSpanHumanize_Age();

    /// <summary>
    /// Returns the string representation of the provided DataUnit, either as a symbol or full word.
    /// </summary>
    /// <param name="dataUnit">Data unit to be humanized.</param>
    /// <param name="count">Number of said units, to adjust for singular/plural forms.</param>
    /// <param name="toSymbol">Indicates whether the data unit should be expressed as symbol or full word.</param>
    /// <returns>String representation of the provided DataUnit.</returns>
    string DataUnitHumanize(DataUnit dataUnit, double count, bool toSymbol = true);

    /// <summary>
    /// Returns the symbol for the given TimeUnit.
    /// </summary>
    /// <param name="timeUnit">Time unit to be converted to a symbol.</param>
    /// <returns>String representation of the provided TimeUnit.</returns>
    string TimeUnitHumanize(TimeUnit timeUnit);
}