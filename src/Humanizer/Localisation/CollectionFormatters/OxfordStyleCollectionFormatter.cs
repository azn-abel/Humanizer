namespace Humanizer;

/// <summary>
/// Provides functionality to format collections in the Oxford style.
/// </summary>
class OxfordStyleCollectionFormatter : DefaultCollectionFormatter
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OxfordStyleCollectionFormatter"/> class.
    /// </summary>
    public OxfordStyleCollectionFormatter() : base("and") { }

    /// <summary>
    /// Gets the format string for the conjunction based on the number of items in the collection.
    /// </summary>
    /// <param name="itemCount">The number of items in the collection.</param>
    /// <returns>A format string for the conjunction.</returns>
    protected override string GetConjunctionFormatString(int itemCount) => itemCount > 2 ? "{0}, {1} {2}" : "{0} {1} {2}";
}