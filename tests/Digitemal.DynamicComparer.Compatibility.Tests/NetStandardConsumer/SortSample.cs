using Digitemal.DynamicComparer;
namespace NetStandardConsumer;

public sealed class SortSample
{
    public int[] Sort(int[] values)
    {
        Array.Sort(values, DynamicComparer<int>.By(value => value));
        return values;
    }
}
