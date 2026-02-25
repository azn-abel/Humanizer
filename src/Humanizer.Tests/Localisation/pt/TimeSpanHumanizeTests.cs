namespace pt;

/// <summary>
/// Contains unit tests for the TimeSpan humanization functionality in Portuguese.
/// </summary>
[UseCulture("pt")]
public class TimeSpanHumanizeTests
{
    /// <summary>
    /// Tests the humanization of time spans representing years.
    /// </summary>
    /// <param name="days">The number of days to convert into years.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(366, "1 ano")]
    [InlineData(731, "2 anos")]
    [InlineData(1096, "3 anos")]
    [InlineData(4018, "11 anos")]
    public void Years(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of time spans representing months.
    /// </summary>
    /// <param name="days">The number of days to convert into months.</param>
    /// <param name="expected">The expected humanized string representation.</param>
    [Theory]
    [Trait("Translation", "Google")]
    [InlineData(31, "1 mês")]
    [InlineData(61, "2 meses")]
    [InlineData(92, "3 meses")]
    [InlineData(335, "11 meses")]
    public void Months(int days, string expected) =>
        Assert.Equal(expected, TimeSpan.FromDays(days).Humanize(maxUnit: TimeUnit.Year));

    /// <summary>
    /// Tests the humanization of a time span representing two weeks.
    /// </summary>
    [Fact]
    public void TwoWeeks() =>
        Assert.Equal("2 semanas", TimeSpan.FromDays(14).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing one week.
    /// </summary>
    [Fact]
    public void OneWeek() =>
        Assert.Equal("1 semana", TimeSpan.FromDays(7).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing six days.
    /// </summary>
    [Fact]
    public void SixDays() =>
        Assert.Equal("6 dias", TimeSpan.FromDays(6).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing two days.
    /// </summary>
    [Fact]
    public void TwoDays() =>
        Assert.Equal("2 dias", TimeSpan.FromDays(2).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing one day.
    /// </summary>
    [Fact]
    public void OneDay() =>
        Assert.Equal("1 dia", TimeSpan.FromDays(1).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing two hours.
    /// </summary>
    [Fact]
    public void TwoHours() =>
        Assert.Equal("2 horas", TimeSpan.FromHours(2).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing one hour.
    /// </summary>
    [Fact]
    public void OneHour() =>
        Assert.Equal("1 hora", TimeSpan.FromHours(1).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing two minutes.
    /// </summary>
    [Fact]
    public void TwoMinutes() =>
        Assert.Equal("2 minutos", TimeSpan.FromMinutes(2).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing one minute.
    /// </summary>
    [Fact]
    public void OneMinute() =>
        Assert.Equal("1 minuto", TimeSpan.FromMinutes(1).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing two seconds.
    /// </summary>
    [Fact]
    public void TwoSeconds() =>
        Assert.Equal("2 segundos", TimeSpan.FromSeconds(2).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing one second.
    /// </summary>
    [Fact]
    public void OneSecond() =>
        Assert.Equal("1 segundo", TimeSpan.FromSeconds(1).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing two milliseconds.
    /// </summary>
    [Fact]
    public void TwoMilliseconds() =>
        Assert.Equal("2 milisegundos", TimeSpan.FromMilliseconds(2).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing one millisecond.
    /// </summary>
    [Fact]
    public void OneMillisecond() =>
        Assert.Equal("1 milisegundo", TimeSpan.FromMilliseconds(1).Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing zero time.
    /// </summary>
    [Fact]
    public void NoTime() =>
        Assert.Equal("0 milisegundos", TimeSpan.Zero.Humanize());

    /// <summary>
    /// Tests the humanization of a time span representing zero time to words.
    /// </summary>
    [Fact]
    public void NoTimeToWords() =>
        // This one doesn't make a lot of sense but ... w/e
        Assert.Equal("sem horário", TimeSpan.Zero.Humanize(toWords: true));
}