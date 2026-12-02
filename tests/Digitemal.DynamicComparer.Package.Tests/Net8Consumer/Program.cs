using System.Runtime.InteropServices;
using Digitemal.DynamicComparer;

if (!RuntimeInformation.FrameworkDescription.StartsWith(".NET 8.", StringComparison.Ordinal))
    throw new InvalidOperationException($"Expected .NET 8 runtime, got {RuntimeInformation.FrameworkDescription}.");

var rows = new[] { new Row(2), new Row(1) };
Array.Sort(rows, DynamicComparer<Row>.By("Value"));
if (rows[0].Value != 1) return 1;
Console.WriteLine($"Package consumer passed on {RuntimeInformation.FrameworkDescription}.");
return 0;

public sealed record Row(int Value);
