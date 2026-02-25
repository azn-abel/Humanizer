#if NET6_0_OR_GREATER

namespace fr
{
    /// <summary>
    /// Contains unit tests for the TimeOnly humanization functionality in French.
    /// </summary>
    [UseCulture("fr")]
    public class TimeOnlyHumanizeTests
    {
        /// <summary>
        /// Tests the humanization of the same time.
        /// </summary>
        [Fact]
        public void DefaultStrategy_SameTime()
        {
            var inputTime = new TimeOnly(13, 07, 05);
            var baseTime = new TimeOnly(13, 07, 05);

            const string expectedResult = "maintenant";
            var actualResult = inputTime.Humanize(baseTime);

            Assert.Equal(expectedResult, actualResult);
        }

        /// <summary>
        /// Tests the humanization when the input time is hours apart from the base time.
        /// </summary>
        [Fact]
        public void DefaultStrategy_HoursApart()
        {
            var inputTime = new TimeOnly(3, 08, 05);
            var baseTime = new TimeOnly(1, 08, 05);

            const string expectedResult = "dans 2 heures";
            var actualResult = inputTime.Humanize(baseTime);

            Assert.Equal(expectedResult, actualResult);
        }

        /// <summary>
        /// Tests the humanization when the input time is hours ago from the base time.
        /// </summary>
        [Fact]
        public void DefaultStrategy_HoursAgo()
        {
            var inputTime = new TimeOnly(13, 07, 02);
            var baseTime = new TimeOnly(17, 07, 05);

            const string expectedResult = "il y a 4 heures";
            var actualResult = inputTime.Humanize(baseTime);

            Assert.Equal(expectedResult, actualResult);
        }

        /// <summary>
        /// Tests the humanization when the input time is on the next day.
        /// </summary>
        [Fact]
        public void PrecisionStrategy_NextDay()
        {
            var inputTime = new TimeOnly(18, 10, 49);
            var baseTime = new TimeOnly(13, 07, 04);

            const string expectedResult = "dans 5 heures";
            var actualResult = inputTime.Humanize(baseTime);

            Assert.Equal(expectedResult, actualResult);
        }

        /// <summary>
        /// Tests the humanization of a null TimeOnly value, expecting "jamais".
        /// </summary>
        [Fact]
        public void Never()
        {
            TimeOnly? never = null;
            Assert.Equal("jamais", never.Humanize());
        }

        /// <summary>
        /// Tests the humanization of a nullable TimeOnly value, expecting the same result for both.
        /// </summary>
        [Fact]
        public void Nullable_ExpectSame()
        {
            TimeOnly? never = new TimeOnly(23, 12, 7);
            Assert.Equal(never.Value.Humanize(), never.Humanize());
        }
    }
}

#endif