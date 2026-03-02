[UseCulture("en-US")]
/// <summary>
/// Contains tests for the MetricNumeral functionality.
/// </summary>
public class MetricNumeralTests
{
    /// <summary>
    /// Gets a sequence of integers from -24 to 26.
    /// </summary>
    public static IEnumerable<object[]> SymbolRange => Enumerable
        .Range(-24, 51)
        .Select(e => new object[]
        {
            e
        });

    /// <summary>
    /// Tests the FromMetric method with valid inputs.
    /// </summary>
    /// <param name="expected">The expected double value.</param>
    /// <param name="input">The input string to convert from metric.</param>
    [Theory]
    [InlineData(0, "0")]
    [InlineData(123d, "123")]
    [InlineData(-123d, "-123")]
    [InlineData(1230d, "1.23k")]
    [InlineData(1000d, "1 k")]
    [InlineData(1000d, "1 kilo")]
    [InlineData(1E-3, "1milli")]
    public void FromMetric(double expected, string input) =>
        Assert.Equal(expected, input.FromMetric());

    /// <summary>
    /// Tests the FromMetric method with invalid inputs.
    /// </summary>
    /// <param name="input">The input string to convert from metric.</param>
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    [InlineData("12yy")]
    [InlineData("-8e")]
    [InlineData("0.12c")]
    [InlineData("0.02l")]
    [InlineData("0.12kilkilo")]
    [InlineData("0.02alois")]
    public void FromMetricOnInvalid(string input) =>
        Assert.Throws<ArgumentException>(() => input.FromMetric());

    /// <summary>
    /// Tests the FromMetric method with a null input.
    /// </summary>
    [Fact]
    public void FromMetricOnNull() =>
        Assert.Throws<ArgumentNullException>(() =>
            MetricNumeralExtensions.FromMetric(null!));

    /// <summary>
    /// Tests all symbols by converting them to and from metric.
    /// </summary>
    /// <param name="e">The exponent to test.</param>
    [Theory]
    [MemberData(nameof(SymbolRange))]
    public void TestAllSymbols(int e)
    {
        var origin = Math.Pow(10, e);
        var to = origin.ToMetric();
        var from = to.FromMetric();

        var c = Equals(
            origin.ToString("0.##E+0", CultureInfo.InvariantCulture),
            from.ToString("0.##E+0", CultureInfo.InvariantCulture));

        Assert.True(c);
    }

    /// <summary>
    /// Tests all symbols as integers by converting them to and from metric.
    /// </summary>
    /// <param name="exponent">The exponent to test.</param>
    [Theory]
    [InlineData(-9)]
    [InlineData(-3)]
    [InlineData(-2)]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(9)]
    public void TestAllSymbolsAsInt(int exponent)
    {
        var origin = Convert.ToInt32(Math.Pow(10, exponent));
        var isEquals = Equals(
            origin.ToString("0.##E+0", CultureInfo.InvariantCulture),
            origin
                .ToMetric()
                .FromMetric()
                .ToString("0.##E+0", CultureInfo.InvariantCulture));
        Assert.True(isEquals);
    }

    /// <summary>
    /// Tests the ToMetric method with various inputs and expected outputs.
    /// </summary>
    /// <param name="subject">The long value to convert to metric.</param>
    /// <param name="decimals">The number of decimal places to include.</param>
    /// <param name="expected">The expected string output.</param>
    [Theory]
    [InlineData(0, 0, "0")]
    [InlineData(0, 1, "0.0")]
    [InlineData(0, 3, "0.000")]
    [InlineData(0, 20, "0.00000000000000000000")]
    [InlineData(123, 0, "123")]
    [InlineData(123, 1, "123.0")]
    [InlineData(123, 3, "123.000")]
    [InlineData(123, 20, "123.00000000000000000000")]
    [InlineData(123456, null, "123.456k")]
    [InlineData(123456, 0, "123k")]
    [InlineData(123456, 1, "123.5k")]
    [InlineData(123456, 2, "123.46k")]
    [InlineData(123456, 3, "123.456k")]
    [InlineData(123456, 20, "123.45600000000000000000k")]
    [InlineData(123456789, null, "123.456789M")]
    [InlineData(123456789, 0, "123M")]
    [InlineData(123456789, 1, "123.5M")]
    [InlineData(123456789, 2, "123.46M")]
    [InlineData(123456789, 3, "123.457M")]
    [InlineData(123456789, 5, "123.45679M")]
    [InlineData(123456789, 20, "123.45678900000000000000M")]
    [InlineData(123456789987, 5, "123.45679G")]
    [InlineData(123456789987, 20, "123.45678998700000000000G")]
    [InlineData(123456789987654, 5, "123.45679T")]
    [InlineData(123456789987654, 20, "123.45678998765400000000T")]
    [InlineData(123456789987654321, 5, "123.45679P")]
    [InlineData(123456789987654321, 20, "123.45678998765432100000P")]
    [InlineData(9223372036854775807, null, "9.223372036854775807E")]
    [InlineData(9223372036854775807, 0, "9E")]
    [InlineData(9223372036854775807, 3, "9.223E")]
    [InlineData(9223372036854775807, 20, "9.22337203685477580700E")]
    [InlineData(-1, null, "-1")]
    [InlineData(-123, null, "-123")]
    [InlineData(-123456, null, "-123.456k")]
    [InlineData(-123456789, null, "-123.456789M")]
    [InlineData(-9223372036854775808, null, "-9.223372036854775808E")]
    [InlineData(-9223372036854775808, 0, "-9E")]
    [InlineData(-9223372036854775808, 3, "-9.223E")]
    [InlineData(-9223372036854775808, 20, "-9.22337203685477580800E")]
    public void TestAllSymbolsAsLong(long subject, int? decimals, string expected) =>
        Assert.Equal(expected, subject.ToMetric(decimals: decimals));

    /// <summary>
    /// Tests the ToMetric method with various inputs and expected outputs.
    /// </summary>
    /// <param name="expected">The expected string output.</param>
    /// <param name="input">The double value to convert to metric.</param>
    /// <param name="format">The format options for the conversion.</param>
    /// <param name="decimals">The number of decimal places to include.</param>
    [Theory]
    [InlineData("1.3M", 1300000, null, null)]
    [InlineData("1.3million", 1300000, MetricNumeralFormats.UseShortScaleWord, null)]
    [InlineData("1.3 million", 1300000, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseShortScaleWord, null)]
    [InlineData("1.3 million", 1300000, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseLongScaleWord, null)]
    [InlineData("0", 0d, null, null)]
    [InlineData("123", 123d, null, null)]
    [InlineData("-123", -123d, null, null)]
    [InlineData("1.23k", 1230d, null, null)]
    [InlineData("1 k", 1000d, MetricNumeralFormats.WithSpace, null)]
    [InlineData("1milli", 1E-3, MetricNumeralFormats.UseName, null)]
    [InlineData("1.23milli", 1.234E-3, MetricNumeralFormats.UseName, 2)]
    [InlineData("12.34k", 12345, null, 2)]
    [InlineData("12k", 12345, null, 0)]
    [InlineData("1M", 999500d, null, 0)]
    [InlineData("-3.9m", -3.91e-3, null, 1)]
    [InlineData("10 ", 10, MetricNumeralFormats.WithSpace, 0)]
    [InlineData("1.2", 1.23, null, 1)]
    [InlineData("1thousand", 1000d, MetricNumeralFormats.UseShortScaleWord, null)]
    [InlineData("1.23 thousand", 1230d, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseShortScaleWord, null)]
    [InlineData("1Y", 1E24, null, null)]
    [InlineData("1 yotta", 1E24, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseName, null)]
    [InlineData("1 septillion", 1E24, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseShortScaleWord, null)]
    [InlineData("1 quadrillion", 1E24, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseLongScaleWord, null)]
    [InlineData("1Z", 1E21, null, null)]
    [InlineData("1 zetta", 1E21, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseName, null)]
    [InlineData("1 sextillion", 1E21, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseShortScaleWord, null)]
    [InlineData("1 trilliard", 1E21, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseLongScaleWord, null)]
    [InlineData("1E", 1E18, null, null)]
    [InlineData("1 exa", 1E18, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseName, null)]
    [InlineData("1 quintillion", 1E18, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseShortScaleWord, null)]
    [InlineData("1 trillion", 1E18, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseLongScaleWord, null)]
    [InlineData("1P", 1E15, null, null)]
    [InlineData("1 peta", 1E15, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseName, null)]
    [InlineData("1 quadrillion", 1E15, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseShortScaleWord, null)]
    [InlineData("1 billiard", 1E15, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseLongScaleWord, null)]
    [InlineData("1T", 1E12, null, null)]
    [InlineData("1 tera", 1E12, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseName, null)]
    [InlineData("1 trillion", 1E12, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseShortScaleWord, null)]
    [InlineData("1 billion", 1E12, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseLongScaleWord, null)]
    [InlineData("1G", 1E9, null, null)]
    [InlineData("1 giga", 1E9, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseName, null)]
    [InlineData("1 billion", 1E9, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseShortScaleWord, null)]
    [InlineData("1 milliard", 1E9, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseLongScaleWord, null)]
    [InlineData("1M", 1E6, null, null)]
    [InlineData("1 mega", 1E6, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseName, null)]
    [InlineData("1 million", 1E6, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseShortScaleWord, null)]
    [InlineData("1 million", 1E6, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseLongScaleWord, null)]
    [InlineData("1k", 1E3, null, null)]
    [InlineData("1 kilo", 1E3, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseName, null)]
    [InlineData("1 thousand", 1E3, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseShortScaleWord, null)]
    [InlineData("1 thousand", 1E3, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseLongScaleWord, null)]
    [InlineData("1y", 1E-24, null, null)]
    [InlineData("1 yocto", 1E-24, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseName, null)]
    [InlineData("1 septillionth", 1E-24, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseShortScaleWord, null)]
    [InlineData("1 quadrillionth", 1E-24, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseLongScaleWord, null)]
    [InlineData("1z", 1E-21, null, null)]
    [InlineData("1 zepto", 1E-21, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseName, null)]
    [InlineData("1 sextillionth", 1E-21, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseShortScaleWord, null)]
    [InlineData("1 trilliardth", 1E-21, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseLongScaleWord, null)]
    [InlineData("1a", 1E-18, null, null)]
    [InlineData("1 atto", 1E-18, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseName, null)]
    [InlineData("1 quintillionth", 1E-18, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseShortScaleWord, null)]
    [InlineData("1 trillionth", 1E-18, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseLongScaleWord, null)]
    [InlineData("1f", 1E-15, null, null)]
    [InlineData("1 femto", 1E-15, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseName, null)]
    [InlineData("1 quadrillionth", 1E-15, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseShortScaleWord, null)]
    [InlineData("1 billiardth", 1E-15, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseLongScaleWord, null)]
    [InlineData("1p", 1E-12, null, null)]
    [InlineData("1 pico", 1E-12, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseName, null)]
    [InlineData("1 trillionth", 1E-12, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseShortScaleWord, null)]
    [InlineData("1 billionth", 1E-12, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseLongScaleWord, null)]
    [InlineData("1n", 1E-9, null, null)]
    [InlineData("1 nano", 1E-9, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseName, null)]
    [InlineData("1 billionth", 1E-9, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseShortScaleWord, null)]
    [InlineData("1 milliardth", 1E-9, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseLongScaleWord, null)]
    [InlineData("1μ", 1E-6, null, null)]
    [InlineData("1 micro", 1E-6, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseName, null)]
    [InlineData("1 millionth", 1E-6, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseShortScaleWord, null)]
    [InlineData("1 millionth", 1E-6, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseLongScaleWord, null)]
    [InlineData("1m", 1E-3, null, null)]
    [InlineData("1 milli", 1E-3, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseName, null)]
    [InlineData("1 thousandth", 1E-3, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseShortScaleWord, null)]
    [InlineData("1 thousandth", 1E-3, MetricNumeralFormats.WithSpace | MetricNumeralFormats.UseLongScaleWord, null)]
    public void ToMetric(string expected, double input, MetricNumeralFormats? format, int? decimals) =>
        Assert.Equal(expected, input.ToMetric(format, decimals));

    /// <summary>
    /// Tests the ToMetric method with invalid inputs.
    /// </summary>
    /// <param name="input">The double value to convert to metric.</param>
    [Theory]
    [InlineData(1E+27)]
    [InlineData(1E-27)]
    [InlineData(-1E+27)]
    [InlineData(-1E-27)]
    public void ToMetricOnInvalid(double input) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => input.ToMetric());
}