// ATTACK a Q
using System; using System.Collections.Generic;
class P { public static int /*@a*/F() { List<int> l = [with(capacity: 50), 1, 2]; HashSet<string> h = [with(StringComparer.OrdinalIgnoreCase), "a", "A"]; return l.Capacity + h.Count; } static void Main() => Console.WriteLine(F()); }
class Q { }
