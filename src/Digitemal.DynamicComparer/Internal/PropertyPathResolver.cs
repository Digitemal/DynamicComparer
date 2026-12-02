using System.Runtime.CompilerServices;
using System.Linq.Expressions;
using System.Reflection;
#if NET8_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
#endif

namespace Digitemal.DynamicComparer.Internal;

internal static class PropertyPathResolver
{
    private static readonly ConditionalWeakTable<Type, PathCache> Cache = new();
    private const int CacheLimitPerType = 128;

    private sealed class PathCache
    {
        internal readonly object Gate = new();
        internal readonly Dictionary<string, ResolvedPath> Paths = new(StringComparer.Ordinal);
    }
    private sealed class ResolvedPath
    {
        internal ResolvedPath(Func<object, object?>[] segments, Type valueType, PropertyInfo[] properties) { Segments = segments; ValueType = valueType; Properties = properties; }
        internal Func<object, object?>[] Segments { get; }
        internal Type ValueType { get; }
        internal PropertyInfo[] Properties { get; }
        internal readonly Dictionary<Type, Delegate> TypedAccessors = new();
    }

#if NET8_0_OR_GREATER
    [RequiresUnreferencedCode("String property paths require public property metadata to be preserved.")]
    [RequiresDynamicCode("String property paths compile runtime accessors and are not supported by Native AOT.")]
#endif
    internal static Func<T, object?> Create<T>(string path, out Type valueType)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Property path cannot be empty or whitespace.", nameof(path));
        var resolved = GetResolved(typeof(T), path);
        var segments = resolved.Segments;
        valueType = resolved.ValueType;
        return item =>
        {
            object? current = item;
            foreach (var getter in segments)
            {
                if (current is null) return null;
                current = getter(current);
            }
            return current;
        };
    }

    internal static int GetCachedPathCount<T>()
    {
        var cache = Cache.GetValue(typeof(T), static _ => new PathCache());
        lock (cache.Gate) return cache.Paths.Count;
    }

    internal static int GetCacheLimitForTests() => CacheLimitPerType;

    internal static Type GetValueType<T>(string path) => GetResolved(typeof(T), path).ValueType;

    private static ResolvedPath GetResolved(Type root, string path)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Property path cannot be empty or whitespace.", nameof(path));
        var cache = Cache.GetValue(root, static _ => new PathCache());
        lock (cache.Gate)
        {
            if (!cache.Paths.TryGetValue(path, out var resolved))
            {
                resolved = Resolve(root, path);
                if (cache.Paths.Count >= CacheLimitPerType) cache.Paths.Clear();
                cache.Paths.Add(path, resolved);
            }
            return resolved;
        }
    }

#if NET8_0_OR_GREATER
    [RequiresUnreferencedCode("Typed dynamic property access requires preserved public model property metadata.")]
    [RequiresDynamicCode("Typed dynamic property access compiles an expression accessor.")]
#endif
    internal static Func<T, PathKey<TKey>> CreateTyped<T, TKey>(string path, out Type valueType)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Property path cannot be empty or whitespace.", nameof(path));
        var resolved = GetResolved(typeof(T), path);
        var cache = Cache.GetValue(typeof(T), static _ => new PathCache());
        lock (cache.Gate)
        {
            valueType = resolved.ValueType;
            if (!resolved.TypedAccessors.TryGetValue(typeof(TKey), out var accessor))
            {
                accessor = BuildTypedAccessor<T, TKey>(resolved.Properties);
                resolved.TypedAccessors[typeof(TKey)] = accessor;
            }
            return (Func<T, PathKey<TKey>>)accessor;
        }
    }

#if NET8_0_OR_GREATER
    [RequiresUnreferencedCode("Expression property access requires preserved property metadata.")]
    [RequiresDynamicCode("Expression accessors are compiled at runtime.")]
#endif
    private static Func<T, PathKey<TKey>> BuildTypedAccessor<T, TKey>(PropertyInfo[] properties)
    {
        var root = Expression.Parameter(typeof(T), "root");
        var variables = new List<ParameterExpression>();
        var body = new List<Expression>();
        var returnLabel = Expression.Label(typeof(PathKey<TKey>), "done");
        Expression current = root;
        foreach (var property in properties)
        {
            var currentType = current.Type;
            if (!currentType.IsValueType || Nullable.GetUnderlyingType(currentType) is not null)
            {
                Expression isNull = Nullable.GetUnderlyingType(currentType) is { } nullable
                    ? Expression.Not(Expression.Property(current, "HasValue"))
                    : Expression.Equal(current, Expression.Constant(null, currentType));
                body.Add(Expression.IfThen(isNull, Expression.Return(returnLabel, Expression.Constant(PathKey<TKey>.Null))));
                if (Nullable.GetUnderlyingType(currentType) is not null) current = Expression.Property(current, "Value");
            }
            if (properties.Length > 0 && property.DeclaringType is { } declaring && !declaring.IsAssignableFrom(current.Type)) current = Expression.Convert(current, declaring);
            var access = Expression.Property(current, property);
            var local = Expression.Variable(property.PropertyType, "value" + variables.Count);
            variables.Add(local);
            body.Add(Expression.Assign(local, access));
            current = local;
        }
        var terminalNullable = Nullable.GetUnderlyingType(current.Type);
        var terminalReference = !current.Type.IsValueType;
        Expression isTerminalNull = terminalNullable is not null
            ? Expression.Not(Expression.Property(current, "HasValue"))
            : terminalReference ? Expression.Equal(current, Expression.Constant(null, current.Type)) : Expression.Constant(false);
        Expression keyValue = terminalNullable is not null && current.Type != typeof(TKey) ? Expression.Property(current, "Value") : current;
        if (keyValue.Type != typeof(TKey)) keyValue = Expression.Convert(keyValue, typeof(TKey));
        var success = Expression.New(typeof(PathKey<TKey>).GetConstructor(new[] { typeof(bool), typeof(TKey) })!, Expression.Constant(false), keyValue);
        body.Add(Expression.IfThen(isTerminalNull, Expression.Return(returnLabel, Expression.Constant(PathKey<TKey>.Null))));
        body.Add(Expression.Return(returnLabel, success));
        body.Add(Expression.Label(returnLabel, Expression.Constant(PathKey<TKey>.Null)));
        return Expression.Lambda<Func<T, PathKey<TKey>>>(Expression.Block(variables, body), root).Compile();
    }

#if NET8_0_OR_GREATER
    [UnconditionalSuppressMessage("Trimming", "IL2070", Justification = "Dynamic property path metadata is caller-provided; public APIs require preservation and are annotated RequiresUnreferencedCode.")]
    [UnconditionalSuppressMessage("Trimming", "IL2075", Justification = "Nested property metadata is runtime-discovered; callers of dynamic paths must preserve the model graph as documented.")]
#endif
    private static ResolvedPath Resolve(Type root, string path)
    {
        var names = path.Split('.');
        if (names.Any(string.IsNullOrWhiteSpace)) throw new ArgumentException($"Property path '{path}' contains an empty segment.", nameof(path));
        var result = new List<Func<object, object?>>();
        var properties = new List<PropertyInfo>();
        var type = root;
        Type terminalType = type;
        foreach (var name in names)
        {
            var property = ResolveProperty(type, name, path);
            properties.Add(property);
            var input = Expression.Parameter(typeof(object), "instance");
            var receiver = Expression.Convert(input, property.DeclaringType ?? type);
            var access = Expression.Property(receiver, property);
            var boxed = Expression.Convert(access, typeof(object));
            result.Add(Expression.Lambda<Func<object, object?>>(boxed, input).Compile());
            terminalType = property.PropertyType;
            type = Nullable.GetUnderlyingType(terminalType) ?? terminalType;
        }
        return new ResolvedPath(result.ToArray(), terminalType, properties.ToArray());
    }

#if NET8_0_OR_GREATER
    [UnconditionalSuppressMessage("Trimming", "IL2070", Justification = "This resolver is only reached from annotated string-path APIs; consumers must preserve the complete model property graph.")]
#endif
    private static PropertyInfo ResolveProperty(Type type, string name, string path)
    {
        IEnumerable<Type> hierarchy;
        if (type.IsInterface)
        {
            hierarchy = new[] { type }.Concat(type.GetInterfaces()).Distinct();
        }
        else
        {
            var types = new List<Type>();
            for (var current = type; current is not null; current = current.BaseType) types.Add(current);
            hierarchy = types;
        }

        var candidates = hierarchy
            .SelectMany(candidate => candidate.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(property => property.Name == name)
            .Distinct()
            .ToArray();

        // A virtual override is one logical property; a hidden/new member with the same name is ambiguous.
        var logical = new List<PropertyInfo>();
        foreach (var candidate in candidates)
        {
            var getter = candidate.GetMethod;
            var baseDefinition = getter is { IsVirtual: true } ? getter.GetBaseDefinition() : getter;
            if (logical.Any(existing =>
            {
                var existingGetter = existing.GetMethod;
                var existingBase = existingGetter is { IsVirtual: true } ? existingGetter.GetBaseDefinition() : existingGetter;
                return ReferenceEquals(existingBase, baseDefinition) || existingBase == baseDefinition;
            })) continue;
            logical.Add(candidate);
        }

        if (logical.Count != 1)
            throw new ArgumentException($"Property path '{path}' cannot resolve an unambiguous public property '{name}' on '{type}'.", nameof(path));

        var property = logical[0];
        if (property.GetIndexParameters().Length != 0 || property.GetMethod is not { IsPublic: true, IsStatic: false })
            throw new ArgumentException($"Property path '{path}' requires a public readable instance property '{name}' on '{type}'.", nameof(path));
        return property;
    }

}

internal readonly struct PathKey<TKey>
{
    public PathKey(bool isNull, TKey value) { IsNull = isNull; Value = value; }
    internal bool IsNull { get; }
    internal TKey Value { get; }
    internal static PathKey<TKey> Null => new(true, default!);
}
