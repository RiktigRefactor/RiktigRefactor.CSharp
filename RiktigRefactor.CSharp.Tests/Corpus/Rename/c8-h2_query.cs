// ATTACK a Pick
// ATTACK b Where
// ATTACK c Sel
using System; using System.Linq; using System.Collections.Generic;
class S { public int[] d = { 1, 2, 3 }; public IEnumerable<string> /*@a*/Select<T>(Func<int, T> f) => d.Select(x => "inst" + f(x)); public S /*@b*/Filter(Func<int, bool> f) => new S { d = new[] { 9 } }; }
static class X { public static IEnumerable<string> Select<T>(this S s, Func<int, T> f) => s.d.Select(x => "ext" + f(x)); public static S Where(this S s, Func<int, bool> f) => s; public static IEnumerable<int> /*@c*/SelectMany(this S s, Func<int, int[]> f, Func<int, int, int> g) => new[] { 0 }; }
class P { static void Main() { Console.WriteLine(string.Join(",", from x in new S() where x > 1 select x * 2)); Console.WriteLine(string.Join(",", from x in new S() from y in new[] { 1 } select x)); new S().Filter(x => true); } }
