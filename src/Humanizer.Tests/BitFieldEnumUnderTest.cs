using System.ComponentModel.DataAnnotations;

/// <summary>
/// Represents a set of bit field flags for testing purposes.
/// </summary>
[Flags]
public enum BitFieldEnumUnderTest : int
{
    /// <summary>
    /// Represents no flags set.
    /// </summary>
    [Display(Description = BitFlagEnumTestsResources.None)]
    NONE = 0,

    /// <summary>
    /// Represents the red flag.
    /// </summary>
    [Display(Description = BitFlagEnumTestsResources.MemberWithSingleWordDisplayAttribute)]
    RED = 1,

    /// <summary>
    /// Represents the dark gray flag.
    /// </summary>
    [Display(Description = BitFlagEnumTestsResources.MemberWithMultipleWordDisplayAttribute)]
    DARK_GRAY = 2
}

/// <summary>
/// Represents a set of short bit field flags for testing purposes.
/// </summary>
[Flags]
public enum ShortBitFieldEnumUnderTest : short
{
    /// <summary>
    /// Represents the red flag.
    /// </summary>
    [Display(Description = BitFlagEnumTestsResources.MemberWithSingleWordDisplayAttribute)]
    RED = 1,

    /// <summary>
    /// Represents the dark gray flag.
    /// </summary>
    [Display(Description = BitFlagEnumTestsResources.MemberWithMultipleWordDisplayAttribute)]
    DARK_GRAY = 2
}

/// <summary>
/// Contains resources for bit flag enum tests.
/// </summary>
public class BitFlagEnumTestsResources
{
    /// <summary>
    /// The string representation for no flags set.
    /// </summary>
    public const string None = "None";

    /// <summary>
    /// The string representation for the member with a single word display attribute.
    /// </summary>
    public const string MemberWithSingleWordDisplayAttribute = "Red";

    /// <summary>
    /// The string representation for the member with a multiple word display attribute.
    /// </summary>
    public const string MemberWithMultipleWordDisplayAttribute = "Dark Gray";

    /// <summary>
    /// The expected result when both values are XORed.
    /// </summary>
    public const string ExpectedResultWhenBothValuesXored = "Red and Dark Gray";
}