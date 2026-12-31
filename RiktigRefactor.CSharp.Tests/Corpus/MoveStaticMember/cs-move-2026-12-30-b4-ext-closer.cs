// ATTACK a A.B.Q
// ATTACK b A.B.Q
// ATTACK c A.B.Q
using System; using System.Linq; using System.Collections.Generic;
static class R { public static int Dbl(this int x) => 2 * x; }
class P { public static int /*@a*/F(int i) => i.Dbl(); public static int /*@b*/G(int[] i) => i.Sum(); public static List<int> /*@c*/H(int[] i) => (from x in i orderby x descending select x).ToList(); static void Main() { Console.WriteLine(F(2) + G([1, 2]) + H([1, 2])[0]); } }
namespace A { static class X { public static int Dbl(this int x) => 99; public static int Sum(this int[] x) => 99; public static IOrderedEnumerable<int> OrderByDescending(this int[] a, Func<int, int> f) => a.OrderBy(f); } namespace B { class Q { } } }
