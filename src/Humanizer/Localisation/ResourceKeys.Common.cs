namespace Humanizer;

/// <summary>
/// Provides a set of resource keys for localization.
/// </summary>
public partial class ResourceKeys
{
    /// <summary>
    /// Validates that the specified count is not negative.
    /// </summary>
    /// <param name="count">The count to validate.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the count is negative.</exception>
    static void ValidateRange(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count, nameof(count));
    }
}