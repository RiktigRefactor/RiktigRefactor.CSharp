// ATTACK a K
// ATTACK b K
// ATTACK c K
using System; using System.Collections.Generic;
class V { public int X = 1; } static class S { public static void /*@a*/Deconstruct(this V v, out int a, out int b) { a = v.X; b = 2; } public static IEnumerator<int> /*@b*/GetEnumerator(this V v) { yield return v.X; } public static bool /*@c*/TryIt(this string s, out int n) => int.TryParse(s, out n); }
static class K { public static bool TryIt(this object o, out int n) { n = -1; return true; } }
class P { static void Main() { var (a, b) = new V(); Console.WriteLine(a + b); foreach (var x in new V()) Console.WriteLine(x); Console.WriteLine("4".TryIt(out var n) + "" + n); } }
