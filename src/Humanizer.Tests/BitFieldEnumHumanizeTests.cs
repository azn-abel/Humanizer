[UseCulture("en")]
/// <summary>
/// Unit tests for humanizing bit field enums.
/// </summary>
public class BitFieldEnumHumanizeTests
{
    /// <summary>
    /// Tests that a single word description attribute can be humanized.
/// </summary>
    [Fact]
    public void CanHumanizeSingleWordDescriptionAttribute() =>
        Assert.Equal(BitFlagEnumTestsResources.MemberWithSingleWordDisplayAttribute, BitFieldEnumUnderTest.RED.Humanize());

    /// <summary>
    /// Tests that a multiple word description attribute can be humanized.
/// </summary>
    [Fact]
    public void CanHumanizeMultipleWordDescriptionAttribute() =>
        Assert.Equal(BitFlagEnumTestsResources.MemberWithMultipleWordDisplayAttribute, BitFieldEnumUnderTest.DARK_GRAY.Humanize());

    /// <summary>
    /// Tests that multiple value bit field enums can be humanized.
/// </summary>
    [Fact]
    public void CanHumanizeMultipleValueBitFieldEnum()
    {
        var xoredBitFlag = BitFieldEnumUnderTest.RED | BitFieldEnumUnderTest.DARK_GRAY;
        Assert.Equal(BitFlagEnumTestsResources.ExpectedResultWhenBothValuesXored, xoredBitFlag.Humanize());
    }

    /// <summary>
    /// Tests that a short single word description attribute can be humanized.
/// </summary>
    [Fact]
    public void CanHumanizeShortSingleWordDescriptionAttribute() =>
        Assert.Equal(BitFlagEnumTestsResources.MemberWithSingleWordDisplayAttribute, ShortBitFieldEnumUnderTest.RED.Humanize());

    /// <summary>
    /// Tests that a short multiple word description attribute can be humanized.
/// </summary>
    [Fact]
    public void CanHumanizeShortMultipleWordDescriptionAttribute() =>
        Assert.Equal(BitFlagEnumTestsResources.MemberWithMultipleWordDisplayAttribute, ShortBitFieldEnumUnderTest.DARK_GRAY.Humanize());

    /// <summary>
    /// Tests that short multiple value bit field enums can be humanized.
/// </summary>
    [Fact]
    public void CanHumanizeShortMultipleValueBitFieldEnum()
    {
        var xoredBitFlag = ShortBitFieldEnumUnderTest.RED | ShortBitFieldEnumUnderTest.DARK_GRAY;
        Assert.Equal(BitFlagEnumTestsResources.ExpectedResultWhenBothValuesXored, xoredBitFlag.Humanize());
    }

    /// <summary>
    /// Tests that a bit field enum with a zero value can be humanized.
/// </summary>
    [Fact]
    public void CanHumanizeBitFieldEnumWithZeroValue() =>
        Assert.Equal(BitFlagEnumTestsResources.None, BitFieldEnumUnderTest.NONE.Humanize());
}