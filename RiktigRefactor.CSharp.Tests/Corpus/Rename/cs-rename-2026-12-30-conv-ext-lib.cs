// ATTACK a First
// ATTACK b Where
// ATTACK c ToList
using System;
using System.Linq;
static class X { public static int /*@a*/F(this int[] a) => 100; public static int[] /*@b*/W(this int[] a, Func<int, bool> f) => a; }
class Q { public int[] /*@c*/T() => null!; } class P { static void Main() { int[] a = { 1, 2 }; Console.WriteLine(a.First()); Console.WriteLine(a.Where(x => x > 1).Count()); Console.WriteLine(a.F() + a.W(x => false).Length); } }
