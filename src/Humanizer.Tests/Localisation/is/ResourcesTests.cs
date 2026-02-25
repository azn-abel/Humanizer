namespace @is;

/// <summary>
/// Contains unit tests for the <see cref="Resources"/> class.
/// </summary>
public class ResourcesTests
{
    /// <summary>
    /// Tests getting culture-specific translations with implicit culture.
    /// </summary>
    [Fact]
    [UseCulture("is")]
    public void GetCultureSpecificTranslationsWithImplicitCulture()
    {
        var format = Resources.GetResource("DateHumanize_MultipleYearsAgo");
        Assert.Equal("fyrir {0} árum", format);
    }

    /// <summary>
    /// Tests getting culture-specific translations with explicit culture.
    /// </summary>
    [Fact]
    public void GetCultureSpecificTranslationsWithExplicitCulture()
    {
        var format = Resources.GetResource("DateHumanize_SingleYearAgo", new("is"));
        Assert.Equal("fyrir einu ári", format);
    }
}