using System.Runtime.CompilerServices;
using Digitemal.DynamicComparer;

internal static class ComparisonProfileWorkload
{
    private const int Iterations = 50_000_000;
    private static readonly ProfileItem[] Items = Enumerable.Range(0, 1024)
        .Select(index => new ProfileItem(1, index))
        .ToArray();
    private static readonly IComparer<ProfileItem> Typed = DynamicComparer<ProfileItem>
        .By(static item => item.Group)
        .ThenBy(static item => item.Id);
    private static readonly IComparer<ProfileItem> Dynamic = DynamicComparer<ProfileItem>
        .By("Group")
        .ThenBy("Id");

    public static int Run()
    {
        _ = Typed.Compare(Items[0], Items[1]);
        _ = Dynamic.Compare(Items[0], Items[1]);
        var typedChecksum = RunTyped();
        var dynamicChecksum = RunDynamic();
        Console.WriteLine($"Profile workload completed: {Iterations:N0} typed and {Iterations:N0} dynamic comparisons; checksum={typedChecksum + dynamicChecksum}.");
        return 0;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static long RunTyped()
    {
        long checksum = 0;
        for (var i = 0; i < Iterations; i++)
            checksum += Typed.Compare(Items[i & 1022], Items[(i & 1022) + 1]);
        return checksum;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static long RunDynamic()
    {
        long checksum = 0;
        for (var i = 0; i < Iterations; i++)
            checksum += Dynamic.Compare(Items[i & 1022], Items[(i & 1022) + 1]);
        return checksum;
    }

    private sealed record ProfileItem(int Group, int Id);
}
