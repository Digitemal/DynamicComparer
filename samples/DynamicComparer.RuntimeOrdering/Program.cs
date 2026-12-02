using Digitemal.DynamicComparer;
var rules = new[] { new OrderingRule("Department.Name", SortDirection.Ascending), new OrderingRule("Age", SortDirection.Descending) };
var allowed = new HashSet<string>(new[] { "Department.Name", "Age" }, StringComparer.Ordinal);
if (rules.Any(r => !allowed.Contains(r.PropertyPath))) throw new InvalidOperationException("Unsupported sort field.");
var comparer = DynamicComparer<Employee>.From(rules);
Console.WriteLine(comparer.Compare(new Employee(new Department("A"), 42), new Employee(new Department("B"), 30)));
record Employee(Department Department, int Age); record Department(string Name);
