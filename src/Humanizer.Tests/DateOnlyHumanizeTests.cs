#if NET6_0_OR_GREATER

/// <summary>
/// Contains unit tests for the DateOnly humanization functionality.
/// </summary>
[UseCulture("en-US")]
public class DateOnlyHumanizeTests
{
    /// <summary>
    /// Tests the default strategy when the input date is the same as the base date.
    /// </summary>
    [Fact]
    public void DefaultStrategy_SameDate()
    {
        Configurator.DateOnlyHumanizeStrategy = new DefaultDateOnlyHumanizeStrategy();

        var inputTime = new DateOnly(2015, 07, 05);
        var baseTime = new DateOnly(2015, 07, 05);

        const string expectedResult = "now";
        var actualResult = inputTime.Humanize(baseTime);

        Assert.Equal(expectedResult, actualResult);
    }

    /// <summary>
    /// Tests the default strategy when the input date is one month apart from the base date.
    /// </summary>
    [Fact]
    public void DefaultStrategy_MonthApart()
    {
        Configurator.DateOnlyHumanizeStrategy = new DefaultDateOnlyHumanizeStrategy();

        var inputTime = new DateOnly(2015, 08, 05);
        var baseTime = new DateOnly(2015, 07, 05);

        const string expectedResult = "one month from now";
        var actualResult = inputTime.Humanize(baseTime);

        Assert.Equal(expectedResult, actualResult);
    }

    /// <summary>
    /// Tests the default strategy when the input date is a few days ago compared to the base date.
    /// </summary>
    [Fact]
    public void DefaultStrategy_DaysAgo()
    {
        Configurator.DateOnlyHumanizeStrategy = new DefaultDateOnlyHumanizeStrategy();

        var inputTime = new DateOnly(2015, 07, 02);
        var baseTime = new DateOnly(2015, 07, 05);

        const string expectedResult = "3 days ago";
        var actualResult = inputTime.Humanize(baseTime);

        Assert.Equal(expectedResult, actualResult);
    }

    /// <summary>
    /// Tests the default strategy when the input date is two years ago compared to the base date.
    /// </summary>
    [Fact]
    public void DefaultStrategy_YearsAgo()
    {
        Configurator.DateOnlyHumanizeStrategy = new DefaultDateOnlyHumanizeStrategy();

        var baseDate = DateTime.Now;
        var inputTime = DateOnly.FromDateTime(baseDate.AddMonths(-24));
        var baseTime = DateOnly.FromDateTime(baseDate);

        const string expectedResult = "2 years ago";
        var actualResult = inputTime.Humanize(baseTime);

        Assert.Equal(expectedResult, actualResult);
    }

    /// <summary>
    /// Tests the precision strategy when the input date is the next day compared to the base date.
    /// </summary>
    [Fact]
    public void PrecisionStrategy_NextDay()
    {
        Configurator.DateOnlyHumanizeStrategy = new PrecisionDateOnlyHumanizeStrategy(0.75);

        var inputTime = new DateOnly(2015, 07, 05);
        var baseTime = new DateOnly(2015, 07, 04);

        const string expectedResult = "tomorrow";
        var actualResult = inputTime.Humanize(baseTime);

        Assert.Equal(expectedResult, actualResult);
    }

    /// <summary>
    /// Tests the humanization of a null DateOnly value, expecting "never".
    /// </summary>
    [Fact]
    public void Never()
    {
        DateOnly? never = null;
        Assert.Equal("never", never.Humanize());
    }

    /// <summary>
    /// Tests the humanization of a nullable DateOnly value, expecting the same result for both.
    /// </summary>
    [Fact]
    public void Nullable_ExpectSame()
    {
        DateOnly? never = new DateOnly(2015, 12, 7);

        Assert.Equal(never.Value.Humanize(), never.Humanize());
    }
}

#endif