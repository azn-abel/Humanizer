namespace Humanizer;

/// <summary>
/// A registry of localised system components with their associated locales.
/// </summary>
/// <typeparam name="TLocaliser">The type of the localiser.</typeparam>
public class LocaliserRegistry<TLocaliser>
    where TLocaliser : class
{
    readonly Dictionary<string, Func<CultureInfo, TLocaliser>> localisersBuilder = [];
    readonly object lockObject = new();
    volatile FrozenDictionary<string, Func<CultureInfo, TLocaliser>>? frozenLocalisers;
    readonly Func<CultureInfo, TLocaliser> defaultLocaliser;
    readonly ConcurrentDictionary<string, TLocaliser> cultureSpecificCache = new();

    /// <summary>
    /// Creates a localiser registry with the default localiser set to the provided value.
    /// </summary>
    /// <param name="defaultLocaliser">The default localiser to be used.</param>
    public LocaliserRegistry(TLocaliser defaultLocaliser) =>
        this.defaultLocaliser = _ => defaultLocaliser;

    /// <summary>
    /// Creates a localiser registry with the default localiser factory set to the provided value.
    /// </summary>
    /// <param name="defaultLocaliser">The factory function to create the default localiser.</param>
    public LocaliserRegistry(Func<CultureInfo, TLocaliser> defaultLocaliser) =>
        this.defaultLocaliser = defaultLocaliser;

    /// <summary>
    /// Gets the localiser for the current thread's UI culture.
    /// </summary>
    /// <returns>The localiser for the current UI culture.</returns>
    public TLocaliser ResolveForUiCulture() =>
        ResolveForCulture(null);

    /// <summary>
    /// Gets the localiser for the specified culture.
    /// </summary>
    /// <param name="culture">The culture to retrieve localiser for. If not specified, current thread's UI culture is used.</param>
    /// <returns>The localiser for the specified culture.</returns>
    public TLocaliser ResolveForCulture(CultureInfo? culture)
    {
        var cultureInfo = culture ?? CultureInfo.CurrentUICulture;
        var cultureName = cultureInfo.Name;
        
        // Use ConcurrentDictionary with culture name (string) as key to avoid CultureInfo equality checks
        // and reduce allocations when the same culture is requested multiple times
        return cultureSpecificCache.GetOrAdd(cultureName, _ =>
        {
            var factory = FindLocaliser(cultureInfo);
            return factory(cultureInfo);
        });
    }

    /// <summary>
    /// Registers the localiser for the culture provided.
    /// </summary>
    /// <param name="localeCode">The locale code for the localiser.</param>
    /// <param name="localiser">The localiser to register.</param>
    /// <exception cref="InvalidOperationException">Thrown when attempting to register localisers after the registry has been used.</exception>
    public void Register(string localeCode, TLocaliser localiser)
    {
        lock (lockObject)
        {
            if (frozenLocalisers != null)
            {
                throw new InvalidOperationException("Cannot register localisers after the registry has been used.");
            }
            localisersBuilder[localeCode] = _ => localiser;
        }
    }

    /// <summary>
    /// Registers the localiser factory for the culture provided.
    /// </summary>
    /// <param name="localeCode">The locale code for the localiser.</param>
    /// <param name="localiser">The factory function to create the localiser.</param>
    /// <exception cref="InvalidOperationException">Thrown when attempting to register localisers after the registry has been used.</exception>
    public void Register(string localeCode, Func<CultureInfo, TLocaliser> localiser)
    {
        lock (lockObject)
        {
            if (frozenLocalisers != null)
            {
                throw new InvalidOperationException("Cannot register localisers after the registry has been used.");
            }
            localisersBuilder[localeCode] = localiser;
        }
    }

    /// <summary>
    /// Finds the localiser for the specified culture.
    /// </summary>
    /// <param name="culture">The culture to find the localiser for.</param>
    /// <returns>The localiser function for the specified culture.</returns>
    Func<CultureInfo, TLocaliser> FindLocaliser(CultureInfo culture)
    {
        // Check if already frozen (fast path without lock)
        var frozen = frozenLocalisers;
        if (frozen == null)
        {
            lock (lockObject)
            {
                // Double-check after acquiring lock
                frozen = frozenLocalisers;
                if (frozen == null)
                {
                    // Freeze the dictionary on first use for better read performance
                    frozen = localisersBuilder.ToFrozenDictionary();
                    frozenLocalisers = frozen;
                }
            }
        }

        for (var c = culture; !string.IsNullOrEmpty(c.Name); c = c.Parent)
        {
            if (frozen.TryGetValue(c.Name, out var localiser))
            {
                return localiser;
            }
        }

        return defaultLocaliser;
    }
}