using System.Reflection.Emit;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using Digitemal.DynamicComparer;
using Digitemal.DynamicComparer.Internal;
using Xunit;

public sealed class CacheHardeningTests
{
    private sealed record CacheModel(int Value);

    [Fact]
    public void Invalid_paths_do_not_consume_cache_and_valid_paths_are_hard_bounded()
    {
        Assert.Equal(0, PropertyPathResolver.GetCachedPathCount<CacheModel>());
        for (var i = 0; i < 300; i++)
            Assert.Throws<ArgumentException>(() => DynamicComparer<CacheModel>.By("invalid-" + i));
        Assert.Equal(0, PropertyPathResolver.GetCachedPathCount<CacheModel>());

        var modelType = BuildWideCollectibleModel();
        var comparerType = typeof(DynamicComparer<>).MakeGenericType(modelType);
        var by = comparerType.GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Single(method => method.Name == "By" && method.GetParameters().Length == 2 && method.GetParameters()[0].ParameterType == typeof(string));
        var ordering = Enum.Parse(by.GetParameters()[1].ParameterType, "Default");
        var cacheCount = typeof(PropertyPathResolver).GetMethod("GetCachedPathCount", BindingFlags.NonPublic | BindingFlags.Static)!
            .MakeGenericMethod(modelType);
        var limit = (int)typeof(PropertyPathResolver).GetMethod("GetCacheLimitForTests", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, null)!;
        for (var i = 0; i < limit + 12; i++) by.Invoke(null, new[] { "P" + i, ordering });
        Assert.InRange((int)cacheCount.Invoke(null, null)!, 1, limit);
    }

    [Fact]
    public void Concurrent_misses_and_eviction_keep_the_cache_bounded_and_comparers_correct()
    {
        var modelType = BuildWideCollectibleModel();
        var comparerType = typeof(DynamicComparer<>).MakeGenericType(modelType);
        var by = comparerType.GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Single(method => method.Name == "By" && method.GetParameters().Length == 2 && method.GetParameters()[0].ParameterType == typeof(string));
        var ordering = Enum.Parse(by.GetParameters()[1].ParameterType, "Default");
        var countMethod = typeof(PropertyPathResolver).GetMethod("GetCachedPathCount", BindingFlags.NonPublic | BindingFlags.Static)!.MakeGenericMethod(modelType);
        Parallel.For(0, 300, i =>
        {
            var comparer = (System.Collections.IComparer)by.Invoke(null, new[] { "P" + (i % 140), ordering })!;
            var a = Activator.CreateInstance(modelType)!;
            var b = Activator.CreateInstance(modelType)!;
            modelType.GetProperty("P0")!.SetValue(a, i);
            modelType.GetProperty("P0")!.SetValue(b, i + 1);
            Assert.True(comparer.Compare(a, b) <= 0);
        });
        Assert.InRange((int)countMethod.Invoke(null, null)!, 1, PropertyPathResolver.GetCacheLimitForTests());
    }

    [Fact]
    public void Dynamic_accessor_cache_does_not_root_a_collectible_assembly_load_context()
    {
        var weakContext = CreateAndUnloadCollectibleContext();
        for (var attempt = 0; attempt < 20 && weakContext.IsAlive; attempt++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            Thread.Sleep(20);
        }
        Assert.False(weakContext.IsAlive, "The collectible AssemblyLoadContext remained rooted after its dynamic comparer was released.");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference CreateAndUnloadCollectibleContext()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "CollectibleModel.dll");
        var context = new CollectibleContext();
        var weak = new WeakReference(context, trackResurrection: true);
        var assembly = context.LoadFromAssemblyPath(path);
        var modelType = assembly.GetType("CollectibleModel.RecordModel", throwOnError: true)!;
        var comparerType = typeof(DynamicComparer<>).MakeGenericType(modelType);
        var by = comparerType.GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Single(method => method.Name == "By" && method.GetParameters().Length == 2 && method.GetParameters()[0].ParameterType == typeof(string));
        var comparer = (System.Collections.IComparer)by.Invoke(null, new object?[] { "Name", NullOrdering.Default })!;
        var left = Activator.CreateInstance(modelType)!;
        var right = Activator.CreateInstance(modelType)!;
        modelType.GetProperty("Name")!.SetValue(left, "a");
        modelType.GetProperty("Name")!.SetValue(right, "b");
        Assert.True(comparer.Compare(left, right) < 0);
        context.Unload();
        return weak;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Type BuildWideCollectibleModel()
    {
        var assembly = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("DynamicComparerCacheModel"), AssemblyBuilderAccess.RunAndCollect);
        var module = assembly.DefineDynamicModule("main");
        var type = module.DefineType("WideModel", TypeAttributes.Public | TypeAttributes.Class);
        for (var i = 0; i < 150; i++)
        {
            var field = type.DefineField("_p" + i, typeof(int), FieldAttributes.Private);
            var property = type.DefineProperty("P" + i, PropertyAttributes.None, typeof(int), Type.EmptyTypes);
            var getter = type.DefineMethod("get_P" + i, MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.HideBySig, typeof(int), Type.EmptyTypes);
            var getterIl = getter.GetILGenerator(); getterIl.Emit(OpCodes.Ldarg_0); getterIl.Emit(OpCodes.Ldfld, field); getterIl.Emit(OpCodes.Ret);
            var setter = type.DefineMethod("set_P" + i, MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.HideBySig, null, new[] { typeof(int) });
            var setterIl = setter.GetILGenerator(); setterIl.Emit(OpCodes.Ldarg_0); setterIl.Emit(OpCodes.Ldarg_1); setterIl.Emit(OpCodes.Stfld, field); setterIl.Emit(OpCodes.Ret);
            property.SetGetMethod(getter); property.SetSetMethod(setter);
        }
        return type.CreateType()!;
    }

    private sealed class CollectibleContext : AssemblyLoadContext
    {
        internal CollectibleContext() : base("DynamicComparerCollectible", isCollectible: true) { }
        protected override Assembly? Load(AssemblyName assemblyName) => null;
    }
}
