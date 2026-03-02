using System.ComponentModel.DataAnnotations;

namespace Humanizer
{
    /// <summary>
    /// A static class that caches information about an enum type.
    /// </summary>
    /// <typeparam name="T">The enum type that is being cached. Must be a struct and an enum.</typeparam>
    static class EnumCache<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] T>
        where T : struct, Enum
    {
        /// <summary>
        /// The type of the enum being cached.
        /// </summary>
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)]
        static readonly Type TypeOfT = typeof(T);

        /// <summary>
        /// Information about the enum, including its zero value, humanized names, dehumanized names, values, and whether it is a bit field enum.
        /// </summary>
        static readonly (T Zero, FrozenDictionary<T, string> Humanized, FrozenDictionary<string, T> Dehumanized, FrozenSet<T> Values, bool IsBitFieldEnum) Info = CreateInfo();

        /// <summary>
        /// Creates the information cache for the enum.
        /// </summary>
        /// <returns>A tuple containing the zero value, humanized names, dehumanized names, values, and whether it is a bit field enum.</returns>
        private static (T Zero, FrozenDictionary<T, string> Humanized, FrozenDictionary<string, T> Dehumanized, FrozenSet<T> Values, bool IsBitFieldEnum) CreateInfo()
        {
            var valuesArray = Enum.GetValues<T>();
            var zero = (T)Convert.ChangeType(Enum.ToObject(TypeOfT, 0), TypeOfT);
            var count = valuesArray.Length;
            var humanized = new Dictionary<T, string>(count);
            var dehumanized = new Dictionary<string, T>(count, StringComparer.OrdinalIgnoreCase);
            foreach (var value in valuesArray)
            {
                var description = GetDescription(value);
                humanized[value] = description;
                dehumanized[description] = value;
            }

            var isBitFieldEnum = TypeOfT.GetCustomAttribute<FlagsAttribute>() != null;
            return (
                zero,
                humanized.ToFrozenDictionary(),
                dehumanized.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase),
                valuesArray.ToFrozenSet(),
                isBitFieldEnum);
        }

        /// <summary>
        /// Gets the cached information about the enum.
        /// </summary>
        /// <returns>A tuple containing the zero value, humanized names, and values of the enum.</returns>
        public static (T Zero, FrozenDictionary<T, string> Humanized, FrozenSet<T> Values) GetInfo() =>
            (Info.Zero, Info.Humanized, Info.Values);

        /// <summary>
        /// Gets the dehumanized names of the enum.
        /// </summary>
        /// <returns>A frozen dictionary mapping dehumanized names to enum values.</returns>
        public static FrozenDictionary<string, T> GetDehumanized() =>
            Info.Dehumanized;

        /// <summary>
        /// Determines whether the specified enum value should be treated as a flags enum.
        /// </summary>
        /// <param name="input">The enum value to check.</param>
        /// <returns><c>true</c> if the value should be treated as a flags enum; otherwise, <c>false</c>.</returns>
        public static bool TreatAsFlags(T input)
        {
            if (!Info.IsBitFieldEnum)
            {
                return false;
            }

            return !Enum.IsDefined(TypeOfT, input);
        }

        /// <summary>
        /// Gets the description for a given enum value.
        /// </summary>
        /// <param name="input">The enum value for which to get the description.</param>
        /// <returns>The description of the enum value.</returns>
        static string GetDescription(T input)
        {
#if NET5_0_OR_GREATER
            var caseName = Enum.GetName(input)!;
#else
            var caseName = Enum.GetName(TypeOfT, input)!;
#endif
            var member = TypeOfT.GetField(caseName)!;

            if (TryGetDescription(member, out var description))
            {
                return description;
            }

            return caseName.Humanize();
        }

        /// <summary>
        /// Tries to get the description from the member info.
        /// </summary>
        /// <param name="member">The member info to retrieve the description from.</param>
        /// <param name="description">The output description if found; otherwise, <c>null</c>.</param>
        /// <returns><c>true</c> if the description was found; otherwise, <c>false</c>.</returns>
        [UnconditionalSuppressMessage("Trimming", "IL2072", Justification = "Reflection over attribute properties is intentional and documented.")]
        static bool TryGetDescription(MemberInfo member, [NotNullWhen(true)] out string? description)
        {
            var displayAttribute = member.GetCustomAttribute<DisplayAttribute>();
            if (displayAttribute != null)
            {
                description = displayAttribute.GetDescription() ?? displayAttribute.GetName();

                return description != null;
            }

            foreach (var attr in member.GetCustomAttributes())
            {
#pragma warning disable IL2072 // Target parameter argument does not satisfy 'DynamicallyAccessedMembersAttribute' in call to target method. The return value of the source method does not have matching annotations.
                var attrType = attr.GetType();
                foreach (var property in attrType.GetRuntimeProperties())
#pragma warning restore IL2072
                {
                    if (property.PropertyType == typeof(string) &&
                        Configurator.EnumDescriptionPropertyLocator(property))
                    {
                        description = (string)property.GetValue(attr, null)!;
                        return true;
                    }
                }
            }

            description = null;
            return false;
        }
    }
}