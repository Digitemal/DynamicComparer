namespace Digitemal.DynamicComparer.Internal;

/// <summary>Flat immutable composition of arbitrary comparers.</summary>
internal sealed class ComparerPipeline<T> : IComparer<T>
{
    private readonly IComparer<T>[] _comparers;

    internal ComparerPipeline(params IComparer<T>[] comparers) => _comparers = comparers;
    internal IReadOnlyList<IComparer<T>> Comparers => _comparers;

    public int Compare(T? x, T? y)
    {
        for (var i = 0; i < _comparers.Length; i++)
        {
            var result = _comparers[i].Compare(x!, y!);
            if (result != 0) return result;
        }
        return 0;
    }
}

/// <summary>One non-recursive reversal wrapper around an arbitrary comparer.</summary>
internal sealed class ReverseComparer<T> : IComparer<T>
{
    internal ReverseComparer(IComparer<T> comparer) => Comparer = comparer;
    internal IComparer<T> Comparer { get; }
    public int Compare(T? x, T? y)
    {
        var result = Comparer.Compare(x!, y!);
        return result == int.MinValue ? int.MaxValue : result == int.MaxValue ? int.MinValue : -result;
    }
}
