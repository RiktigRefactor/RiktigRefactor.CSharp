// ATTACK a Size
using System.Linq;
class Box { public int /*@a*/Count = 3; }
class P { static void Main() { var q = new[] { new Box() }.Select(b => new { b.Count }).GroupBy(x => new { x.Count }).Select(g => new { g.Key.Count, N = g.Count() }); foreach (var e in q) System.Console.WriteLine(e); } }
