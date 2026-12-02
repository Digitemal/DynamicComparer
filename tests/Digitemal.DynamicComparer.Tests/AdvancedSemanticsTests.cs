using System.Globalization;
using Digitemal.DynamicComparer;
using Xunit;

public sealed class AdvancedSemanticsTests
{
    private sealed record NameRow(string? Name, int? Score);
    private sealed record ParentRow(ChildRow? Child);
    private sealed record ChildRow(MiddleRow? Middle);
    private sealed record MiddleRow(string? Value);
    private readonly record struct InnerStruct(int? Value);
    private readonly record struct OuterStruct(InnerStruct? Inner);
    private sealed record ThrowRow(int Mode)
    {
        public int Value => Mode switch
        {
            0 => 10,
            1 => throw new InvalidOperationException("getter-invalid"),
            _ => throw new GetterFailureException("getter-custom")
        };
    }
    private sealed class GetterFailureException(string message) : Exception(message);
    private sealed class ComparableOnly : IComparable<ComparableOnly>
    {
        public ComparableOnly(int value) => Value = value;
        public int Value { get; }
        public int CompareTo(ComparableOnly? other) => other is null ? 1 : Value.CompareTo(other.Value);
    }
    private sealed record ComparableRow(ComparableOnly? Key);
    private enum Shade { Red, Green, Blue }
    private sealed record EnumRow(Shade? Value);
    private sealed class StaticIndexWriteOnly
    {
        public static int StaticValue => 1;
        public int this[int index] => index;
        public int WriteOnly { set => _ = value; }
        public int NonPublicGetter { private get; set; }
        public int Field = 1;
        public object Unsupported => new();
    }
    private class AmbiguousBase { public int Item { get; init; } }
    private sealed class AmbiguousChild : AmbiguousBase { public new int Item { get; init; } }
    private interface IRootValue { int Value { get; } }
    private interface IDerivedRootValue : IRootValue;
    private sealed record RootValue(int Value) : IDerivedRootValue;
    private sealed record Person(int Id, string Name, int Salary);

    [Fact]
    public void Root_nulls_and_nullable_value_roots_have_consistent_ascending_descending_and_reverse_relations()
    {
        var ascending = DynamicComparer<string?>.By(x => x!.Length);
        Assert.Equal(0, ascending.Compare(null, null));
        Assert.True(ascending.Compare(null, "a") < 0);
        Assert.True(ascending.Compare("a", null) > 0);
        Assert.True(ascending.Compare("a", "b") == 0);
        Assert.True(DynamicComparer<string?>.ByDescending(x => x!.Length).Compare(null, "a") < 0);
        Assert.True(ascending.Reverse().Compare(null, "a") > 0);
        Assert.True(ascending.Reverse().Reverse().Compare(null, "a") < 0);

        var nullableValues = DynamicComparer<int?>.By(x => x);
        Assert.Equal(0, nullableValues.Compare(null, null));
        Assert.True(nullableValues.Compare(null, 1) < 0);
        Assert.True(nullableValues.Compare(1, null) > 0);
        Assert.True(DynamicComparer<int?>.ByDescending(x => x).Compare(null, 1) < 0);
        Assert.True(nullableValues.Reverse().Compare(null, 1) > 0);
    }

    [Fact]
    public void Every_path_null_policy_is_independent_of_direction_and_default_tracks_key_comparer()
    {
        foreach (var ordering in new[] { NullOrdering.First, NullOrdering.Last })
        {
            var expectedSign = ordering == NullOrdering.First ? -1 : 1;
            var asc = DynamicComparer<NameRow>.By("Name", ordering);
            var desc = DynamicComparer<NameRow>.ByDescending("Name", ordering);
            Assert.Equal(expectedSign, Math.Sign(asc.Compare(new(null, 0), new("a", 0))));
            Assert.Equal(expectedSign, Math.Sign(desc.Compare(new(null, 0), new("a", 0))));
            Assert.Equal(0, asc.Compare(new(null, 0), new(null, 1)));
            Assert.Equal(0, desc.Compare(new(null, 0), new(null, 1)));

            var nullableAsc = DynamicComparer<NameRow>.By("Score", ordering);
            var nullableDesc = DynamicComparer<NameRow>.ByDescending("Score", ordering);
            Assert.Equal(expectedSign, Math.Sign(nullableAsc.Compare(new("a", null), new("a", 1))));
            Assert.Equal(expectedSign, Math.Sign(nullableDesc.Compare(new("a", null), new("a", 1))));
        }

        Assert.True(DynamicComparer<NameRow>.By("Name").Compare(new(null, 0), new("a", 0)) < 0);
        Assert.True(DynamicComparer<NameRow>.ByDescending("Name").Compare(new(null, 0), new("a", 0)) > 0);
        Assert.True(DynamicComparer<NameRow>.By("Score").Compare(new("a", null), new("a", 1)) < 0);
        Assert.True(DynamicComparer<NameRow>.ByDescending("Score").Compare(new("a", null), new("a", 1)) > 0);
    }

    [Fact]
    public void Deep_nested_nulls_and_nullable_struct_intermediates_are_preserved()
    {
        var nested = DynamicComparer<ParentRow>.By("Child.Middle.Value", NullOrdering.Last);
        Assert.True(nested.Compare(new(null), new(new(new("x")))) > 0);
        Assert.Equal(0, nested.Compare(new(new(null)), new(null)));
        var structPath = DynamicComparer<OuterStruct>.By("Inner.Value", NullOrdering.Last);
        Assert.True(structPath.Compare(new(null), new(new InnerStruct(3))) > 0);
        Assert.True(structPath.Compare(new(new InnerStruct(2)), new(new InnerStruct(3))) < 0);
    }

    [Fact]
    public void Getter_and_comparer_exceptions_propagate_without_wrapping()
    {
        var dynamic = DynamicComparer<ThrowRow>.By("Value");
        var invalid = Assert.Throws<InvalidOperationException>(() => dynamic.Compare(new(1), new(0)));
        Assert.Equal("getter-invalid", invalid.Message);
        var custom = Assert.Throws<GetterFailureException>(() => dynamic.Compare(new(2), new(0)));
        Assert.Equal("getter-custom", custom.Message);

        var selector = DynamicComparer<ThrowRow>.By<int>(x => x.Value);
        Assert.Throws<InvalidOperationException>(() => selector.Compare(new(1), new(0)));
        var keyFailure = new ApplicationException("key compare");
        var keyComparer = DynamicComparer<int>.By(x => x, Comparer<int>.Create((_, _) => throw keyFailure));
        Assert.Same(keyFailure, Assert.Throws<ApplicationException>(() => keyComparer.Compare(1, 2)));
        var rootFailure = new ApplicationException("root compare");
        var rootComparer = Comparer<int>.Create((_, _) => throw rootFailure).Then(DynamicComparer<int>.By(x => x));
        Assert.Same(rootFailure, Assert.Throws<ApplicationException>(() => rootComparer.Compare(1, 2)));
    }

    [Fact]
    public void Invalid_paths_and_invalid_rules_fail_during_construction()
    {
        Assert.Throws<ArgumentException>(() => DynamicComparer<StaticIndexWriteOnly>.By(""));
        Assert.Throws<ArgumentException>(() => DynamicComparer<StaticIndexWriteOnly>.By("   "));
        Assert.Throws<ArgumentException>(() => DynamicComparer<StaticIndexWriteOnly>.By(".Unsupported"));
        Assert.Throws<ArgumentException>(() => DynamicComparer<StaticIndexWriteOnly>.By("Unsupported."));
        Assert.Throws<ArgumentException>(() => DynamicComparer<StaticIndexWriteOnly>.By("StaticValue"));
        Assert.Throws<ArgumentException>(() => DynamicComparer<StaticIndexWriteOnly>.By("Item"));
        Assert.Throws<ArgumentException>(() => DynamicComparer<StaticIndexWriteOnly>.By("WriteOnly"));
        Assert.Throws<ArgumentException>(() => DynamicComparer<StaticIndexWriteOnly>.By("NonPublicGetter"));
        Assert.Throws<ArgumentException>(() => DynamicComparer<StaticIndexWriteOnly>.By("Field"));
        Assert.Throws<ArgumentException>(() => DynamicComparer<StaticIndexWriteOnly>.By("ToString"));
        Assert.Throws<ArgumentException>(() => DynamicComparer<StaticIndexWriteOnly>.By("Unsupported.ToString"));
        Assert.Throws<ArgumentException>(() => DynamicComparer<StaticIndexWriteOnly>.By("Unsupported"));
        Assert.Throws<ArgumentException>(() => DynamicComparer<AmbiguousChild>.By("Item"));
        Assert.Throws<ArgumentException>(() => DynamicComparer<StaticIndexWriteOnly>.By<string>("StaticValue", StringComparer.Ordinal));
        Assert.Throws<ArgumentOutOfRangeException>(() => DynamicComparer<StaticIndexWriteOnly>.By("StaticValue", (NullOrdering)42));
        Assert.Throws<ArgumentException>(() => DynamicComparer<RootValue>.From(new OrderingRule[] { null! }));
        Assert.Throws<ArgumentOutOfRangeException>(() => DynamicComparer<RootValue>.From(new[] { new OrderingRule("Value", (SortDirection)42) }));
        Assert.Throws<ArgumentNullException>(() => new OrderingRule(null!, SortDirection.Ascending));
    }

    [Fact]
    public void Interface_inheritance_and_public_inherited_members_resolve()
    {
        IRootValue[] values = [new RootValue(2), new RootValue(1)];
        Array.Sort(values, DynamicComparer<IRootValue>.By("Value"));
        Assert.Equal(1, values[0].Value);
        IDerivedRootValue[] inheritedInterface = [new RootValue(2), new RootValue(1)];
        Array.Sort(inheritedInterface, DynamicComparer<IDerivedRootValue>.By("Value"));
        Assert.Equal(1, inheritedInterface[0].Value);
    }

    [Fact]
    public void Generic_comparable_only_key_works_dynamically_and_nullable_custom_comparer_is_valid()
    {
        var comparable = DynamicComparer<ComparableRow>.By("Key");
        Assert.True(comparable.Compare(new(new(1)), new(new(2))) < 0);
        var nullable = DynamicComparer<NameRow>.By<int?>("Score", Comparer<int?>.Default);
        Assert.True(nullable.Compare(new("x", null), new("x", 1)) < 0);
        var nullableComparable = DynamicComparer<ComparableRow>.By("Key", NullOrdering.Last);
        Assert.True(nullableComparable.Compare(new(null), new(new(1))) > 0);
        var nullableCustom = DynamicComparer<ComparableRow>.By<ComparableOnly?>("Key", Comparer<ComparableOnly?>.Create((x, y) => (x?.Value ?? -1).CompareTo(y?.Value ?? -1)), NullOrdering.First);
        Assert.True(nullableCustom.Compare(new(null), new(new(1))) < 0);
        var enumComparer = DynamicComparer<EnumRow>.By("Value", NullOrdering.Last);
        Assert.True(enumComparer.Compare(new(null), new(Shade.Red)) > 0);
        Assert.Throws<ArgumentException>(() => DynamicComparer<NameRow>.By<string>("Score", StringComparer.Ordinal));
    }

    [Fact]
    public void Culture_and_ordinal_string_comparers_are_explicit_and_stable()
    {
        var rowCompare = DynamicComparer<NameRow>.By("Name", StringComparer.Ordinal);
        var ignoreCase = DynamicComparer<NameRow>.By("Name", StringComparer.OrdinalIgnoreCase);
        Assert.NotEqual(0, rowCompare.Compare(new("a", 0), new("A", 0)));
        Assert.Equal(0, ignoreCase.Compare(new("a", 0), new("A", 0)));
        var arabic = StringComparer.Create(CultureInfo.GetCultureInfo("ar-SA"), ignoreCase: false);
        var cultureAware = DynamicComparer<NameRow>.By("Name", arabic);
        Assert.Equal(Math.Sign(arabic.Compare("ا", "ب")), Math.Sign(cultureAware.Compare(new("ا", 0), new("ب", 0))));
    }

    [Fact]
    public void All_requested_collection_integrations_execute_with_equivalent_ordering()
    {
        var comparer = DynamicComparer<Person>.By(x => x.Name).ThenByDescending(x => x.Salary).ThenBy(x => x.Id);
        var input = new[] { new Person(3, "A", 10), new Person(2, "A", 10), new Person(1, "B", 90) };
        var list = input.ToList();
        list.Sort(comparer);
        Assert.Equal(new[] { 2, 3, 1 }, list.Select(x => x.Id));

        var array = input.ToArray();
        Array.Sort(array, comparer);
        Assert.Equal(new[] { 2, 3, 1 }, array.Select(x => x.Id));
        Assert.Equal(0, Array.BinarySearch(array, new Person(2, "A", 10), comparer));

        Assert.Equal(new[] { 2, 3, 1 }, input.Order(comparer).Select(x => x.Id));
        Assert.Equal(new[] { 2, 3, 1 }, input.OrderBy(x => x, comparer).Select(x => x.Id));
        var span = input.ToArray();
        span.AsSpan().Sort(comparer);
        Assert.Equal(new[] { 2, 3, 1 }, span.Select(x => x.Id));

        var set = new SortedSet<Person>(comparer) { input[0], input[1], input[2] };
        Assert.Equal(3, set.Count);
        var equivalenceSet = new SortedSet<Person>(DynamicComparer<Person>.By(x => x.Name)) { input[0], input[1] };
        Assert.Single(equivalenceSet);
        var sortedDictionary = new SortedDictionary<Person, int>(comparer);
        foreach (var item in input) sortedDictionary.Add(item, item.Id);
        Assert.Equal(new[] { 2, 3, 1 }, sortedDictionary.Values);
        var sortedList = new SortedList<int, Person>(DynamicComparer<int>.By(x => x));
        foreach (var item in input) sortedList.Add(item.Id, item);
        Assert.Equal(new[] { 1, 2, 3 }, sortedList.Keys);

        var priorityQueue = new PriorityQueue<Person, Person>(comparer);
        foreach (var item in input) priorityQueue.Enqueue(item, item);
        Assert.Equal(new[] { 2, 3, 1 }, Enumerable.Range(0, input.Length).Select(_ => priorityQueue.Dequeue().Id));
    }

    [Fact]
    public void Extreme_comparison_results_and_reverse_are_sign_safe()
    {
        var comparer = DynamicComparer<int>.By(x => x, Comparer<int>.Create((x, y) => x < y ? int.MinValue : x > y ? int.MaxValue : 0));
        Assert.Equal(int.MaxValue, comparer.Reverse().Compare(1, 2));
        Assert.Equal(int.MinValue, comparer.Reverse().Compare(2, 1));
        Assert.Equal(0, comparer.Reverse().Compare(1, 1));
        Assert.Equal(Math.Sign(comparer.Compare(1, 2)), Math.Sign(comparer.Reverse().Reverse().Compare(1, 2)));
    }
}

public sealed class PipelineStressTests
{
    private sealed record Row(int Key, int Tie);

    [Fact]
    public void Runtime_factory_builds_large_flat_pipeline_and_comparison_is_iterative()
    {
        var rules = Enumerable.Range(0, 1000)
            .Select(_ => new OrderingRule("Key", SortDirection.Ascending))
            .ToArray();
        var comparer = DynamicComparer<Row>.From(rules);
        Assert.Equal(0, comparer.Compare(new Row(1, 1), new Row(1, 2)));
        Assert.True(comparer.Compare(new Row(1, 0), new Row(2, 0)) < 0);
        Assert.True(comparer.Reverse().Compare(new Row(1, 0), new Row(2, 0)) > 0);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    [InlineData(100)]
    [InlineData(1000)]
    public void Typed_fluent_pipelines_remain_correct_at_practical_depths(int count)
    {
        var comparer = DynamicComparer<Row>.By(x => x.Key);
        var original = comparer;
        for (var i = 0; i < count; i++) comparer = comparer.ThenBy(x => x.Tie);
        Assert.True(original.Compare(new Row(1, 2), new Row(2, 1)) < 0);
        Assert.Equal(0, comparer.Compare(new Row(1, 2), new Row(1, 2)));
        Assert.True(comparer.Compare(new Row(1, 2), new Row(1, 3)) < 0);
        Assert.NotEqual(0, comparer.Compare(new Row(1, 2), new Row(2, 2)));
    }

    [Fact]
    public void Concurrent_first_comparisons_flatten_a_long_pipeline_safely()
    {
        var comparer = DynamicComparer<Row>.By(static row => row.Key);
        for (var i = 0; i < 1000; i++) comparer = comparer.ThenBy(static row => row.Tie);

        Parallel.For(0, 32, _ =>
        {
            Assert.True(comparer.Compare(new Row(1, 2), new Row(1, 3)) < 0);
            Assert.True(comparer.Compare(new Row(2, 1), new Row(1, 9)) > 0);
        });
    }

    [Fact]
    public void Standard_comparer_extensions_flatten_long_composition_pipelines()
    {
        IComparer<Row> comparer = Comparer<Row>.Create((_, _) => 0);
        for (var i = 0; i < 1000; i++) comparer = comparer.ThenBy(row => row.Tie);
        Assert.Equal(0, comparer.Compare(new Row(1, 2), new Row(1, 2)));
        Assert.True(comparer.Compare(new Row(1, 2), new Row(1, 3)) < 0);
        var reversed = comparer.Reverse();
        Assert.True(reversed.Compare(new Row(1, 2), new Row(1, 3)) > 0);
        Assert.True(reversed.Reverse().Compare(new Row(1, 2), new Row(1, 3)) < 0);
    }

    [Fact]
    public void Reversed_pipeline_can_be_extended_without_reversing_new_rules()
    {
        var comparer = DynamicComparer<Row>.By(x => x.Key).Reverse().ThenBy(x => x.Tie);
        Assert.True(comparer.Compare(new Row(2, 9), new Row(1, 1)) < 0);
        Assert.True(comparer.Compare(new Row(1, 1), new Row(1, 2)) < 0);
    }
}
