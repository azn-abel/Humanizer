[MemoryDiagnoser(false)]
/// <summary>
/// A class that contains benchmarks for enumerations.
/// </summary>
public class EnumBenchmarks
{
    /// <summary>
    /// An enumeration used for testing purposes.
    /// </summary>
    public enum EnumUnderTest
    {
        /// <summary>
        /// The member with a description attribute.
        /// </summary>
        [Description("The description")]
        MemberWithDescriptionAttribute,

        /// <summary>
        /// The member without a description attribute.
        /// </summary>
        MemberWithoutDescriptionAttribute,

        /// <summary>
        /// The member with a display attribute.
        /// </summary>
        [Display(Description = "Display value")]
        MemberWithDisplayAttribute,
    }

    /// <summary>
    /// Benchmarks the Humanize method of the EnumUnderTest enumeration.
    /// </summary>
    /// <returns>A string representation of the member with the display attribute.</returns>
    [Benchmark(Description = "Enum.Humanize")]
    public string Humanize() => EnumUnderTest.MemberWithDisplayAttribute.Humanize();

    /// <summary>
    /// Benchmarks the DehumanizeTo method for converting a string back to the EnumUnderTest enumeration.
    /// </summary>
    /// <returns>The corresponding EnumUnderTest member.</returns>
    [Benchmark(Description = "Enum.DehumanizeTo")]
    public EnumUnderTest Dehumanize() => "Display value".DehumanizeTo<EnumUnderTest>();
}