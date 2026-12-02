using Digitemal.DynamicComparer.Internal;
using System.Runtime.CompilerServices;
#if NET8_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
#endif

namespace Digitemal.DynamicComparer;

/// <summary>Factory methods for property-based comparers.</summary>
public static class DynamicComparer
{
    /// <summary>Creates an ascending comparer for a selected key.</summary>
    public static DynamicComparer<T> By<T, TKey>(Func<T, TKey> selector, IComparer<TKey>? comparer = null) => DynamicComparer<T>.By(selector, comparer);
    /// <summary>Creates a descending comparer for a selected key.</summary>
    public static DynamicComparer<T> ByDescending<T, TKey>(Func<T, TKey> selector, IComparer<TKey>? comparer = null) => DynamicComparer<T>.ByDescending(selector, comparer);
}

/// <summary>An immutable lexicographic comparer composed from typed or property-path rules.</summary>
public sealed class DynamicComparer<T> : Comparer<T>
{
    private static readonly bool IsValueType = typeof(T).IsValueType;
    private static readonly bool IsNullableValueType = Nullable.GetUnderlyingType(typeof(T)) is not null;
    private Func<T, T, int>[]? _rules;
    private readonly Func<T, T, int>? _singleRule;
    private readonly DynamicComparer<T>? _left;
    private readonly DynamicComparer<T>? _right;
    private readonly bool _reverseRoot;
    private DynamicComparer(Func<T, T, int>[] rules, bool reverseRoot = false)
    {
        _rules = rules;
        _singleRule = rules.Length == 1 ? rules[0] : null;
        _reverseRoot = reverseRoot;
    }
    private DynamicComparer(DynamicComparer<T> left, DynamicComparer<T> right, bool reverseRoot)
    {
        _left = left;
        _right = right;
        _reverseRoot = reverseRoot;
    }

    /// <summary>Creates an ascending comparer using a strongly typed key selector.</summary>
    public static DynamicComparer<T> By<TKey>(Func<T, TKey> selector, IComparer<TKey>? comparer = null) => CreateTyped(selector, comparer, false);
    /// <summary>Creates a descending comparer using a strongly typed key selector.</summary>
    public static DynamicComparer<T> ByDescending<TKey>(Func<T, TKey> selector, IComparer<TKey>? comparer = null) => CreateTyped(selector, comparer, true);
    /// <summary>Creates an ascending comparer from a public property path.</summary>
#if NET8_0_OR_GREATER
    [RequiresUnreferencedCode("String property paths require public property metadata to be preserved.")]
    [RequiresDynamicCode("String property paths compile runtime accessors and are not supported by Native AOT.")]
#endif
    public static DynamicComparer<T> By(string propertyPath, NullOrdering nullOrdering = NullOrdering.Default) => CreateDynamicPath(propertyPath, nullOrdering, false);
    /// <summary>Creates a descending comparer from a public property path.</summary>
#if NET8_0_OR_GREATER
    [RequiresUnreferencedCode("String property paths require public property metadata to be preserved.")]
    [RequiresDynamicCode("String property paths compile runtime accessors and are not supported by Native AOT.")]
#endif
    public static DynamicComparer<T> ByDescending(string propertyPath, NullOrdering nullOrdering = NullOrdering.Default) => CreateDynamicPath(propertyPath, nullOrdering, true);
    /// <summary>Creates a property-path comparer with a key-specific comparer.</summary>
#if NET8_0_OR_GREATER
    [RequiresUnreferencedCode("String property paths require public property metadata to be preserved.")]
    [RequiresDynamicCode("String property paths compile runtime accessors and are not supported by Native AOT.")]
#endif
    public static DynamicComparer<T> By<TKey>(string propertyPath, IComparer<TKey> comparer, NullOrdering nullOrdering = NullOrdering.Default) => CreatePath(propertyPath, comparer ?? throw new ArgumentNullException(nameof(comparer)), nullOrdering, false);

    /// <summary>Creates a comparer from runtime ordering rules, validating every rule before return.</summary>
#if NET8_0_OR_GREATER
    [RequiresUnreferencedCode("String property paths require public property metadata to be preserved.")]
    [RequiresDynamicCode("String property paths compile runtime accessors and are not supported by Native AOT.")]
#endif
    public static DynamicComparer<T> From(IEnumerable<OrderingRule> rules)
    {
        if (rules is null) throw new ArgumentNullException(nameof(rules));
        var materialized = rules.ToArray();
        if (materialized.Length == 0) throw new ArgumentException("At least one ordering rule is required.", nameof(rules));
        var comparisons = new List<Func<T, T, int>>(materialized.Length);
        foreach (var rule in materialized)
        {
            if (rule is null) throw new ArgumentException("Ordering rules cannot contain null.", nameof(rules));
            if (rule.Direction is not SortDirection.Ascending and not SortDirection.Descending) throw new ArgumentOutOfRangeException(nameof(rules), "A rule has an invalid sort direction.");
            var next = rule.Direction == SortDirection.Ascending ? By(rule.PropertyPath, rule.NullOrdering) : ByDescending(rule.PropertyPath, rule.NullOrdering);
            comparisons.AddRange(next.GetRules());
        }
        return new DynamicComparer<T>(comparisons.ToArray());
    }

    /// <summary>Appends an ascending typed key rule without changing this comparer.</summary>
    public DynamicComparer<T> ThenBy<TKey>(Func<T, TKey> selector, IComparer<TKey>? comparer = null) => Append(CreateTyped(selector, comparer, false));
    /// <summary>Appends a descending typed key rule without changing this comparer.</summary>
    public DynamicComparer<T> ThenByDescending<TKey>(Func<T, TKey> selector, IComparer<TKey>? comparer = null) => Append(CreateTyped(selector, comparer, true));
    /// <summary>Appends an ascending property-path rule.</summary>
#if NET8_0_OR_GREATER
    [RequiresUnreferencedCode("String property paths require public property metadata to be preserved.")]
    [RequiresDynamicCode("String property paths compile runtime accessors and are not supported by Native AOT.")]
#endif
    public DynamicComparer<T> ThenBy(string propertyPath, NullOrdering nullOrdering = NullOrdering.Default) => Append(By(propertyPath, nullOrdering));
    /// <summary>Appends a descending property-path rule.</summary>
#if NET8_0_OR_GREATER
    [RequiresUnreferencedCode("String property paths require public property metadata to be preserved.")]
    [RequiresDynamicCode("String property paths compile runtime accessors and are not supported by Native AOT.")]
#endif
    public DynamicComparer<T> ThenByDescending(string propertyPath, NullOrdering nullOrdering = NullOrdering.Default) => Append(ByDescending(propertyPath, nullOrdering));
    /// <summary>Appends an ascending property-path rule with a typed comparer.</summary>
#if NET8_0_OR_GREATER
    [RequiresUnreferencedCode("String property paths require public property metadata to be preserved.")]
    [RequiresDynamicCode("String property paths compile runtime accessors and are not supported by Native AOT.")]
#endif
    public DynamicComparer<T> ThenBy<TKey>(string propertyPath, IComparer<TKey> comparer, NullOrdering nullOrdering = NullOrdering.Default) => Append(By(propertyPath, comparer, nullOrdering));

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int Compare(T? x, T? y)
    {
        if (!IsValueType)
        {
            if (ReferenceEquals(x, y)) return 0;
            if (x is null) return _reverseRoot ? 1 : -1;
            if (y is null) return _reverseRoot ? -1 : 1;
        }
        else if (IsNullableValueType)
        {
            if (EqualityComparer<T>.Default.Equals(x!, default!)) return EqualityComparer<T>.Default.Equals(y!, default!) ? 0 : (_reverseRoot ? 1 : -1);
            if (EqualityComparer<T>.Default.Equals(y!, default!)) return _reverseRoot ? -1 : 1;
        }
        if (_singleRule is not null)
        {
            return _singleRule(x!, y!);
        }
        var rules = Volatile.Read(ref _rules) ?? ResolveRules();
        for (var i = 0; i < rules.Length; i++)
        {
            var result = rules[i](x!, y!);
            if (result != 0) return result;
        }
        return 0;
    }

    /// <summary>Reverses the complete relation.</summary>
    public DynamicComparer<T> Reverse() => new(GetRules().Select<Func<T, T, int>, Func<T, T, int>>(r => (x, y) => ReverseSign(r(x, y))).ToArray(), !_reverseRoot);

    private DynamicComparer<T> Append(DynamicComparer<T> other) => new(this, other, _reverseRoot);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private Func<T, T, int>[] ResolveRules()
    {
        var cached = Volatile.Read(ref _rules);
        if (cached is not null) return cached;

        var pending = new Stack<DynamicComparer<T>>();
        var flattened = new List<Func<T, T, int>>();
        pending.Push(this);
        while (pending.Count != 0)
        {
            var current = pending.Pop();
            var currentRules = Volatile.Read(ref current._rules);
            if (currentRules is not null)
            {
                flattened.AddRange(currentRules);
                continue;
            }

            pending.Push(current._right ?? throw new InvalidOperationException("A comparison pipeline is incomplete."));
            pending.Push(current._left ?? throw new InvalidOperationException("A comparison pipeline is incomplete."));
        }

        var resolved = flattened.ToArray();
        return Interlocked.CompareExchange(ref _rules, resolved, null) ?? resolved;
    }

    private Func<T, T, int>[] GetRules() => Volatile.Read(ref _rules) ?? ResolveRules();
    private static int ReverseSign(int value) => value == int.MinValue ? int.MaxValue : value == int.MaxValue ? int.MinValue : -value;
    private static DynamicComparer<T> CreateTyped<TKey>(Func<T, TKey> selector, IComparer<TKey>? comparer, bool descending)
    {
        if (selector is null) throw new ArgumentNullException(nameof(selector));
        if (comparer is null && !SupportsDefaultComparison<TKey>())
            throw new ArgumentException($"Key type '{typeof(TKey)}' is not comparable. Supply an IComparer<TKey>.", nameof(selector));
        comparer ??= Comparer<TKey>.Default;
        return new(new Func<T, T, int>[] { (x, y) => { var result = comparer.Compare(selector(x), selector(y)); return descending ? ReverseSign(result) : result; } });
    }
#if NET8_0_OR_GREATER
    [RequiresUnreferencedCode("String property paths require public property metadata to be preserved.")]
    [RequiresDynamicCode("String property paths compile runtime accessors and are not supported by Native AOT.")]
#endif
    private static DynamicComparer<T> CreatePath<TKey>(string path, IComparer<TKey>? comparer, NullOrdering nullOrdering, bool descending)
    {
        if (nullOrdering is not NullOrdering.Default and not NullOrdering.First and not NullOrdering.Last) throw new ArgumentOutOfRangeException(nameof(nullOrdering));
        var type = PropertyPathResolver.GetValueType<T>(path);
        if (comparer is not null && !IsComparerCompatible(typeof(TKey), type)) throw new ArgumentException($"Comparer key type '{typeof(TKey)}' is incompatible with property type '{type}' for path '{path}'.", nameof(comparer));
        if (comparer is null && !SupportsDefaultComparison(type)) throw new ArgumentException($"Property path '{path}' has non-comparable key type '{type}'. Supply an IComparer<TKey>.", nameof(path));
        var getter = PropertyPathResolver.CreateTyped<T, TKey>(path, out _);
        comparer ??= Comparer<TKey>.Default;
        Func<T, T, int> comparison = (x, y) =>
        {
            var a = getter(x); var b = getter(y);
            if (a.IsNull || b.IsNull)
            {
                if (a.IsNull && b.IsNull) return 0;
                if (nullOrdering == NullOrdering.First) return a.IsNull ? -1 : 1;
                if (nullOrdering == NullOrdering.Last) return a.IsNull ? 1 : -1;
            }
            var value = comparer.Compare(a.Value, b.Value);
            return descending ? ReverseSign(value) : value;
        };
        return new(new Func<T, T, int>[] { comparison });
    }

#if NET8_0_OR_GREATER
    [RequiresUnreferencedCode("String property paths require public property metadata to be preserved.")]
    [RequiresDynamicCode("String property paths close a generic accessor for the discovered key type.")]
#endif
    private static DynamicComparer<T> CreateDynamicPath(string path, NullOrdering nullOrdering, bool descending)
    {
        if (nullOrdering is not NullOrdering.Default and not NullOrdering.First and not NullOrdering.Last) throw new ArgumentOutOfRangeException(nameof(nullOrdering));
        var keyType = PropertyPathResolver.GetValueType<T>(path);
        var method = typeof(DynamicComparer<T>).GetMethod(nameof(CreateDynamicPathCore), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!;
        try { return (DynamicComparer<T>)method.MakeGenericMethod(keyType).Invoke(null, new object?[] { path, nullOrdering, descending })!; }
        catch (System.Reflection.TargetInvocationException exception) when (exception.InnerException is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
            throw;
        }
    }

#if NET8_0_OR_GREATER
    [RequiresUnreferencedCode("String property paths require public property metadata to be preserved.")]
    [RequiresDynamicCode("String property paths close a generic accessor for the discovered key type.")]
#endif
    private static DynamicComparer<T> CreateDynamicPathCore<TKey>(string path, NullOrdering nullOrdering, bool descending) => CreatePath<TKey>(path, null, nullOrdering, descending);
    private static bool SupportsDefaultComparison<TKey>()
    {
        var type = Nullable.GetUnderlyingType(typeof(TKey)) ?? typeof(TKey);
        return typeof(IComparable<TKey>).IsAssignableFrom(typeof(TKey)) || typeof(IComparable).IsAssignableFrom(type);
    }
#if NET8_0_OR_GREATER
    [UnconditionalSuppressMessage("Trimming", "IL2070", Justification = "Runtime property-path type discovery is annotated RequiresUnreferencedCode at every public entry point.")]
#endif
    private static bool IsComparerCompatible(Type comparerType, Type propertyType)
    {
        if (comparerType.IsAssignableFrom(propertyType)) return true;
        var nullableUnderlying = Nullable.GetUnderlyingType(propertyType);
        return nullableUnderlying is not null && comparerType.IsAssignableFrom(nullableUnderlying);
    }
#if NET8_0_OR_GREATER
    [RequiresUnreferencedCode("The comparable interface for a dynamically discovered property type is resolved at runtime.")]
    [RequiresDynamicCode("A closed generic comparer is created for a dynamically discovered property type.")]
#endif
    private static bool SupportsDefaultComparison(Type type)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;
        return typeof(IComparable).IsAssignableFrom(type) || FindGenericComparable(type) is not null;
    }
#if NET8_0_OR_GREATER
    [RequiresUnreferencedCode("The comparable interface for a dynamically discovered property type is resolved at runtime.")]
    [RequiresDynamicCode("A closed generic comparer is created for a dynamically discovered property type.")]
#endif
    private static Func<object?, object?, int> CreateDefaultObjectComparer(Type type)
    {
        if (Nullable.GetUnderlyingType(type) is not null)
            return (Func<object?, object?, int>)CompareGenericMethod.MakeGenericMethod(type).CreateDelegate(typeof(Func<object?, object?, int>));
        var genericComparable = FindGenericComparable(type);
        if (genericComparable is null) return ObjectCompare;
        var keyType = genericComparable.GetGenericArguments()[0];
        return (Func<object?, object?, int>)CompareGenericMethod.MakeGenericMethod(keyType).CreateDelegate(typeof(Func<object?, object?, int>));
    }
#if NET8_0_OR_GREATER
    [UnconditionalSuppressMessage("Trimming", "IL2070", Justification = "Only called by annotated dynamic property-path factories; consumer metadata preservation is documented.")]
#endif
    private static Type? FindGenericComparable(Type type)
    {
        return (type.IsInterface ? new[] { type }.Concat(type.GetInterfaces()) : type.GetInterfaces())
            .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IComparable<>)
                && i.GetGenericArguments()[0].IsAssignableFrom(type));
    }
    private static readonly System.Reflection.MethodInfo CompareGenericMethod = typeof(DynamicComparer<T>).GetMethod(nameof(CompareGeneric), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!;
    private static int CompareGeneric<TKey>(object? a, object? b) => Comparer<TKey>.Default.Compare((TKey)a!, (TKey)b!);
    private static int ObjectCompare(object? a, object? b)
    {
        if (a is null) return b is null ? 0 : -1;
        if (b is null) return 1;
        if (a is IComparable comparable) return comparable.CompareTo(b);
        throw new ArgumentException($"Property key type '{a.GetType()}' is not comparable. Supply an IComparer<TKey>.");
    }
}

/// <summary>A runtime property-path ordering rule.</summary>
public sealed class OrderingRule
{
    /// <summary>Creates a rule.</summary>
    public OrderingRule(string propertyPath, SortDirection direction, NullOrdering nullOrdering = NullOrdering.Default)
    { PropertyPath = propertyPath ?? throw new ArgumentNullException(nameof(propertyPath)); Direction = direction; NullOrdering = nullOrdering; }
    /// <summary>The public property path.</summary>
    public string PropertyPath { get; }
    /// <summary>The ordering direction.</summary>
    public SortDirection Direction { get; }
    /// <summary>The null placement.</summary>
    public NullOrdering NullOrdering { get; }
}
