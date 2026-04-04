namespace Humanizer;

/// <summary>
/// Provides functionality to format collections into human-readable strings.
/// </summary>
class DefaultCollectionFormatter : ICollectionFormatter
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DefaultCollectionFormatter"/> class.
    /// </summary>
    /// <param name="defaultSeparator">The default separator to use when formatting collections.</param>
    protected string DefaultSeparator = defaultSeparator;

    /// <summary>
    /// Humanizes a collection of items using the default object formatter and separator.
    /// </summary>
    /// <typeparam name="T">The type of the items in the collection.</typeparam>
    /// <param name="collection">The collection of items to humanize.</param>
    /// <returns>A human-readable string representation of the collection.</returns>
    public virtual string Humanize<T>(IEnumerable<T> collection) =>
        Humanize(collection, o => o?.ToString(), DefaultSeparator);

    /// <summary>
    /// Humanizes a collection of items using a specified object formatter and the default separator.
    /// </summary>
    /// <typeparam name="T">The type of the items in the collection.</typeparam>
    /// <param name="collection">The collection of items to humanize.</param>
    /// <param name="objectFormatter">A function to format each object in the collection.</param>
    /// <returns>A human-readable string representation of the collection.</returns>
    public virtual string Humanize<T>(IEnumerable<T> collection, Func<T, string?> objectFormatter) =>
        Humanize(collection, objectFormatter, DefaultSeparator);

    /// <summary>
    /// Humanizes a collection of items using a specified object formatter and the default separator.
    /// </summary>
    /// <typeparam name="T">The type of the items in the collection.</typeparam>
    /// <param name="collection">The collection of items to humanize.</param>
    /// <param name="objectFormatter">A function to format each object in the collection.</param>
    /// <returns>A human-readable string representation of the collection.</returns>
    public string Humanize<T>(IEnumerable<T> collection, Func<T, object?> objectFormatter) =>
        Humanize(collection, objectFormatter, DefaultSeparator);

    /// <summary>
    /// Humanizes a collection of items using a specified separator and the default object formatter.
    /// </summary>
    /// <typeparam name="T">The type of the items in the collection.</typeparam>
    /// <param name="collection">The collection of items to humanize.</param>
    /// <param name="separator">The separator to use when formatting the collection.</param>
    /// <returns>A human-readable string representation of the collection.</returns>
    public virtual string Humanize<T>(IEnumerable<T> collection, string separator) =>
        Humanize(collection, o => o?.ToString(), separator);

    /// <summary>
    /// Humanizes a collection of items using a specified object formatter and separator.
    /// </summary>
    /// <typeparam name="T">The type of the items in the collection.</typeparam>
    /// <param name="collection">The collection of items to humanize.</param>
    /// <param name="objectFormatter">A function to format each object in the collection.</param>
    /// <param name="separator">The separator to use when formatting the collection.</param>
    /// <returns>A human-readable string representation of the collection.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the collection or objectFormatter is null.</exception>
    public virtual string Humanize<T>(IEnumerable<T> collection, Func<T, string?> objectFormatter, string separator)
    {
        ArgumentNullException.ThrowIfNull(collection);
        ArgumentNullException.ThrowIfNull(objectFormatter);

        return HumanizeDisplayStrings(
            collection.Select(objectFormatter),
            separator);
    }

    /// <summary>
    /// Humanizes a collection of items using a specified object formatter and separator.
    /// </summary>
    /// <typeparam name="T">The type of the items in the collection.</typeparam>
    /// <param name="collection">The collection of items to humanize.</param>
    /// <param name="objectFormatter">A function to format each object in the collection.</param>
    /// <param name="separator">The separator to use when formatting the collection.</param>
    /// <returns>A human-readable string representation of the collection.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the collection or objectFormatter is null.</exception>
    public string Humanize<T>(IEnumerable<T> collection, Func<T, object?> objectFormatter, string separator)
    {
        ArgumentNullException.ThrowIfNull(collection);
        ArgumentNullException.ThrowIfNull(objectFormatter);

        return HumanizeDisplayStrings(
            collection
                .Select(objectFormatter)
                .Select(o => o?.ToString()),
            separator);
    }

    /// <summary>
    /// Converts an enumerable of strings into a human-readable format using the specified separator.
    /// </summary>
    /// <param name="strings">The collection of strings to format.</param>
    /// <param name="separator">The separator to use when formatting the strings.</param>
    /// <returns>A human-readable string representation of the collection.</returns>
    private string HumanizeDisplayStrings(IEnumerable<string?> strings, string separator)
    {
        // Try to avoid ToArray for small known collections
        var itemsArray = strings
            .Select(item => item == null ? string.Empty : item.Trim())
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .ToArray();

        var count = itemsArray.Length;

        if (count == 0)
        {
            return "";
        }

        if (count == 1)
        {
            return itemsArray[0];
        }

        var conjunctionFormat = GetConjunctionFormatString(count);
        if (conjunctionFormat == "{0} {1} {2}")
        {
            // Fast path: avoid string.Format for default format
            return string.Concat(
                string.Join(", ", itemsArray, 0, itemsArray.Length - 1),
                " ",
                separator,
                " ",
                itemsArray[^1]);
        }

        return string.Format(conjunctionFormat,
            string.Join(", ", itemsArray, 0, itemsArray.Length - 1),
            separator,
            itemsArray[^1]);
    }

    /// <summary>
    /// Gets the format string for conjunction based on the number of items.
    /// </summary>
    /// <param name="itemCount">The number of items in the collection.</param>
    /// <returns>The format string for conjunction.</returns>
    protected virtual string GetConjunctionFormatString(int itemCount) => "{0} {1} {2}";
}