using Xunit;
using Digitemal.DynamicComparer;
public class ConcurrencyTests
{
    private sealed record Data(string Name, int Rank);
    [Fact]
    public void Concurrent_dynamic_cache_use_returns_consistent_results() => Parallel.For(0, 500, i =>
    {
        var comparer = DynamicComparer<Data>.By("Name").ThenByDescending(x => x.Rank);
        Assert.True(comparer.Compare(new Data("a", i), new Data("b", i)) < 0);
    });
}
