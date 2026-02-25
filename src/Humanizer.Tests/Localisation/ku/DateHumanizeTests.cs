namespace ku;

/// <summary>
/// Contains tests for humanizing date and time in the Kurdish language.
/// </summary>
[UseCulture("ku")]
public class DateHumanizeTests
{
    /// <summary>
    /// Tests the humanization of days ago in the Kurdish language.
    /// </summary>
    /// <param name="days">The number of days ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(-1, "دوێنێ")]
    [InlineData(-2, "2 ڕۆژ لەمەوبەر")]
    [InlineData(-3, "3 ڕۆژ لەمەوبەر")]
    [InlineData(-11, "11 ڕۆژ لەمەوبەر")]
    public void DaysAgo(int days, string expected) =>
        DateHumanize.Verify(expected, days, TimeUnit.Day, Tense.Past);

    /// <summary>
    /// Tests the humanization of days from now in the Kurdish language.
    /// </summary>
    /// <param name="days">The number of days from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "بەیانی")]
    [InlineData(2, "2 ڕۆژی دیکە")]
    [InlineData(10, "10 ڕۆژی دیکە")]
    [InlineData(17, "17 ڕۆژی دیکە")]
    public void DaysFromNow(int days, string expected) =>
        DateHumanize.Verify(expected, days, TimeUnit.Day, Tense.Future);

    /// <summary>
    /// Tests the humanization of hours ago in the Kurdish language.
    /// </summary>
    /// <param name="hours">The number of hours ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(-2, "2 کاتژمێر لەمەوبەر")]
    [InlineData(-1, "کاتژمێرێک لەمەوبەر")]
    [InlineData(-3, "3 کاتژمێر لەمەوبەر")]
    [InlineData(-11, "11 کاتژمێر لەمەوبەر")]
    public void HoursAgo(int hours, string expected) =>
        DateHumanize.Verify(expected, hours, TimeUnit.Hour, Tense.Past);

    /// <summary>
    /// Tests the humanization of hours from now in the Kurdish language.
    /// </summary>
    /// <param name="hours">The number of hours from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "کاتژمێرێکی دیکە")]
    [InlineData(2, "2 کاتژمێری دیکە")]
    [InlineData(10, "10 کاتژمێری دیکە")]
    [InlineData(23, "23 کاتژمێری دیکە")]
    public void HoursFromNow(int hours, string expected) =>
        DateHumanize.Verify(expected, hours, TimeUnit.Hour, Tense.Future);

    /// <summary>
    /// Tests the humanization of minutes ago in the Kurdish language.
    /// </summary>
    /// <param name="minutes">The number of minutes ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(-2, "2 خولەک لەمەوبەر")]
    [InlineData(-1, "خولەکێک لەمەوبەر")]
    [InlineData(-3, "3 خولەک لەمەوبەر")]
    [InlineData(-11, "11 خولەک لەمەوبەر")]
    [InlineData(60, "کاتژمێرێک لەمەوبەر")]
    public void MinutesAgo(int minutes, string expected) =>
        DateHumanize.Verify(expected, minutes, TimeUnit.Minute, Tense.Past);

    /// <summary>
    /// Tests the humanization of minutes from now in the Kurdish language.
    /// </summary>
    /// <param name="minutes">The number of minutes from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "خولەکێکی دیکە")]
    [InlineData(2, "2 خولەکی دیکە")]
    [InlineData(10, "10 خولەکی دیکە")]
    [InlineData(23, "23 خولەکی دیکە")]
    public void MinutesFromNow(int minutes, string expected) =>
        DateHumanize.Verify(expected, minutes, TimeUnit.Minute, Tense.Future);

    /// <summary>
    /// Tests the humanization of months ago in the Kurdish language.
    /// </summary>
    /// <param name="months">The number of months ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(-2, "2 مانگ لەمەوبەر")]
    [InlineData(-1, "مانگێک لەمەوبەر")]
    [InlineData(-3, "3 مانگ لەمەوبەر")]
    [InlineData(-11, "11 مانگ لەمەوبەر")]
    public void MonthsAgo(int months, string expected) =>
        DateHumanize.Verify(expected, months, TimeUnit.Month, Tense.Past);

    /// <summary>
    /// Tests the humanization of months from now in the Kurdish language.
    /// </summary>
    /// <param name="months">The number of months from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "مانگێکی دیکە")]
    [InlineData(2, "2 مانگی دیکە")]
    [InlineData(10, "10 مانگی دیکە")]
    public void MonthsFromNow(int months, string expected) =>
        DateHumanize.Verify(expected, months, TimeUnit.Month, Tense.Future);

    /// <summary>
    /// Tests the humanization of seconds ago in the Kurdish language.
    /// </summary>
    /// <param name="seconds">The number of seconds ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(-2, "2 چرکە لەمەوبەر")]
    [InlineData(-1, "چرکەیەک لەمەوبەر")]
    [InlineData(-3, "3 چرکە لەمەوبەر")]
    [InlineData(-11, "11 چرکە لەمەوبەر")]
    public void SecondsAgo(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Past);

    /// <summary>
    /// Tests the humanization of seconds from now in the Kurdish language.
    /// </summary>
    /// <param name="seconds">The number of seconds from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(0, "ئێستا")]
    [InlineData(1, "چرکەیەکی دیکە")]
    [InlineData(2, "2 چرکەی دیکە")]
    [InlineData(10, "10 چرکەی دیکە")]
    [InlineData(24, "24 چرکەی دیکە")]
    public void SecondsFromNow(int seconds, string expected) =>
        DateHumanize.Verify(expected, seconds, TimeUnit.Second, Tense.Future);

    /// <summary>
    /// Tests the humanization of years ago in the Kurdish language.
    /// </summary>
    /// <param name="years">The number of years ago.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(-2, "2 ساڵ لەمەوبەر")]
    [InlineData(-1, "ساڵێک لەمەوبەر")]
    [InlineData(-3, "3 ساڵ لەمەوبەر")]
    [InlineData(-11, "11 ساڵ لەمەوبەر")]
    public void YearsAgo(int years, string expected) =>
        DateHumanize.Verify(expected, years, TimeUnit.Year, Tense.Past);

    /// <summary>
    /// Tests the humanization of years from now in the Kurdish language.
    /// </summary>
    /// <param name="years">The number of years from now.</param>
    /// <param name="expected">The expected humanized string.</param>
    [Theory]
    [InlineData(1, "ساڵێکی دیکە")]
    [InlineData(2, "2 ساڵی دیکە")]
    [InlineData(7, "7 ساڵی دیکە")]
    [InlineData(55, "55 ساڵی دیکە")]
    public void YearsFromNow(int years, string expected) =>
        DateHumanize.Verify(expected, years, TimeUnit.Year, Tense.Future);
}