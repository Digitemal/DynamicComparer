using NetStandardConsumer;
var result = new SortSample().Sort(new[] { 2, 1 });
if (result[0] != 1) return 1;
Console.WriteLine("netstandard2.0 package asset consumer passed on .NET 10.");
return 0;
