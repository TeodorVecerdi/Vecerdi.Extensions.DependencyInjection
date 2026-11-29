// The BCL has ArgumentNullException.ThrowIfNull since .NET 6, and a type's own static members win over extension
// members, so this would never be called there.
#if !NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace System;

internal static class ThrowIfNullPolyfill {
    extension(ArgumentNullException) {
        /// <summary>
        /// Throws an <see cref="ArgumentNullException"/> if <paramref name="argument"/> is <see langword="null"/>.
        /// </summary>
        /// <param name="argument">The reference type argument to validate as non-null.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        [HideInCallstack]
        public static void ThrowIfNull(
            [NotNull] object? argument,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        ) {
            if (argument is null) {
                Throw(paramName);
            }
        }

        [HideInCallstack]
        [DoesNotReturn]
        private static void Throw(string? paramName) => throw new ArgumentNullException(paramName);
    }
}
#endif
