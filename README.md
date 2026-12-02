# DynamicComparer

[![CI](https://github.com/Digitemal/DynamicComparer/actions/workflows/ci.yml/badge.svg)](https://github.com/Digitemal/DynamicComparer/actions/workflows/ci.yml) [![NuGet](https://img.shields.io/nuget/v/Digitemal.DynamicComparer.svg)](https://www.nuget.org/packages/Digitemal.DynamicComparer) [![Downloads](https://img.shields.io/nuget/dt/Digitemal.DynamicComparer.svg)](https://www.nuget.org/packages/Digitemal.DynamicComparer) [![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

A lightweight, composable .NET library for strongly typed and dynamic property-based ordering, without custom comparer classes. It is an independent community project and is not endorsed by Microsoft or the .NET Foundation. The proposal that inspired this project is [dotnet/runtime issue 138583](https://github.com/dotnet/runtime/issues/138583).

Targets: `netstandard2.0`, `net8.0`, and `net10.0`.

## Install

```bash
dotnet add package Digitemal.DynamicComparer
dotnet add package Digitemal.DynamicComparer --prerelease
```

## Typed ordering

```csharp
var comparer = DynamicComparer<Employee>.By(x => x.Department)
    .ThenByDescending(x => x.Salary)
    .ThenBy(x => x.Id);
employees.Sort(comparer);
```

## Property paths and null placement

```csharp
var comparer = DynamicComparer<Employee>.By("Department.Company.Name", NullOrdering.Last)
    .ThenByDescending("Salary");
employees.Sort(comparer);
```

Dynamic paths resolve public readable instance properties eagerly and are case-sensitive. Validate user-controlled names against an application allowlist before creating the comparer. Getters can execute consumer code.

## Custom comparers and composition

```csharp
var names = DynamicComparer<Employee>.By(x => x.Name, StringComparer.OrdinalIgnoreCase);
IComparer<Employee> combined = names.Then(DynamicComparer<Employee>.ByDescending(x => x.Salary));
var standard = Comparer<Employee>.Create((x, y) => x.Age.CompareTo(y.Age)).ThenBy(x => x.Name);
```

## Runtime rules

```csharp
var rules = new[] {
    new OrderingRule("Department.Name", SortDirection.Ascending, NullOrdering.Last),
    new OrderingRule("Salary", SortDirection.Descending)
};
var comparer = DynamicComparer<Employee>.From(rules);
```

An empty rule list, invalid direction, null rule, or invalid path is rejected before the comparer is returned. Repeated paths are permitted.

## Collections and semantics

Any `IComparer<T>` works with `List<T>.Sort`, `Array.Sort`, `SortedSet<T>`, `SortedDictionary<TKey,TValue>`, and other comparer-taking APIs. Append a unique ID when distinct entities must not compare equal. A zero result means ordering equivalence, so sorted sets and dictionaries may collapse distinct values. `List.Sort` is unstable; LINQ `OrderBy` uses key sorting and has different execution and stability behavior. `IComparer<T>` is not `IEqualityComparer<T>` and cannot generally be translated to SQL by `IQueryable` providers. `Enumerable.OrderBy` accepts a key selector (identity can be used for values); it does not take an arbitrary comparer for the sequence itself.

## AOT, trimming, and performance

Strongly typed selector rules are intended for Native AOT use. String paths depend on reflection metadata and runtime expression compilation; no unrestricted trimming/AOT guarantee is made for them. Benchmarks use BenchmarkDotNet; consult [performance notes](docs/performance/PERFORMANCE-CONTRACT.md) for methodology. No performance superiority claim is made without committed measurements.

Thread safety follows immutable comparer state when supplied selectors/comparers are themselves thread-safe. See [API specification](docs/api/PUBLIC-API-SPECIFICATION.md), [contributing](CONTRIBUTING.md), and [release procedure](docs/publishing/RELEASE-PROCEDURE.md).

## GitHub Packages

The feed is `https://nuget.pkg.github.com/Digitemal/index.json`. Consumers need an authenticated NuGet source and appropriate package access; do not place tokens in source files. See [setup](docs/publishing/GITHUB-PACKAGES-SETUP.md).

For ASP.NET Core request parameters, map a small allowlist to approved paths before creating rules; never pass arbitrary request text directly to the resolver:

```csharp
var allowed = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
{
    ["name"] = "Name",
    ["salary"] = "Salary",
    ["department"] = "Department.Name"
};
if (!allowed.TryGetValue(request.SortBy ?? "", out var path))
    return Results.BadRequest();
var comparer = DynamicComparer<Employee>.By(path);
```

This library has no ASP.NET Core dependency. `IComparer<T>` orders objects; `OrderBy` orders LINQ sequences; `IQueryable` providers may not translate this comparer; equality comparison uses `IEqualityComparer<T>` instead.
