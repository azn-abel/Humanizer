namespace ruRU;

/// <summary>
/// Tests for humanizing time spans in the Russian culture.
/// </summary>
[UseCulture("ru-RU")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of age based on the number of days.
    /// </summary>
    /// <param name="days">The number of days to convert to age.</param>
    /// <param name="toWords">Indicates whether to convert the result to words.</param>
    /// <param name="expected">The expected humanized age string.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(4, false, "4 дня")]
    [InlineData(23, false, "3 недели")]
    [InlineData(64, false, "2 месяца")]
    [InlineData(367, true, "один год")]
    [InlineData(750, true, "два года")]
    public void Age(int days, bool toWords, string expected)
    {
        var actual = TimeSpan.FromDays(days).ToAge(toWords: toWords);
        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Tests the humanization of years based on the number of days.
    /// </summary>
    /// <param name="days">The number of days to convert to years.</param>
    /// <param name="expected">The expected humanized year string.</param>
    /// <param name="toWords">Indicates whether to convert the result to words.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(366, "один год", true)]
    [InlineData(366, "1 год")]
    [InlineData(731, "2 года")]
    [InlineData(1096, "3 года")]
    [InlineData(4018, "11 лет")]
    public void Years(int days, string expected, bool toWords = false) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year, toWords: toWords));

    /// <summary>
    /// Tests the humanization of months based on the number of days.
    /// </summary>
    /// <param name="days">The number of days to convert to months.</param>
    /// <param name="expected">The expected humanized month string.</param>
    /// <param name="toWords">Indicates whether to convert the result to words.</param>
    [Theory]
    [Trait("Translation", "Native speaker")]
    [InlineData(31, "один месяц", true)]
    [InlineData(31, "1 месяц")]
    [InlineData(61, "2 месяца")]
    [InlineData(92, "3 месяца")]
    [InlineData(335, "11 месяцев")]
    public void Months(int days, string expected, bool toWords = false) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year, toWords: toWords));

    /// <summary>
    /// Tests the humanization of weeks based on the number of days.
    /// </summary>
    /// <param name="days">The number of days to convert to weeks.</param>
    /// <param name="expected">The expected humanized week string.</param>
    /// <param name="toWords">Indicates whether to convert the result to words.</param>
    [Theory]
    [InlineData(7, "одна неделя", true)]
    [InlineData(7, "1 неделя")]
    [InlineData(14, "2 недели")]
    [InlineData(21, "3 недели")]
    [InlineData(28, "4 недели")]
    [InlineData(35, "5 недель")]
    [InlineData(77, "11 недель")]
    public void Weeks(int days, string expected, bool toWords = false) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(toWords: toWords));

    /// <summary>
    /// Tests the humanization of days based on the number of days.
    /// </summary>
    /// <param name="days">The number of days to convert to days.</param>
    /// <param name="expected">The expected humanized day string.</param>
    /// <param name="toWords">Indicates whether to convert the result to words.</param>
    [Theory]
    [InlineData(1, "один день", true)]
    [InlineData(1, "1 день")]
    [InlineData(2, "2 дня")]
    [InlineData(3, "3 дня")]
    [InlineData(4, "4 дня")]
    [InlineData(5, "5 дней")]
    [InlineData(6, "6 дней")]
    public void Days(int days, string expected, bool toWords = false) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(toWords: toWords));

    /// <summary>
    /// Tests the humanization of hours based on the number of hours.
    /// </summary>
    /// <param name="hours">The number of hours to convert to hours.</param>
    /// <param name="expected">The expected humanized hour string.</param>
    /// <param name="toWords">Indicates whether to convert the result to words.</param>
    [Theory]
    [InlineData(1, "один час", true)]
    [InlineData(1, "1 час")]
    [InlineData(2, "2 часа")]
    [InlineData(3, "3 часа")]
    [InlineData(4, "4 часа")]
    [InlineData(5, "5 часов")]
    [InlineData(6, "6 часов")]
    [InlineData(10, "10 часов")]
    [InlineData(11, "11 часов")]
    [InlineData(19, "19 часов")]
    [InlineData(20, "20 часов")]
    [InlineData(21, "21 час")]
    [InlineData(22, "22 часа")]
    [InlineData(23, "23 часа")]
    public void Hours(int hours, string expected, bool toWords = false) =>
        Assert.Equal(expected, TimeSpan.FromHours(hours).Humanize(toWords: toWords));

    /// <summary>
    /// Tests the humanization of minutes based on the number of minutes.
    /// </summary>
    /// <param name="minutes">The number of minutes to convert to minutes.</param>
    /// <param name="expected">The expected humanized minute string.</param>
    /// <param name="toWords">Indicates whether to convert the result to words.</param>
    [Theory]
    [InlineData(1, "одна минута", true)]
    [InlineData(1, "1 минута")]
    [InlineData(2, "2 минуты")]
    [InlineData(3, "3 минуты")]
    [InlineData(4, "4 минуты")]
    [InlineData(5, "5 минут")]
    [InlineData(6, "6 минут")]
    [InlineData(10, "10 минут")]
    [InlineData(11, "11 минут")]
    [InlineData(19, "19 минут")]
    [InlineData(20, "20 минут")]
    [InlineData(21, "21 минута")]
    [InlineData(21, "двадцать одна минута", true)]
    [InlineData(22, "22 минуты")]
    [InlineData(23, "23 минуты")]
    [InlineData(24, "24 минуты")]
    [InlineData(25, "25 минут")]
    [InlineData(40, "40 минут")]
    public void Minutes(int minutes, string expected, bool toWords = false) =>
        Assert.Equal(expected, TimeSpan.FromMinutes(minutes).Humanize(toWords: toWords));

    /// <summary>
    /// Tests the humanization of seconds based on the number of seconds.
    /// </summary>
    /// <param name="seconds">The number of seconds to convert to seconds.</param>
    /// <param name="expected">The expected humanized second string.</param>
    /// <param name="toWords">Indicates whether to convert the result to words.</param>
    [Theory]
    [InlineData(1, "одна секунда", true)]
    [InlineData(1, "1 секунда")]
    [InlineData(2, "2 секунды")]
    [InlineData(3, "3 секунды")]
    [InlineData(4, "4 секунды")]
    [InlineData(5, "5 секунд")]
    [InlineData(6, "6 секунд")]
    [InlineData(10, "10 секунд")]
    [InlineData(11, "11 секунд")]
    [InlineData(19, "19 секунд")]
    [InlineData(20, "20 секунд")]
    [InlineData(21, "21 секунда")]
    [InlineData(21, "двадцать одна секунда", true)]
    [InlineData(22, "22 секунды")]
    [InlineData(23, "23 секунды")]
    [InlineData(24, "24 секунды")]
    [InlineData(25, "25 секунд")]
    [InlineData(40, "40 секунд")]
    public void Seconds(int seconds, string expected, bool toWords = false) =>
        Assert.Equal(expected, TimeSpan.FromSeconds(seconds).Humanize(toWords: toWords));

    /// <summary>
    /// Tests the humanization of milliseconds based on the number of milliseconds.
    /// </summary>
    /// <param name="milliseconds">The number of milliseconds to convert to milliseconds.</param>
    /// <param name="expected">The expected humanized millisecond string.</param>
    /// <param name="toWords">Indicates whether to convert the result to words.</param>
    [Theory]
    [InlineData(1, "одна миллисекунда", true)]
    [InlineData(1, "1 миллисекунда")]
    [InlineData(2, "2 миллисекунды")]
    [InlineData(3, "3 миллисекунды")]
    [InlineData(4, "4 миллисекунды")]
    [InlineData(5, "5 миллисекунд")]
    [InlineData(6, "6 миллисекунд")]
    [InlineData(10, "10 миллисекунд")]
    [InlineData(11, "11 миллисекунд")]
    [InlineData(19, "19 миллисекунд")]
    [InlineData(20, "20 миллисекунд")]
    [InlineData(21, "21 миллисекунда")]
    [InlineData(21, "двадцать одна миллисекунда", true)]
    [InlineData(22, "22 миллисекунды")]
    [InlineData(22, "двадцать две миллисекунды", true)]
    [InlineData(23, "23 миллисекунды")]
    [InlineData(24, "24 миллисекунды")]
    [InlineData(25, "25 миллисекунд")]
    [InlineData(40, "40 миллисекунд")]
    public void Milliseconds(int milliseconds, string expected, bool toWords = false) =>
        Assert.Equal(expected, TimeSpan.FromMilliseconds(milliseconds).Humanize(toWords: toWords));

    /// <summary>
    /// Tests the humanization of zero time.
    /// </summary>
    [Fact]
    public void NoTime() =>
        Assert.Equal("0 миллисекунд", TimeSpan.Zero.Humanize());

    /// <summary>
    /// Tests the humanization of zero time to words.
    /// </summary>
    [Fact]
    public void NoTimeToWords() =>
        // This one doesn't make a lot of sense but ... w/e
        Assert.Equal("нет времени", TimeSpan.Zero.Humanize(toWords: true));
}