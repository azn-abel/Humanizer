using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Represents an enumeration for testing various attributes.
/// </summary>
public enum EnumUnderTest
{
    /// <summary>
    /// Member with a description attribute.
    /// </summary>
    [Description(EnumTestsResources.MemberWithDescriptionAttribute)]
    MemberWithDescriptionAttribute,

    /// <summary>
    /// Member with a description subclass attribute.
    /// </summary>
    [DescriptionSubclass(EnumTestsResources.MemberWithDescriptionAttributeSubclass)]
    MemberWithDescriptionAttributeSubclass,

    /// <summary>
    /// Member with a custom description attribute.
    /// </summary>
    [CustomDescription(EnumTestsResources.MemberWithCustomDescriptionAttribute)]
    MemberWithCustomDescriptionAttribute,

    /// <summary>
    /// Member with an imposter description attribute.
    /// </summary>
    [ImposterDescription(42)]
    MemberWithImposterDescriptionAttribute,

    /// <summary>
    /// Member with a custom property attribute.
    /// </summary>
    [CustomProperty(EnumTestsResources.MemberWithCustomPropertyAttribute)]
    MemberWithCustomPropertyAttribute,

    /// <summary>
    /// Member without a description attribute.
    /// </summary>
    MemberWithoutDescriptionAttribute,

    /// <summary>
    /// Member represented in all capital letters.
    /// </summary>
    ALLCAPITALS,

    /// <summary>
    /// Member with a display attribute.
    /// </summary>
    [Display(Description = EnumTestsResources.MemberWithDisplayAttribute)]
    MemberWithDisplayAttribute,

    /// <summary>
    /// Member with a localized display attribute.
    /// </summary>
    [Display(Description = "MemberWithLocalizedDisplayAttribute", ResourceType = typeof(EnumTestsResources))]
    MemberWithLocalizedDisplayAttribute,

    /// <summary>
    /// Member with a display attribute without a description.
    /// </summary>
    [Display(Name = EnumTestsResources.MemberWithDisplayAttributeWithoutDescription)]
    MemberWithDisplayAttributeWithoutDescription
}

/// <summary>
/// Represents an enumeration for custom locator testing.
/// </summary>
public enum EnumForCustomLocator
{
    /// <summary>
    /// Member with a custom property attribute.
    /// </summary>
    [CustomProperty(EnumTestsResources.MemberWithCustomPropertyAttribute)]
    MemberWithCustomPropertyAttribute,

    /// <summary>
    /// Member without a description attribute.
    /// </summary>
    MemberWithoutDescriptionAttribute,
}

/// <summary>
/// Contains resources for enum tests.
/// </summary>
public class EnumTestsResources
{
    /// <summary>
    /// Gets the description for the member with a description attribute.
    /// </summary>
    public const string MemberWithDescriptionAttribute = "Some Description";

    /// <summary>
    /// Gets the description for the member with a description attribute subclass.
    /// </summary>
    public const string MemberWithDescriptionAttributeSubclass = "Description in Description subclass";

    /// <summary>
    /// Gets the description for the member with a custom description attribute.
    /// </summary>
    public const string MemberWithCustomDescriptionAttribute = "Description in custom Description attribute";

    /// <summary>
    /// Gets the description for the member with an imposter description attribute.
    /// </summary>
    public const string MemberWithImposterDescriptionAttribute = "Member with imposter description attribute";

    /// <summary>
    /// Gets the description for the member with a custom property attribute.
    /// </summary>
    public const string MemberWithCustomPropertyAttribute = "Description in custom property attribute";

    /// <summary>
    /// Gets the sentence for the member without a description attribute.
    /// </summary>
    public const string MemberWithoutDescriptionAttributeSentence = "Member without description attribute";

    /// <summary>
    /// Gets the title for the member without a description attribute.
    /// </summary>
    public const string MemberWithoutDescriptionAttributeTitle = "Member Without Description Attribute";

    /// <summary>
    /// Gets the lowercase representation for the member without a description attribute.
    /// </summary>
    public const string MemberWithoutDescriptionAttributeLowerCase = "member without description attribute";

    /// <summary>
    /// Gets the description from the display attribute.
    /// </summary>
    public const string MemberWithDisplayAttribute = "Description from Display attribute";

    /// <summary>
    /// Gets the description for the display attribute without a description.
    /// </summary>
    public const string MemberWithDisplayAttributeWithoutDescription = "Displayattribute without description";

    /// <summary>
    /// Gets the localized description from the display attribute.
    /// </summary>
    public static string MemberWithLocalizedDisplayAttribute => "Localized description from Display attribute";
}

/// <summary>
/// Attribute to specify an imposter description for an enum member.
/// </summary>
[AttributeUsage(AttributeTargets.Field)]
public class ImposterDescriptionAttribute(int description) :
    Attribute
{
    /// <summary>
    /// Gets or sets the description for the imposter.
    /// </summary>
    public int Description { get; set; } = description;
}

/// <summary>
/// Attribute to specify a custom description for an enum member.
/// </summary>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Method)]
public class CustomDescriptionAttribute(string description) :
    Attribute
{
    /// <summary>
    /// Gets or sets the custom description.
    /// </summary>
    public string Description { get; set; } = description;
}

/// <summary>
/// Attribute to specify a description subclass for an enum member.
/// </summary>
[AttributeUsage(AttributeTargets.Field)]
public class DescriptionSubclassAttribute(string description) :
    DescriptionAttribute(description)
{
    /// <summary>
    /// Gets the overridden description.
    /// </summary>
    public override string Description => "Overridden " + base.Description;
}

/// <summary>
/// Attribute to specify a custom property for an enum member.
/// </summary>
[AttributeUsage(AttributeTargets.Field)]
public class CustomPropertyAttribute(string info) :
    Attribute
{
    /// <summary>
    /// Gets or sets the custom property information.
    /// </summary>
    public string Info { get; set; } = info;
}