// ATTACK a Q --widen-accessibility
using System; using System.Collections.Generic; using System.Collections;
class P : IEnumerable<int> { IEnumerator<int> GetEnumerator() { yield return 1; } IEnumerator<int> IEnumerable<int>.GetEnumerator() { yield return 7; } IEnumerator IEnumerable.GetEnumerator() => null!; public static int /*@a*/F(P p) => p.GetEnumerator().MoveNext() ? 1 : 2; }
class Q { }
class M { static void Main() { foreach (var x in new P()) Console.WriteLine(x); Console.WriteLine(P.F(new P())); } }
