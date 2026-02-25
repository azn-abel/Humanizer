namespace ruRU.Bytes
{
    /// <summary>
    /// Contains unit tests for the <see cref="ByteSize"/> class, specifically for the Russian culture.
    /// </summary>
    [UseCulture("ru-RU")]
    public class ToStringTests
    {
        /// <summary>
        /// Tests that the largest metric suffix is returned correctly.
        /// </summary>
        [Fact]
        public void ReturnsLargestMetricSuffix() =>
            Assert.Equal("10,5 КБ", ByteSize.FromKilobytes(10.5).ToString());

        /// <summary>
        /// Tests that the default number format is returned correctly.
        /// </summary>
        [Fact]
        public void ReturnsDefaultNumberFormat() =>
            Assert.Equal("10,5 КБ", ByteSize.FromKilobytes(10.5).ToString("KB"));

        /// <summary>
        /// Tests that a provided number format is returned correctly.
        /// </summary>
        /// <remarks>
        /// The format used is "#.#### KB".
        /// </remarks>
        [Fact]
        public void ReturnsProvidedNumberFormat() =>
            Assert.Equal("10,1234 КБ", ByteSize.FromKilobytes(10.1234).ToString("#.#### KB"));

        /// <summary>
        /// Tests that bits are returned correctly.
        /// </summary>
        /// <remarks>
        /// The format used is "##.#### b".
        /// </remarks>
        [Fact]
        public void ReturnsBits() =>
            Assert.Equal("10 бит", ByteSize.FromBits(10).ToString("##.#### b"));

        /// <summary>
        /// Tests that bytes are returned correctly.
        /// </summary>
        /// <remarks>
        /// The format used is "##.#### B".
        /// </remarks>
        [Fact]
        public void ReturnsBytes() =>
            Assert.Equal("10 Б", ByteSize.FromBytes(10).ToString("##.#### B"));

        /// <summary>
        /// Tests that kilobytes are returned correctly.
        /// </summary>
        /// <remarks>
        /// The format used is "##.#### KB".
        /// </remarks>
        [Fact]
        public void ReturnsKilobytes() =>
            Assert.Equal("10 КБ", ByteSize.FromKilobytes(10).ToString("##.#### KB"));

        /// <summary>
        /// Tests that megabytes are returned correctly.
        /// </summary>
        /// <remarks>
        /// The format used is "##.#### MB".
        /// </remarks>
        [Fact]
        public void ReturnsMegabytes() =>
            Assert.Equal("10 МБ", ByteSize.FromMegabytes(10).ToString("##.#### MB"));

        /// <summary>
        /// Tests that gigabytes are returned correctly.
        /// </summary>
        /// <remarks>
        /// The format used is "##.#### GB".
        /// </remarks>
        [Fact]
        public void ReturnsGigabytes() =>
            Assert.Equal("10 ГБ", ByteSize.FromGigabytes(10).ToString("##.#### GB"));

        /// <summary>
        /// Tests that terabytes are returned correctly.
        /// </summary>
        /// <remarks>
        /// The format used is "##.#### TB".
        /// </remarks>
        [Fact]
        public void ReturnsTerabytes() =>
            Assert.Equal("10 ТБ", ByteSize.FromTerabytes(10).ToString("##.#### TB"));

        /// <summary>
        /// Tests that a selected format for terabytes is returned correctly.
        /// </summary>
        /// <remarks>
        /// The format used is "0.0 TB".
        /// </remarks>
        [Fact]
        public void ReturnsSelectedFormat() =>
            Assert.Equal("10,0 ТБ", ByteSize.FromTerabytes(10).ToString("0.0 TB"));

        /// <summary>
        /// Tests that the largest metric prefix larger than zero is returned correctly.
        /// </summary>
        /// <remarks>
        /// The format used is "#.#".
        /// </remarks>
        [Fact]
        public void ReturnsLargestMetricPrefixLargerThanZero() =>
            Assert.Equal("512 КБ", ByteSize.FromMegabytes(.5).ToString("#.#"));

        /// <summary>
        /// Tests that the largest metric prefix larger than zero is returned correctly for negative values.
        /// </summary>
        /// <remarks>
        /// The format used is "#.#".
        /// </remarks>
        [Fact]
        public void ReturnsLargestMetricPrefixLargerThanZeroForNegativeValues() =>
            Assert.Equal("-512 КБ", ByteSize.FromMegabytes(-.5).ToString("#.#"));

        /// <summary>
        /// Tests that bytes are returned correctly via general format.
        /// </summary>
        [Fact]
        public void ReturnsBytesViaGeneralFormat() =>
            Assert.Equal("10 Б", $"{ByteSize.FromBytes(10)}");
    }
}