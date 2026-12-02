using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Digitemal.DynamicComparer;
BenchmarkSwitcher.FromAssembly(typeof(SortBenchmarks).Assembly).Run(args);

[MemoryDiagnoser]
public class SortBenchmarks
{
    private Item[] _source = Array.Empty<Item>();
    private Item[] _values = Array.Empty<Item>();
    private IComparer<Item> _baseline = null!;
    private IComparer<Item> _typed = null!;
    private IComparer<Item> _dynamic = null!;

    [Params(100, 1_000, 10_000, 100_000, 1_000_000)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(138583);
        _source = Enumerable.Range(0, Count).Select(i => new Item(random.Next(0, 250), $"name-{i:D5}")).ToArray();
        _baseline = Comparer<Item>.Create((x, y) =>
        {
            var result = x.Key.CompareTo(y.Key);
            return result != 0 ? result : StringComparer.Ordinal.Compare(x.Name, y.Name);
        });
        _typed = DynamicComparer<Item>.By(x => x.Key).ThenBy(x => x.Name, StringComparer.Ordinal);
        _dynamic = DynamicComparer<Item>.By("Key").ThenBy("Name");
    }

    [IterationSetup]
    public void Reset() => _values = (Item[])_source.Clone();

    [Benchmark(Baseline = true)]
    public void ComparerCreateSort() => Array.Sort(_values, _baseline);

    [Benchmark]
    public void TypedSort() => Array.Sort(_values, _typed);

    [Benchmark]
    public void DynamicSort() => Array.Sort(_values, _dynamic);

    [Benchmark]
    public Item[] LinqOrderBy() => _values.OrderBy(x => x.Key).ThenBy(x => x.Name, StringComparer.Ordinal).ToArray();

    [Benchmark]
    public IComparer<Item> TypedConstruction() => DynamicComparer<Item>.By(x => x.Key).ThenBy(x => x.Name);

    [Benchmark]
    public IComparer<Item> DynamicWarmConstruction() => DynamicComparer<Item>.By("Key").ThenBy("Name");

    public sealed record Item(int Key, string Name);
}
