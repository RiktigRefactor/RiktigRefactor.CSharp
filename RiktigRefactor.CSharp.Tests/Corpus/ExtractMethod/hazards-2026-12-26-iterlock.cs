// ATTACK a Pulled
// ATTACK b Pulled
// ATTACK c Pulled
// ATTACK d Pulled
using System; using System.Collections.Generic; using System.Threading;
class P { static object g = new(); static IEnumerable<int> It(int a) { /*[a*/Console.WriteLine("start"); int s = a * 2;/*]a*/ yield return s; lock (g) { /*[b*/s++; Console.WriteLine(Monitor.IsEntered(g));/*]b*/ } yield return s; try { yield return /*[c*/s + a/*]c*/; } finally { /*[d*/Console.WriteLine("fin" + s);/*]d*/ } }
 static void Main() { var e = It(1); Console.WriteLine("lazy"); foreach (var x in e) Console.WriteLine(x); using var y = It(2).GetEnumerator(); y.MoveNext(); y.MoveNext(); y.MoveNext(); } }
