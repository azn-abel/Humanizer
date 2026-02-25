public class InTests
{
    /// <summary>
    /// Tests the In.January property to ensure it returns the correct date for January of the current year.
    /// </summary>
    [Fact]
    public void InJanuary() =>
        Assert.Equal(new(DateTime.Now.Year, 1, 1), In.January);

    /// <summary>
    /// Tests the In.JanuaryOf method to ensure it returns the correct date for January of the year 2009.
    /// </summary>
    [Fact]
    public void InJanuaryOf2009() =>
        Assert.Equal(new(2009, 1, 1), In.JanuaryOf(2009));

    /// <summary>
    /// Tests the In.February property to ensure it returns the correct date for February of the current year.
    /// </summary>
    [Fact]
    public void InFebruary() =>
        Assert.Equal(new(DateTime.Now.Year, 2, 1), In.February);

    /// <summary>
    /// Tests the In.FebruaryOf method to ensure it returns the correct date for February of the year 2009.
    /// </summary>
    [Fact]
    public void InFebruaryOf2009() =>
        Assert.Equal(new(2009, 2, 1), In.FebruaryOf(2009));

    /// <summary>
    /// Tests the In.March property to ensure it returns the correct date for March of the current year.
    /// </summary>
    [Fact]
    public void InMarch() =>
        Assert.Equal(new(DateTime.Now.Year, 3, 1), In.March);

    /// <summary>
    /// Tests the In.MarchOf method to ensure it returns the correct date for March of the year 2009.
    /// </summary>
    [Fact]
    public void InMarchOf2009() =>
        Assert.Equal(new(2009, 3, 1), In.MarchOf(2009));

    /// <summary>
    /// Tests the In.April property to ensure it returns the correct date for April of the current year.
    /// </summary>
    [Fact]
    public void InApril() =>
        Assert.Equal(new(DateTime.Now.Year, 4, 1), In.April);

    /// <summary>
    /// Tests the In.AprilOf method to ensure it returns the correct date for April of the year 2009.
    /// </summary>
    [Fact]
    public void InAprilOf2009() =>
        Assert.Equal(new(2009, 4, 1), In.AprilOf(2009));

    /// <summary>
    /// Tests the In.May property to ensure it returns the correct date for May of the current year.
    /// </summary>
    [Fact]
    public void InMay() =>
        Assert.Equal(new(DateTime.Now.Year, 5, 1), In.May);

    /// <summary>
    /// Tests the In.MayOf method to ensure it returns the correct date for May of the year 2009.
    /// </summary>
    [Fact]
    public void InMayOf2009() =>
        Assert.Equal(new(2009, 5, 1), In.MayOf(2009));

    /// <summary>
    /// Tests the In.June property to ensure it returns the correct date for June of the current year.
    /// </summary>
    [Fact]
    public void InJune() =>
        Assert.Equal(new(DateTime.Now.Year, 6, 1), In.June);

    /// <summary>
    /// Tests the In.JuneOf method to ensure it returns the correct date for June of the year 2009.
    /// </summary>
    [Fact]
    public void InJuneOf2009() =>
        Assert.Equal(new(2009, 6, 1), In.JuneOf(2009));

    /// <summary>
    /// Tests the In.July property to ensure it returns the correct date for July of the current year.
    /// </summary>
    [Fact]
    public void InJuly() =>
        Assert.Equal(new(DateTime.Now.Year, 7, 1), In.July);

    /// <summary>
    /// Tests the In.JulyOf method to ensure it returns the correct date for July of the year 2009.
    /// </summary>
    [Fact]
    public void InJulyOf2009() =>
        Assert.Equal(new(2009, 7, 1), In.JulyOf(2009));

    /// <summary>
    /// Tests the In.August property to ensure it returns the correct date for August of the current year.
    /// </summary>
    [Fact]
    public void InAugust() =>
        Assert.Equal(new(DateTime.Now.Year, 8, 1), In.August);

    /// <summary>
    /// Tests the In.AugustOf method to ensure it returns the correct date for August of the year 2009.
    /// </summary>
    [Fact]
    public void InAugustOf2009() =>
        Assert.Equal(new(2009, 8, 1), In.AugustOf(2009));

    /// <summary>
    /// Tests the In.September property to ensure it returns the correct date for September of the current year.
    /// </summary>
    [Fact]
    public void InSeptember() =>
        Assert.Equal(new(DateTime.Now.Year, 9, 1), In.September);

    /// <summary>
    /// Tests the In.SeptemberOf method to ensure it returns the correct date for September of the year 2009.
    /// </summary>
    [Fact]
    public void InSeptemberOf2009() =>
        Assert.Equal(new(2009, 9, 1), In.SeptemberOf(2009));

    /// <summary>
    /// Tests the In.October property to ensure it returns the correct date for October of the current year.
    /// </summary>
    [Fact]
    public void InOctober() =>
        Assert.Equal(new(DateTime.Now.Year, 10, 1), In.October);

    /// <summary>
    /// Tests the In.OctoberOf method to ensure it returns the correct date for October of the year 2009.
    /// </summary>
    [Fact]
    public void InOctoberOfIn2009() =>
        Assert.Equal(new(2009, 10, 1), In.OctoberOf(2009));

    /// <summary>
    /// Tests the In.November property to ensure it returns the correct date for November of the current year.
    /// </summary>
    [Fact]
    public void InNovember() =>
        Assert.Equal(new(DateTime.Now.Year, 11, 1), In.November);

    /// <summary>
    /// Tests the In.NovemberOf method to ensure it returns the correct date for November of the year 2009.
    /// </summary>
    [Fact]
    public void InNovemberOf2009() =>
        Assert.Equal(new(2009, 11, 1), In.NovemberOf(2009));

    /// <summary>
    /// Tests the In.December property to ensure it returns the correct date for December of the current year.
    /// </summary>
    [Fact]
    public void InDecember() =>
        Assert.Equal(new(DateTime.Now.Year, 12, 1), In.December);

    /// <summary>
    /// Tests the In.DecemberOf method to ensure it returns the correct date for December of the year 2009.
    /// </summary>
    [Fact]
    public void InDecemberOf2009() =>
        Assert.Equal(new(2009, 12, 1), In.DecemberOf(2009));

    /// <summary>
    /// Tests the In.TheYear method to ensure it returns the correct date for January 1st of the year 2009.
    /// </summary>
    [Fact]
    public void InTheYear() =>
        Assert.Equal(new(2009, 1, 1), In.TheYear(2009));

    /// <summary>
    /// Tests the In.Five.DaysFrom method to ensure it returns the correct date that is five days from a given base date.
    /// </summary>
    [Fact]
    public void InFiveDays()
    {
        var baseDate = On.January.The21st;
        var date = In.Five.DaysFrom(baseDate);
        Assert.Equal(baseDate.AddDays(5), date);
    }
}