// ATTACK a y
// ATTACK b x
// ATTACK c z
using System; using System.Linq;
class P { static int z = 100; static void Main() { int /*@a*/k = 2; var q = from /*@b*/n in new[] { 1, 2 } let m = n * k where m > 1 select new { m, n, z }; foreach (var /*@c*/r in q) Console.WriteLine(r.m + r.n + r.z + z); } }
