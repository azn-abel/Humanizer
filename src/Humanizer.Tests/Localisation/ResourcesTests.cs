namespace Humanizer.Tests.Localisation
{
    /// <summary>
    /// Contains tests for verifying the functionality of resource localization.
    /// </summary>
    public class ResourcesTests
    {
        /// <summary>
        /// Tests if the culture-specific translations can be retrieved using the implicit culture.
        /// </summary>
        [Fact]
        [UseCulture("ro")]
        public void CanGetCultureSpecificTranslationsWithImplicitCulture()
        {
            var format = Resources.GetResource("DateHumanize_MultipleYearsAgo");
            Assert.Equal("acum {0}{1} ani", format);
        }

        /// <summary>
        /// Tests if the culture-specific translations can be retrieved using the explicit culture.
        /// </summary>
        [Fact]
        public void CanGetCultureSpecificTranslationsWithExplicitCulture()
        {
            var format = Resources.GetResource("DateHumanize_MultipleYearsAgo", new("ro"));
            Assert.Equal("acum {0}{1} ani", format);
        }
    }
}