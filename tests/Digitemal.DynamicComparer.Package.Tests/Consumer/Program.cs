using Digitemal.DynamicComparer;
var data = new[] { new Row("b", 2), new Row("a", 1) };
Array.Sort(data, DynamicComparer<Row>.By(x => x.Name).ThenByDescending(x => x.Value));
if (data[0].Name != "a") return 1;
var dynamic = DynamicComparer<Row>.By("Name");
if (dynamic.Compare(data[0], data[1]) >= 0) return 2;
Console.WriteLine("Local package consumer passed.");
return 0;
public sealed record Row(string Name, int Value);
