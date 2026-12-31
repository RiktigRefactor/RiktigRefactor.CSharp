// ATTACK a Q --widen-accessibility
using System; using System.Collections.Generic;
class P { IEnumerator<int> GetEnumerator() { yield return 1; } public static int /*@a*/F(P p) { foreach (var x in p) return x; return p.GetEnumerator() == null ? 1 : 2; } }
static class X { public static IEnumerator<int> GetEnumerator(this P p) { yield return 9; } }
class Q { }
class M { static void Main() { foreach (var x in new P()) Console.WriteLine(x); Console.WriteLine(P.F(new P())); } }
