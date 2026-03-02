public class OnTests
{
    /// <summary>
    /// Tests the On.January.The23rd property to ensure it returns the correct date.
    /// </summary>
    [Fact]
    public void OnJanuaryThe23rd() =>
        Assert.Equal(new(DateTime.Now.Year, 1, 23), On.January.The23rd);

    /// <summary>
    /// Tests the On.December.The4th property to ensure it returns the correct date.
    /// </summary>
    [Fact]
    public void OnDecemberThe4th() =>
        Assert.Equal(new(DateTime.Now.Year, 12, 4), On.December.The4th);

    /// <summary>
    /// Tests the On.February.The method to ensure it returns the correct date for the given day.
    /// </summary>
    /// <remarks>
    /// This test specifically checks the date for February 11th.
    /// </remarks>
    [Fact]
    public void OnFebruaryThe() =>
        Assert.Equal(new(DateTime.Now.Year, 2, 11), On.February.The(11));
}