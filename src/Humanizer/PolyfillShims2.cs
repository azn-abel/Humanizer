#if !(NET5_0_OR_GREATER)

namespace System.Runtime.CompilerServices
{
    /// <summary>
    /// Indicates that a class, struct, or method is intrinsic to the runtime.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method)]
    internal sealed class IntrinsicAttribute : Attribute
    {
    }
}
#endif