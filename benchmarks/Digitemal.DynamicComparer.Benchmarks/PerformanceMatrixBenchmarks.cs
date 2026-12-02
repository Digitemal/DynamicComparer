using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Engines;
using Digitemal.DynamicComparer;

[MemoryDiagnoser]
public class InvocationMatrixBenchmarks
{
    private readonly Record _left = new(17, 12.5m, "alpha", new Detail(4));
    private readonly Record _right = new(23, 15.5m, "beta", new Detail(8));
    private IComparer<Record> _typed = null!;
    private IComparer<Record> _typedComposite = null!;
    private IComparer<Record> _dynamic = null!;
    private IComparer<Record> _dynamicNested = null!;
    private IComparer<Record> _dynamicComposite = null!;
    private IComparer<Record> _reflection = null!;

    [GlobalSetup]
    public void Setup()
    {
        _typed = DynamicComparer<Record>.By(static x => x.Key);
        _typedComposite = DynamicComparer<Record>.By(static x => x.Key).ThenBy(static x => x.Name, StringComparer.Ordinal);
        _dynamic = DynamicComparer<Record>.By("Key");
        _dynamicNested = DynamicComparer<Record>.By("Detail.Rank");
        _dynamicComposite = DynamicComparer<Record>.By("Key").ThenBy("Name");
        _reflection = Comparer<Record>.Create((x, y) =>
        {
            var first = ((int)typeof(Record).GetProperty(nameof(Record.Key))!.GetValue(x)!).CompareTo((int)typeof(Record).GetProperty(nameof(Record.Key))!.GetValue(y)!);
            return first != 0 ? first : StringComparer.Ordinal.Compare((string)typeof(Record).GetProperty(nameof(Record.Name))!.GetValue(x)!, (string)typeof(Record).GetProperty(nameof(Record.Name))!.GetValue(y)!);
        });
    }

    [Benchmark] public int TypedInteger() => _typed.Compare(_left, _right);
    [Benchmark] public int TypedComposite() => _typedComposite.Compare(_left, _right);
    [Benchmark] public int DynamicInteger() => _dynamic.Compare(_left, _right);
    [Benchmark] public int DynamicNested() => _dynamicNested.Compare(_left, _right);
    [Benchmark] public int DynamicComposite() => _dynamicComposite.Compare(_left, _right);
    [Benchmark] public int NaiveReflectionComposite() => _reflection.Compare(_left, _right);
    public sealed record Record(int Key, decimal Amount, string Name, Detail Detail);
    public sealed record Detail(int Rank);
}

[MemoryDiagnoser]
public class KeyTypeBenchmarks
{
    private readonly Keys _left = new(1, 1.25m, "alpha", 3, new ComparableKey(5));
    private readonly Keys _right = new(2, 2.25m, "beta", 4, new ComparableKey(6));
    private IComparer<Keys> _decimal = null!;
    private IComparer<Keys> _string = null!;
    private IComparer<Keys> _nullable = null!;
    private IComparer<Keys> _custom = null!;
    private IComparer<Keys> _dynamicDecimal = null!;
    private IComparer<Keys> _dynamicString = null!;
    private IComparer<Keys> _dynamicNullable = null!;
    private IComparer<Keys> _dynamicCustom = null!;

    [GlobalSetup]
    public void Setup()
    {
        _decimal = DynamicComparer<Keys>.By(static x => x.Amount);
        _string = DynamicComparer<Keys>.By(static x => x.Name, StringComparer.OrdinalIgnoreCase);
        _nullable = DynamicComparer<Keys>.By(static x => x.Optional);
        _custom = DynamicComparer<Keys>.By(static x => x.Custom);
        _dynamicDecimal = DynamicComparer<Keys>.By("Amount");
        _dynamicString = DynamicComparer<Keys>.By("Name", StringComparer.OrdinalIgnoreCase);
        _dynamicNullable = DynamicComparer<Keys>.By("Optional");
        _dynamicCustom = DynamicComparer<Keys>.By("Custom");
    }

    [Benchmark] public int TypedDecimal() => _decimal.Compare(_left, _right);
    [Benchmark] public int TypedOrdinalIgnoreCaseString() => _string.Compare(_left, _right);
    [Benchmark] public int TypedNullableInteger() => _nullable.Compare(_left, _right);
    [Benchmark] public int TypedCustomComparable() => _custom.Compare(_left, _right);
    [Benchmark] public int DynamicDecimal() => _dynamicDecimal.Compare(_left, _right);
    [Benchmark] public int DynamicOrdinalIgnoreCaseString() => _dynamicString.Compare(_left, _right);
    [Benchmark] public int DynamicNullableInteger() => _dynamicNullable.Compare(_left, _right);
    [Benchmark] public int DynamicCustomComparable() => _dynamicCustom.Compare(_left, _right);

    public sealed record Keys(int Id, decimal Amount, string Name, int? Optional, ComparableKey Custom);
    public readonly record struct ComparableKey(int Value) : IComparable<ComparableKey>
    {
        public int CompareTo(ComparableKey other) => Value.CompareTo(other.Value);
    }
}

[MemoryDiagnoser]
public class PipelineLengthBenchmarks
{
    private readonly PipelineItem _left = new(7);
    private readonly PipelineItem _right = new(7);
    private readonly PipelineItem _different = new(9);
    private DynamicComparer<PipelineItem> _comparer = null!;
    private OrderingRule[] _rules = null!;

    [Params(1, 2, 4, 10, 100, 1_000)] public int RuleCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _comparer = DynamicComparer<PipelineItem>.By(static x => x.Key);
        for (var i = 1; i < RuleCount; i++) _comparer = _comparer.ThenBy(static x => x.Key);
        _rules = Enumerable.Range(0, RuleCount).Select(_ => new OrderingRule("Key", SortDirection.Ascending)).ToArray();
    }

    [Benchmark] public int CompareEqualKeysThroughAllRules() => _comparer.Compare(_left, _right);
    [Benchmark] public int CompareDifferentAtFirstRule() => _comparer.Compare(_left, _different);
    [Benchmark]
    public DynamicComparer<PipelineItem> TypedConstruction()
    {
        var result = DynamicComparer<PipelineItem>.By(static x => x.Key);
        for (var i = 1; i < RuleCount; i++) result = result.ThenBy(static x => x.Key);
        return result;
    }
    [Benchmark] public DynamicComparer<PipelineItem> RuntimeRuleConstruction() => DynamicComparer<PipelineItem>.From(_rules);
    public sealed record PipelineItem(int Key);
}

public enum InputDistribution { Random, Sorted, ReverseSorted, DuplicateHeavy, NullContaining }

[MemoryDiagnoser]
public class DistributionSortBenchmarks
{
    private Row?[] _source = Array.Empty<Row?>();
    private Row?[] _values = Array.Empty<Row?>();
    private IComparer<Row?> _handwritten = null!;
    private IComparer<Row?> _created = null!;
    private IComparer<Row?> _typed = null!;
    private IComparer<Row?> _dynamic = null!;
    private IComparer<Row?> _composite = null!;
    private IComparer<Row?> _reflection = null!;
    [Params(10_000)] public int Count { get; set; }
    [Params(InputDistribution.Random, InputDistribution.Sorted, InputDistribution.ReverseSorted, InputDistribution.DuplicateHeavy, InputDistribution.NullContaining)] public InputDistribution Distribution { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(138583);
        var rows = Enumerable.Range(0, Count).Select(i => new Row(Distribution switch
        {
            InputDistribution.Sorted => i,
            InputDistribution.ReverseSorted => Count - i,
            InputDistribution.DuplicateHeavy => random.Next(0, 4),
            _ => random.Next(0, Count)
        }, $"r-{i:D5}")).ToArray();
        _source = Distribution == InputDistribution.NullContaining
            ? rows.Select((row, i) => i % 5 == 0 ? null : row).ToArray()
            : rows.Cast<Row?>().ToArray();
        _handwritten = new RowComparer();
        _created = Comparer<Row?>.Create(static (x, y) =>
        {
            if (ReferenceEquals(x, y)) return 0;
            if (x is null) return -1;
            if (y is null) return 1;
            var c = x.Key.CompareTo(y.Key);
            return c != 0 ? c : StringComparer.Ordinal.Compare(x.Name, y.Name);
        });
        _typed = DynamicComparer<Row?>.By(static x => x!.Key).ThenBy(static x => x!.Name, StringComparer.Ordinal);
        _dynamic = DynamicComparer<Row?>.By("Key").ThenBy("Name");
        _composite = DynamicComparer<Row?>.From(new[] { new OrderingRule("Key", SortDirection.Ascending), new OrderingRule("Name", SortDirection.Ascending) });
        _reflection = new ReflectionRowComparer();
    }

    [IterationSetup] public void Reset() => _values = (Row?[])_source.Clone();
    [Benchmark(Baseline = true)] public void HandwrittenSort() => Array.Sort(_values, _handwritten);
    [Benchmark] public void ComparerCreateSort() => Array.Sort(_values, _created);
    [Benchmark] public void TypedSort() => Array.Sort(_values, _typed);
    [Benchmark] public void DynamicSort() => Array.Sort(_values, _dynamic);
    [Benchmark] public void CompositeSort() => Array.Sort(_values, _composite);
    [Benchmark] public void ReflectionSort() => Array.Sort(_values, _reflection);
    [Benchmark] public Row?[] LinqOrderBy() => _values = _values.OrderBy(static x => x?.Key).ThenBy(static x => x?.Name, StringComparer.Ordinal).ToArray();

    [GlobalCleanup]
    public void ValidateFinalOrdering()
    {
        for (var i = 1; i < _values.Length; i++)
            if (_handwritten.Compare(_values[i - 1], _values[i]) > 0) throw new InvalidOperationException("A benchmark sort produced an unordered result.");
    }

    public sealed record Row(int Key, string Name);
    private sealed class RowComparer : IComparer<Row?>
    {
        public int Compare(Row? x, Row? y) { if (ReferenceEquals(x, y)) return 0; if (x is null) return -1; if (y is null) return 1; var c = x.Key.CompareTo(y.Key); return c != 0 ? c : StringComparer.Ordinal.Compare(x.Name, y.Name); }
    }
    private sealed class ReflectionRowComparer : IComparer<Row?>
    {
        private static readonly System.Reflection.PropertyInfo Key = typeof(Row).GetProperty(nameof(Row.Key))!;
        public int Compare(Row? x, Row? y) { if (ReferenceEquals(x, y)) return 0; if (x is null) return -1; if (y is null) return 1; var c = ((int)Key.GetValue(x)!).CompareTo((int)Key.GetValue(y)!); return c != 0 ? c : StringComparer.Ordinal.Compare((string)typeof(Row).GetProperty(nameof(Row.Name))!.GetValue(x)!, (string)typeof(Row).GetProperty(nameof(Row.Name))!.GetValue(y)!); }
    }
}

[MemoryDiagnoser]
public class CacheAndConcurrencyBenchmarks
{
    private static readonly ParallelOptions ParallelOptions = new() { MaxDegreeOfParallelism = 8 };
    private readonly CacheItem _left = new(1, new CacheDetail(2));
    private readonly CacheItem _right = new(2, new CacheDetail(3));
    private readonly OtherCacheItem[] _otherItems = Enumerable.Range(0, 9).Select(static i => new OtherCacheItem(i)).ToArray();
    private IComparer<CacheItem> _shared = null!;

    [GlobalSetup] public void Setup() => _shared = DynamicComparer<CacheItem>.By("Key").ThenBy("Detail.Rank");
    [Benchmark] public IComparer<CacheItem> WarmCacheHit() => DynamicComparer<CacheItem>.By("Key");
    [Benchmark] public IComparer<CacheItem> WarmNestedCacheHit() => DynamicComparer<CacheItem>.By("Detail.Rank");
    [Benchmark] public int SharedComparerInvocation() => _shared.Compare(_left, _right);
    [Benchmark]
    public long ConcurrentSharedComparison()
    {
        long checksum = 0;
        Parallel.For(0, 128, ParallelOptions, i => Interlocked.Add(ref checksum, _shared.Compare(_left, _right) + i));
        return checksum;
    }
    [Benchmark]
    public long ConcurrentSamePathConstruction()
    {
        long checksum = 0;
        Parallel.For(0, 8, ParallelOptions, i => Interlocked.Add(ref checksum, DynamicComparer<CacheItem>.By("Key").Compare(_left, _right) + i));
        return checksum;
    }
    [Benchmark]
    public long ConcurrentDifferentPathConstruction()
    {
        long checksum = 0;
        Parallel.For(0, 8, ParallelOptions, i => Interlocked.Add(ref checksum, DynamicComparer<CacheItem>.By(i % 2 == 0 ? "Key" : "Detail.Rank").Compare(_left, _right) + i));
        return checksum;
    }
    [Benchmark]
    public long ConcurrentDifferentRootConstruction()
    {
        long checksum = 0;
        Parallel.For(0, 8, ParallelOptions, i => Interlocked.Add(ref checksum, DynamicComparer<OtherCacheItem>.By("Key").Compare(_otherItems[i], _otherItems[i + 1])));
        return checksum;
    }
    public sealed record CacheItem(int Key, CacheDetail Detail);
    public sealed record CacheDetail(int Rank);
    public sealed record OtherCacheItem(int Key);
}

[MemoryDiagnoser]
public class CacheEvictionBenchmarks
{
    private string[] _paths = Array.Empty<string>();
    private readonly Node _node = new(1, null);

    [GlobalSetup]
    public void Setup()
    {
        _paths = new string[129];
        for (var i = 0; i < _paths.Length; i++) _paths[i] = string.Join('.', Enumerable.Repeat(nameof(Node.Child), i + 1)) + "." + nameof(Node.Id);
    }

    [Benchmark(OperationsPerInvoke = 129)]
    public int CacheMissAndEvictionBatch()
    {
        var checksum = 0;
        foreach (var path in _paths) checksum += DynamicComparer<Node>.By(path).Compare(_node, _node);
        return checksum;
    }

    public sealed record Node(int Id, Node? Child);
}

[MemoryDiagnoser]
[SimpleJob(RunStrategy.ColdStart, launchCount: 3, warmupCount: 0, iterationCount: 12)]
[InvocationCount(1)]
public class ColdAccessorConstructionBenchmarks
{
    private static readonly System.Reflection.MethodInfo ClearCacheMethod = typeof(ColdAccessorConstructionBenchmarks)
        .GetMethod(nameof(ClearCache), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!;

    [GlobalSetup]
    public void WarmJitBeforeClearingAccessorCache() => _ = DynamicComparer<ColdItem>.By("Detail.Rank");
    [IterationSetup]
    public void ResetCache() => ClearCacheMethod.Invoke(null, null);

    [Benchmark]
    public IComparer<ColdItem> ColdNestedAccessorConstruction() => DynamicComparer<ColdItem>.By("Detail.Rank");

    private static void ClearCache()
    {
        var resolver = typeof(DynamicComparer<>).Assembly.GetType("Digitemal.DynamicComparer.Internal.PropertyPathResolver", throwOnError: true)!;
        var cache = resolver.GetField("Cache", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)!.GetValue(null)!;
        cache.GetType().GetMethod("Clear", Type.EmptyTypes)!.Invoke(cache, null);
    }

    public sealed record ColdItem(int Key, ColdDetail Detail);
    public sealed record ColdDetail(int Rank);
}
