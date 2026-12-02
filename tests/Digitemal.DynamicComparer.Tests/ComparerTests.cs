using Digitemal.DynamicComparer;
using Xunit;

public class ComparerTests
{
    private sealed record Item(string Name, int Rank, Group? Group);
    private sealed record Group(string Name);

    [Fact]
    public void Typed_and_composite_rules_sort_lexicographically()
    {
        var values = new[] { new Item("b", 2, null), new Item("a", 3, null), new Item("a", 1, null) };
        Array.Sort(values, DynamicComparer<Item>.By(x => x.Name).ThenByDescending(x => x.Rank));
        Assert.Equal(new[] { 3, 1, 2 }, values.Select(x => x.Rank));
    }
    [Fact]
    public void Dynamic_nested_null_policy_and_runtime_rules_work()
    {
        var comparer = DynamicComparer<Item>.From(new[] { new OrderingRule("Group.Name", SortDirection.Ascending, NullOrdering.Last), new OrderingRule("Name", SortDirection.Descending) });
        var values = new[] { new Item("z", 0, null), new Item("b", 0, new Group("A")), new Item("a", 0, new Group("A")) };
        Array.Sort(values, comparer);
        Assert.Equal(new[] { "b", "a", "z" }, values.Select(x => x.Name));
    }
    [Fact]
    public void Reverse_handles_extreme_results()
    {
        var c = Comparer<int>.Create((x, y) => x < y ? int.MinValue : x > y ? int.MaxValue : 0).Reverse();
        Assert.True(c.Compare(1, 2) > 0);
    }
    [Fact] public void Invalid_paths_fail_at_construction() => Assert.Throws<ArgumentException>(() => DynamicComparer<Item>.By("Missing"));
}

public class AdvancedComparerTests
{
    private interface IHasValue { int Value { get; } }
    private class Base : IHasValue { public int Value { get; init; } public string Name { get; init; } = ""; }
    private sealed class Derived : Base { }
    private readonly record struct Point(int X, int Y);
    private sealed record Holder(Base? Child);

    [Fact]
    public void Struct_and_interface_property_paths_work()
    {
        var points = new[] { new Point(2, 0), new Point(1, 1) };
        Array.Sort(points, DynamicComparer<Point>.By(p => p.X));
        Assert.Equal(1, points[0].X);
        var items = new[] { new Base { Value = 2 }, new Base { Value = 1 } };
        Array.Sort(items, DynamicComparer<Base>.By("Value"));
        Assert.Equal(1, items[0].Value);
        IHasValue[] interfaceItems = new IHasValue[] { new Base { Value = 2 }, new Base { Value = 1 } };
        Array.Sort(interfaceItems, DynamicComparer<IHasValue>.By("Value"));
        Assert.Equal(1, interfaceItems[0].Value);
        Derived[] inherited = new Derived[] { new() { Name = "z" }, new() { Name = "a" } };
        Array.Sort(inherited, DynamicComparer<Derived>.By("Name"));
        Assert.Equal("a", inherited[0].Name);
    }

    [Fact]
    public void Reverse_reverses_null_roots_and_twice_restores_relation()
    {
        IComparer<string?> comparer = DynamicComparer<string?>.By(x => x);
        var reversed = comparer.Reverse();
        Assert.True(reversed.Compare(null, "a") > 0);
        Assert.Equal(comparer.Compare("a", "b"), reversed.Reverse().Compare("a", "b"));
    }

    [Fact]
    public void Typed_composition_is_immutable_and_short_circuits()
    {
        var calls = 0;
        var original = DynamicComparer<int>.By(x => x);
        var composed = original.ThenBy(x => { calls++; return x; });
        Assert.NotSame(original, composed);
        Assert.Equal(0, composed.Compare(1, 1));
        Assert.Equal(2, calls);
        calls = 0;
        Assert.NotEqual(0, composed.Compare(1, 2));
        Assert.Equal(0, calls);
    }

    [Fact]
    public void Runtime_rules_validate_entire_sequence()
    {
        Assert.Throws<ArgumentException>(() => DynamicComparer<Base>.From(Array.Empty<OrderingRule>()));
        Assert.Throws<ArgumentException>(() => DynamicComparer<Base>.From(new OrderingRule[] { new("Name", SortDirection.Ascending), new("Missing", SortDirection.Ascending) }));
        Assert.Throws<ArgumentException>(() => DynamicComparer<Base>.By("Name..Length"));
    }

    [Fact]
    public void Nested_null_intermediate_is_ordered_without_throwing()
    {
        var comparer = DynamicComparer<Holder>.By("Child.Name", NullOrdering.Last);
        Assert.True(comparer.Compare(new Holder(null), new Holder(new Base { Name = "x" })) > 0);
    }

    [Fact]
    public void Concurrent_construction_and_comparison_are_safe()
    {
        Parallel.For(0, 1000, i =>
        {
            var comparer = DynamicComparer<Base>.By("Name").ThenBy(x => x.Value);
            if (comparer.Compare(new Base { Name = "a" }, new Base { Name = "b" }) >= 0) throw new InvalidOperationException();
        });
    }

    [Fact]
    public void Comparison_laws_hold_for_deterministic_values()
    {
        var comparer = DynamicComparer<int>.By(x => x % 7).ThenBy(x => x);
        var random = new Random(138583);
        var values = Enumerable.Range(0, 100).Select(_ => random.Next(-500, 500)).ToArray();
        foreach (var x in values)
        {
            Assert.Equal(0, comparer.Compare(x, x));
            foreach (var y in values)
            {
                Assert.Equal(Math.Sign(comparer.Compare(x, y)), -Math.Sign(comparer.Compare(y, x)));
                foreach (var z in values)
                    if (comparer.Compare(x, y) <= 0 && comparer.Compare(y, z) <= 0) Assert.True(comparer.Compare(x, z) <= 0);
            }
        }
    }
}

public class CollectionAndValidationTests
{
    private sealed record UnorderedKey(int Value);
    private sealed record Unordered(UnorderedKey Value);
    private sealed record Row(int Id, string Name);

    [Fact]
    public void List_span_orderby_and_binary_search_accept_comparer()
    {
        var comparer = DynamicComparer<int>.By(value => value);
        var list = new List<int> { 3, 1, 2 };
        list.Sort(comparer);
        Assert.Equal(new[] { 1, 2, 3 }, list);
        var array = new[] { 3, 1, 2 };
        new Span<int>(array).Sort(comparer);
        Assert.Equal(0, Array.BinarySearch(array, 1, comparer));
        Assert.Equal(new[] { 1, 2, 3 }, list.OrderBy(value => value, comparer));
    }

    [Fact]
    public void Dynamic_path_accepts_custom_non_comparable_key_comparer()
    {
        var comparer = DynamicComparer<Unordered>.By<UnorderedKey>("Value", Comparer<UnorderedKey>.Create((x, y) => x.Value.CompareTo(y.Value)));
        Assert.True(comparer.Compare(new Unordered(new UnorderedKey(1)), new Unordered(new UnorderedKey(2))) < 0);
        Assert.Throws<ArgumentException>(() => DynamicComparer<Unordered>.By("Value"));
    }

    [Fact]
    public void Path_resolution_is_case_sensitive_and_custom_string_comparer_is_used()
    {
        Assert.Throws<ArgumentException>(() => DynamicComparer<Row>.By("name"));
        var comparer = DynamicComparer<Row>.By<string>("Name", StringComparer.OrdinalIgnoreCase);
        Assert.Equal(0, comparer.Compare(new Row(1, "same"), new Row(2, "SAME")));
    }
}
