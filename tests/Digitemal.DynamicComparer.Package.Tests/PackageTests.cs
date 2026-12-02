using Xunit;
using Digitemal.DynamicComparer;
public class PackageTests
{
    [Fact] public void Package_assembly_identity_is_stable() => Assert.Equal("Digitemal.DynamicComparer", typeof(DynamicComparer<>).Assembly.GetName().Name);
}
