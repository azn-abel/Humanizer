namespace Humanizer.Tests.Localisation
{
    /// <summary>
    /// Contains unit tests for the <see cref="DefaultFormatter"/> class.
    /// </summary>
    public class DefaultFormatterTests
    {
        /// <summary>
        /// Tests that the formatter handles not implemented collection formatters gracefully.
        /// </summary>
        /// <remarks>
        /// This test verifies that when a collection of dates is passed to the formatter,
        /// it returns a human-readable string representation without throwing exceptions.
        /// </remarks>
        [Fact]
        [UseCulture("iv")]
        public void HandlesNotImplementedCollectionFormattersGracefully()
        {
            var a = new[] { DateTime.UtcNow, DateTime.UtcNow.AddDays(10) };
            var b = a.Humanize();

            Assert.Equal(a[0] + " & " + a[1], b);
        }
    }
}