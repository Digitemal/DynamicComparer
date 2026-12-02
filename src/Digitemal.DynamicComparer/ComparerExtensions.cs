#if NET8_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
#endif

using Digitemal.DynamicComparer.Internal;

namespace Digitemal.DynamicComparer;

/// <summary>Composition helpers for standard .NET comparers.</summary>
public static class ComparerExtensions
{
    /// <summary>Reverses a comparer without negating potentially extreme comparison results.</summary>
    public static IComparer<T> Reverse<T>(this IComparer<T> comparer)
    {
        if (comparer is null) throw new ArgumentNullException(nameof(comparer));
        if (comparer is ReverseComparer<T> reversed) return reversed.Comparer;
        return new ReverseComparer<T>(comparer);
    }
    /// <summary>Uses the next comparer only when the first compares equal.</summary>
    public static IComparer<T> Then<T>(this IComparer<T> comparer, IComparer<T> next)
    {
        if (comparer is null) throw new ArgumentNullException(nameof(comparer));
        if (next is null) throw new ArgumentNullException(nameof(next));
        var components = new List<IComparer<T>>();
        AddComponents(components, comparer);
        AddComponents(components, next);
        return new ComparerPipeline<T>(components.ToArray());
    }
    /// <summary>Appends an ascending key selector to any comparer.</summary>
    public static IComparer<T> ThenBy<T, TKey>(this IComparer<T> comparer, Func<T, TKey> selector, IComparer<TKey>? keyComparer = null)
    {
        if (comparer is null) throw new ArgumentNullException(nameof(comparer));
        return comparer.Then(DynamicComparer<T>.By(selector, keyComparer));
    }
    /// <summary>Appends a descending key selector to any comparer.</summary>
    public static IComparer<T> ThenByDescending<T, TKey>(this IComparer<T> comparer, Func<T, TKey> selector, IComparer<TKey>? keyComparer = null)
    {
        if (comparer is null) throw new ArgumentNullException(nameof(comparer));
        return comparer.Then(DynamicComparer<T>.ByDescending(selector, keyComparer));
    }
    /// <summary>Appends an ascending public property path to any comparer.</summary>
#if NET8_0_OR_GREATER
    [RequiresUnreferencedCode("String property paths require public property metadata to be preserved.")]
    [RequiresDynamicCode("String property paths compile runtime accessors and are not supported by Native AOT.")]
#endif
    public static IComparer<T> ThenBy<T>(this IComparer<T> comparer, string propertyPath, NullOrdering nullOrdering = NullOrdering.Default)
    {
        if (comparer is null) throw new ArgumentNullException(nameof(comparer));
        return comparer.Then(DynamicComparer<T>.By(propertyPath, nullOrdering));
    }
    /// <summary>Appends a descending public property path to any comparer.</summary>
#if NET8_0_OR_GREATER
    [RequiresUnreferencedCode("String property paths require public property metadata to be preserved.")]
    [RequiresDynamicCode("String property paths compile runtime accessors and are not supported by Native AOT.")]
#endif
    public static IComparer<T> ThenByDescending<T>(this IComparer<T> comparer, string propertyPath, NullOrdering nullOrdering = NullOrdering.Default)
    {
        if (comparer is null) throw new ArgumentNullException(nameof(comparer));
        return comparer.Then(DynamicComparer<T>.ByDescending(propertyPath, nullOrdering));
    }
    private static void AddComponents<T>(List<IComparer<T>> destination, IComparer<T> comparer)
    {
        if (comparer is ComparerPipeline<T> pipeline) destination.AddRange(pipeline.Comparers);
        else destination.Add(comparer);
    }
}
