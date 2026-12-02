using Xunit;
using Digitemal.DynamicComparer;
public class FrameworkTests
{
    [Fact]
    public void Public_comparison_contract_runs_on_the_net10_consumer()
    {
        IComparer<int> comparer = DynamicComparer<int>.By(value => value);
        Assert.True(comparer.Compare(1, 2) < 0);
    }
}
