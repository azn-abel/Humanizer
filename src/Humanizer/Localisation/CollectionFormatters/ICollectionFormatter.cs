namespace Humanizer;

/// <summary>
/// An interface you should implement to localize Humanize for collections.
/// </summary>
public interface ICollectionFormatter
{
    /// <summary>
    /// Formats the collection for display, calling ToString() on each object.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the collection.</typeparam>
    /// <param name="collection">The collection of elements to format.</param>
    /// <returns>A string representation of the formatted collection.</returns>
    string Humanize<T>(IEnumerable<T> collection);

    /// <summary>
    /// Formats the collection for display, calling <paramref name="objectFormatter"/> on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the collection.</typeparam>
    /// <param name="collection">The collection of elements to format.</param>
    /// <param name="objectFormatter">A function that formats each element.</param>
    /// <returns>A string representation of the formatted collection.</returns>
    string Humanize<T>(IEnumerable<T> collection, Func<T, string?> objectFormatter);

    /// <summary>
    /// Formats the collection for display, calling <paramref name="objectFormatter"/> on each element.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the collection.</typeparam>
    /// <param name="collection">The collection of elements to format.</param>
    /// <param name="objectFormatter">A function that formats each element.</param>
    /// <returns>A string representation of the formatted collection.</returns>
    string Humanize<T>(IEnumerable<T> collection, Func<T, object?> objectFormatter);

    /// <summary>
    /// Formats the collection for display, calling ToString() on each object
    /// and using <paramref name="separator"/> before the final item.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the collection.</typeparam>
    /// <param name="collection">The collection of elements to format.</param>
    /// <param name="separator">The string to use as a separator before the final item.</param>
    /// <returns>A string representation of the formatted collection.</returns>
    string Humanize<T>(IEnumerable<T> collection, string separator);

    /// <summary>
    /// Formats the collection for display, calling <paramref name="objectFormatter"/> on each element
    /// and using <paramref name="separator"/> before the final item.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the collection.</typeparam>
    /// <param name="collection">The collection of elements to format.</param>
    /// <param name="objectFormatter">A function that formats each element.</param>
    /// <param name="separator">The string to use as a separator before the final item.</param>
    /// <returns>A string representation of the formatted collection.</returns>
    string Humanize<T>(IEnumerable<T> collection, Func<T, string?> objectFormatter, string separator);

    /// <summary>
    /// Formats the collection for display, calling <paramref name="objectFormatter"/> on each element
    /// and using <paramref name="separator"/> before the final item.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the collection.</typeparam>
    /// <param name="collection">The collection of elements to format.</param>
    /// <param name="objectFormatter">A function that formats each element.</param>
    /// <param name="separator">The string to use as a separator before the final item.</param>
    /// <returns>A string representation of the formatted collection.</returns>
    string Humanize<T>(IEnumerable<T> collection, Func<T, object?> objectFormatter, string separator);
}