using Digitemal.DynamicComparer;
var people = new[] { new Person("Zoe", 120), new Person("Ada", 150) };
Array.Sort(people, DynamicComparer<Person>.ByDescending(p => p.Salary).ThenBy(p => p.Name));
foreach (var person in people) Console.WriteLine($"{person.Name}: {person.Salary}");
record Person(string Name, int Salary);
