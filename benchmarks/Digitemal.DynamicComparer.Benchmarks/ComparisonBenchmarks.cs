using System.Reflection;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Diagnosers;
using Digitemal.DynamicComparer;

[MemoryDiagnoser]
[DisassemblyDiagnoser(maxDepth: 3)]
public class ComparisonBenchmarks
{
    private static readonly PropertyInfo KeyProperty = typeof(Item).GetProperty(nameof(Item.Key))!;
    private readonly Item[] _leftValues = { new(17, "alpha"), new(19, "gamma") };
    private readonly Item[] _rightValues = { new(23, "beta"), new(29, "delta") };
    private int _index;
    private DynamicComparer<Item> _typed = null!;
    private DynamicComparer<Item> _dynamic = null!;
    private IComparer<Item> _created = null!;
    private LegacyArrayComparer _legacyArrayDispatch = null!;

    [GlobalSetup]
    public void Setup()
    {
        _typed = DynamicComparer<Item>.By(static item => item.Key);
        _dynamic = DynamicComparer<Item>.By("Key");
        _created = Comparer<Item>.Create(static (left, right) => left.Key.CompareTo(right.Key));
        Func<Item, int> selector = static item => item.Key;
        var comparer = Comparer<int>.Default;
        var descending = false;
        Func<Item, Item, int> legacyRule = (left, right) =>
        {
            var result = comparer.Compare(selector(left), selector(right));
            return descending ? result == int.MinValue ? int.MaxValue : result == int.MaxValue ? int.MinValue : -result : result;
        };
        _legacyArrayDispatch = new LegacyArrayComparer(new[] { legacyRule });
        _ = _typed.Compare(_leftValues[0], _rightValues[0]);
        _ = _dynamic.Compare(_leftValues[0], _rightValues[0]);
    }

    [Benchmark(Baseline = true)]
    public int Handwritten()
    {
        GetOperands(out var left, out var right);
        return left.Key.CompareTo(right.Key);
    }
    [Benchmark]
    public int ComparerCreate()
    {
        GetOperands(out var left, out var right);
        return _created.Compare(left, right);
    }
    [Benchmark]
    public int TypedComparer()
    {
        GetOperands(out var left, out var right);
        return _typed.Compare(left, right);
    }
    [Benchmark]
    public int LegacyArrayDispatch()
    {
        GetOperands(out var left, out var right);
        return _legacyArrayDispatch.Compare(left, right);
    }
    [Benchmark]
    public int DynamicComparer()
    {
        GetOperands(out var left, out var right);
        return _dynamic.Compare(left, right);
    }
    [Benchmark]
    public int NaiveReflection()
    {
        GetOperands(out var itemLeft, out var itemRight);
        var left = (int)KeyProperty.GetValue(itemLeft)!;
        var right = (int)KeyProperty.GetValue(itemRight)!;
        return left.CompareTo(right);
    }
    [Benchmark] public IComparer<Item> TypedConstruction() => DynamicComparer<Item>.By(static item => item.Key);
    [Benchmark] public IComparer<Item> TypedCompositeConstruction() => DynamicComparer<Item>.By(static item => item.Key).ThenBy(static item => item.Name, StringComparer.Ordinal);
    [Benchmark] public IComparer<Item> WarmDynamicConstruction() => DynamicComparer<Item>.By("Key");
    [Benchmark] public IComparer<Item> DynamicCompositeConstruction() => DynamicComparer<Item>.By("Key").ThenBy("Name");
    [Benchmark] public IComparer<Item> ComparerCreateConstruction() => Comparer<Item>.Create(static (left, right) => left.Key.CompareTo(right.Key));
    [Benchmark] public IComparer<Item> HandwrittenConstruction() => new HandwrittenItemComparer();

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void GetOperands(out Item left, out Item right)
    {
        var index = ++_index & 1;
        left = _leftValues[index];
        right = _rightValues[index];
    }

    public sealed record Item(int Key, string Name);

    private sealed class HandwrittenItemComparer : IComparer<Item>
    {
        public int Compare(Item? left, Item? right)
        {
            if (ReferenceEquals(left, right)) return 0;
            if (left is null) return -1;
            if (right is null) return 1;
            return left.Key.CompareTo(right.Key);
        }
    }

    private sealed class LegacyArrayComparer(Func<Item, Item, int>[] rules) : IComparer<Item>
    {
        public int Compare(Item? x, Item? y)
        {
            if (ReferenceEquals(x, y)) return 0;
            if (x is null) return -1;
            if (y is null) return 1;
            if (rules.Length == 1) return rules[0](x, y);
            for (var i = 0; i < rules.Length; i++)
            {
                var result = rules[i](x!, y!);
                if (result != 0) return result;
            }
            return 0;
        }
    }
}
