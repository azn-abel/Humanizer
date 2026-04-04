#if !(NET5_0_OR_GREATER)

using System.Runtime.CompilerServices;

namespace System
{
    /// <summary>
    /// Provides static extension methods for various types to enhance functionality.
    /// </summary>
    static class PolyfillShims
    {
        // Extend the *type* ArgumentNullException with a static member
        /// <summary>
        /// Provides extension methods for the <see cref="ArgumentNullException"/> type.
        /// </summary>
        extension(ArgumentNullException)
        {
            /// <summary>
            /// Throws an <see cref="ArgumentNullException"/> if the specified argument is null.
            /// </summary>
            /// <param name="argument">The argument to check for null.</param>
            /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
            [Intrinsic]
            public static void ThrowIfNull(
                object? argument,
                [CallerArgumentExpression(nameof(argument))] string? paramName = null)
                => _ = argument ?? throw new ArgumentNullException(paramName);
        }

        /// <summary>
        /// Provides extension methods for the <see cref="ArgumentOutOfRangeException"/> type.
        /// </summary>
        extension(ArgumentOutOfRangeException)
        {
            /// <summary>
            /// Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.
            /// </summary>
            /// <param name="value">The argument to validate as non-negative.</param>
            /// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
            public static void ThrowIfNegative(int value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(paramName, value, "Argument must be non-negative.");
                }
            }
        }

        // ---- Double ----
        /// <summary>
        /// Provides extension methods for the <see cref="double"/> type.
        /// </summary>
        extension(double)
        {
            /// <summary>
            /// Determines whether the specified double-precision floating-point number is finite.
            /// </summary>
            /// <param name="x">The double-precision floating-point number to check.</param>
            /// <returns><c>true</c> if <paramref name="x"/> is finite; otherwise, <c>false</c>.</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool IsFinite(double x)
            {
                var bits = (ulong)BitConverter.DoubleToInt64Bits(x);
                return (bits & 0x7FF0_0000_0000_0000UL) != 0x7FF0_0000_0000_0000UL;
            }

            /// <summary>
            /// Determines whether the specified double-precision floating-point number is an integral value.
            /// </summary>
            /// <param name="x">The double-precision floating-point number to check.</param>
            /// <returns><c>true</c> if <paramref name="x"/> is an integral value; otherwise, <c>false</c>.</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool IsIntegral(double x)
            {
                if (!IsFinite(x))
                {
                    return false;
                }

                return x == Math.Truncate(x);
            }

            /// <summary>
            /// Determines whether the specified double-precision floating-point number is positive or negative infinity.
            /// </summary>
            /// <param name="x">The double-precision floating-point number to check.</param>
            /// <returns><c>true</c> if <paramref name="x"/> is infinity; otherwise, <c>false</c>.</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool IsInfinityFast(double x)
            {
                var bits = (ulong)BitConverter.DoubleToInt64Bits(x);
                return (bits & 0x7FFF_FFFF_FFFF_FFFFUL) == 0x7FF0_0000_0000_0000UL;
            }

            /// <summary>
            /// Determines whether the specified double-precision floating-point number is not a number (NaN).
            /// </summary>
            /// <param name="x">The double-precision floating-point number to check.</param>
            /// <returns><c>true</c> if <paramref name="x"/> is NaN; otherwise, <c>false</c>.</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool IsNaNFast(double x)
            {
                var bits = (ulong)BitConverter.DoubleToInt64Bits(x);
                return (bits & 0x7FF0_0000_0000_0000UL) == 0x7FF0_0000_0000_0000UL
                    && (bits & 0x000F_FFFF_FFFF_FFFFUL) != 0;
            }
        }

        // ---- float ----
        /// <summary>
        /// Provides extension methods for the <see cref="float"/> type.
        /// </summary>
        extension(float)
        {
            /// <summary>
            /// Determines whether the specified single-precision floating-point number is finite.
            /// </summary>
            /// <param name="x">The single-precision floating-point number to check.</param>
            /// <returns><c>true</c> if <paramref name="x"/> is finite; otherwise, <c>false</c>.</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool IsFinite(float x)
            {
                // netstandard2.0 / net48: fastest is unsafe bit-cast
                unsafe { var bits = *(uint*)&x; return (bits & 0x7F80_0000u) != 0x7F80_0000u; }
            }

            /// <summary>
            /// Determines whether the specified single-precision floating-point number is an integral value.
            /// </summary>
            /// <param name="x">The single-precision floating-point number to check.</param>
            /// <returns><c>true</c> if <paramref name="x"/> is an integral value; otherwise, <c>false</c>.</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool IsIntegral(float x)
            {
                if (!IsFinite(x))
                {
                    return false;
                }

                return x == Math.Truncate(x);
            }

            /// <summary>
            /// Determines whether the specified single-precision floating-point number is positive or negative infinity.
            /// </summary>
            /// <param name="x">The single-precision floating-point number to check.</param>
            /// <returns><c>true</c> if <paramref name="x"/> is infinity; otherwise, <c>false</c>.</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool IsInfinityFast(float x)
            {
                unsafe { var bits = *(uint*)&x; return (bits & 0x7FFF_FFFFu) == 0x7F80_0000u; }
            }

            /// <summary>
            /// Determines whether the specified single-precision floating-point number is not a number (NaN).
            /// </summary>
            /// <param name="x">The single-precision floating-point number to check.</param>
            /// <returns><c>true</c> if <paramref name="x"/> is NaN; otherwise, <c>false</c>.</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool IsNaNFast(float x)
            {
                unsafe
                {
                    var bits = *(uint*)&x;
                    var isExpAllOnes = (bits & 0x7F80_0000u) == 0x7F80_0000u;
                    var hasMantissa = (bits & 0x007F_FFFFu) != 0;
                    return isExpAllOnes && hasMantissa;
                }
            }
        }
    }
}
#endif