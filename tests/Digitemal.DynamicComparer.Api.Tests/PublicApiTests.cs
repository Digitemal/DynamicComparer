using Xunit;
using Digitemal.DynamicComparer;
public class PublicApiTests
{
    [Fact]
    public void Required_public_types_exist()
    {
        Assert.True(typeof(DynamicComparer<int>).GetInterfaces().Contains(typeof(IComparer<int>)));
        Assert.NotNull(typeof(DynamicComparer).GetMethod(nameof(DynamicComparer.By)));
        Assert.NotNull(typeof(ComparerExtensions).GetMethod(nameof(ComparerExtensions.Then)));
        Assert.Equal(new[] { "Default", "First", "Last" }, Enum.GetNames<NullOrdering>());
        Assert.Equal(new[] { "Ascending", "Descending" }, Enum.GetNames<SortDirection>());
    }
}
