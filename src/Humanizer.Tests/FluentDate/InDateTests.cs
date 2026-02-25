#if NET6_0_OR_GREATER

/// <summary>
/// Contains unit tests for the <see cref="InDate"/> class.
/// </summary>
public class InDateTests
{
    /// <summary>
    /// Tests the <see cref="InDate.January"/> property to ensure it returns the correct date for January 1st of the current year.
    /// </summary>
    [Fact]
    public void InJanuary() =>
        Assert.Equal(new(DateTime.Now.Year, 1, 1), InDate.January);

    /// <summary>
    /// Tests the <see cref="InDate.JanuaryOf(int)"/> method to ensure it returns January 1st of the specified year.
    /// </summary>
    /// <param name="year">The year for which to get January 1st.</param>
    [Fact]
    public void InJanuaryOf2009() =>
        Assert.Equal(new(2009, 1, 1), InDate.JanuaryOf(2009));

    /// <summary>
    /// Tests the <see cref="InDate.February"/> property to ensure it returns the correct date for February 1st of the current year.
    /// </summary>
    [Fact]
    public void InFebruary() =>
        Assert.Equal(new(DateTime.Now.Year, 2, 1), InDate.February);

    /// <summary>
    /// Tests the <see cref="InDate.TheYear(int)"/> method to ensure it returns January 1st of the specified year.
    /// </summary>
    /// <param name="year">The year for which to get January 1st.</param>
    [Fact]
    public void InTheYear() =>
        Assert.Equal(new(2009, 1, 1), InDate.TheYear(2009));

    /// <summary>
    /// Tests the <see cref="InDate.Five.DaysFrom(DateTime)"/> method to ensure it returns the date that is five days from the specified base date.
    /// </summary>
    /// <remarks>
    /// This test uses January 21st as the base date and checks that the result is five days later.
    /// </remarks>
    [Fact]
    public void InFiveDays()
    {
        var baseDate = OnDate.January.The21st;
        var date = InDate.Five.DaysFrom(baseDate);
        Assert.Equal(baseDate.AddDays(5), date);
    }
}
#endif