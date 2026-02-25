#if NET6_0_OR_GREATER

/// <summary>
/// Contains unit tests for the <see cref="OnDate"/> class.
/// </summary>
public class OnDateTests
{
    /// <summary>
    /// Tests the <see cref="OnDate.January.The23rd"/> property to ensure it returns the correct date.
    /// </summary>
    [Fact]
    public void OnJanuaryThe23rd() =>
        Assert.Equal(new(DateTime.Now.Year, 1, 23), OnDate.January.The23rd);

    /// <summary>
    /// Tests the <see cref="OnDate.December.The4th"/> property to ensure it returns the correct date.
    /// </summary>
    [Fact]
    public void OnDecemberThe4th() =>
        Assert.Equal(new(DateTime.Now.Year, 12, 4), OnDate.December.The4th);

    /// <summary>
    /// Tests the <see cref="OnDate.February.The(int)"/> method to ensure it returns the correct date for the given day.
    /// </summary>
    /// <remarks>
    /// This test specifically checks for February 11th.
    /// </remarks>
    [Fact]
    public void OnFebruaryThe() =>
        Assert.Equal(new(DateTime.Now.Year, 2, 11), OnDate.February.The(11));
}

#endif