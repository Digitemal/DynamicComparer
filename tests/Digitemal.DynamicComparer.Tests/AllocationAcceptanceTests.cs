using Digitemal.DynamicComparer;
using Xunit;

public sealed class AllocationAcceptanceTests
{
    private static readonly DecimalRow DecimalLeft = new(1.2m);
    private static readonly DecimalRow DecimalRight = new(2.3m);
    private static readonly TextRow TextLeft = new("a");
    private static readonly TextRow TextRight = new("b");
    private static readonly CompositeRow CompositeLeft = new(1, 10);
    private static readonly CompositeRow CompositeRight = new(1, 20);
    private static readonly StructRow StructLeft = new(new SortKey(1));
    private static readonly StructRow StructRight = new(new SortKey(2));
    private static readonly NestedRow NestedLeft = new(new NumberRow(10));
    private static readonly NestedRow NestedRight = new(new NumberRow(20));
    private static readonly NullableRow NullableLeft = new(1);
    private static readonly NullableRow NullableRight = new(2);
    [Fact]
    public void Optimized_typed_and_warm_dynamic_compare_calls_do_not_allocate()
    {
        var integer = DynamicComparer<int>.By(static value => value);
        var nullableInteger = DynamicComparer<int?>.By(static value => value);
        var decimalComparer = DynamicComparer<DecimalRow>.By(static value => value.Amount);
        var text = DynamicComparer<TextRow>.By(static value => value.Name, StringComparer.Ordinal);
        var composite = DynamicComparer<CompositeRow>.By(static value => value.Group).ThenBy(static value => value.Number);
        var dynamic = DynamicComparer<NumberRow>.By("Value");
        var dynamicNested = DynamicComparer<NestedRow>.By("Number.Value");
        var dynamicComposite = DynamicComparer<NumberRow>.By("Value").ThenBy("Value");
        var dynamicNullable = DynamicComparer<NullableRow>.By("Value");
        var structComparer = DynamicComparer<StructRow>.By(static value => value.Key);
        var leftNumber = new NumberRow(10);
        var rightNumber = new NumberRow(20);

        Assert.Equal(-1, integer.Compare(10, 20));
        Assert.Equal(-1, nullableInteger.Compare(10, 20));
        Assert.Equal(-1, decimalComparer.Compare(DecimalLeft, DecimalRight));
        Assert.Equal(-1, text.Compare(TextLeft, TextRight));
        Assert.Equal(-1, composite.Compare(CompositeLeft, CompositeRight));
        Assert.Equal(-1, dynamic.Compare(leftNumber, rightNumber));
        Assert.Equal(-1, dynamicNested.Compare(NestedLeft, NestedRight));
        Assert.Equal(-1, dynamicComposite.Compare(leftNumber, rightNumber));
        Assert.Equal(-1, dynamicNullable.Compare(NullableLeft, NullableRight));
        Assert.Equal(-1, structComparer.Compare(StructLeft, StructRight));

        var before = GC.GetAllocatedBytesForCurrentThread();
        var checksum = 0;
        for (var i = 0; i < 100_000; i++)
        {
            checksum += integer.Compare(10, 20);
            checksum += nullableInteger.Compare(10, 20);
            checksum += decimalComparer.Compare(DecimalLeft, DecimalRight);
            checksum += text.Compare(TextLeft, TextRight);
            checksum += composite.Compare(CompositeLeft, CompositeRight);
            checksum += dynamic.Compare(leftNumber, rightNumber);
            checksum += dynamicNested.Compare(NestedLeft, NestedRight);
            checksum += dynamicComposite.Compare(leftNumber, rightNumber);
            checksum += dynamicNullable.Compare(NullableLeft, NullableRight);
            checksum += structComparer.Compare(StructLeft, StructRight);
        }
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.Equal(-1_000_000, checksum);
        Assert.Equal(0, allocated);
    }

    private sealed record DecimalRow(decimal Amount);
    private sealed record TextRow(string Name);
    private sealed record CompositeRow(int Group, int Number);
    private sealed record NumberRow(int Value);
    private sealed record NestedRow(NumberRow Number);
    private sealed record NullableRow(int? Value);
    private readonly record struct StructRow(SortKey Key);
    private readonly record struct SortKey(int Value) : IComparable<SortKey>
    {
        public int CompareTo(SortKey other) => Value.CompareTo(other.Value);
    }
}
