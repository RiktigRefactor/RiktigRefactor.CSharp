// ATTACK a second
// ATTACK b second
// ATTACK c second
// ATTACK d second
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static IEnumerable<int> It() { int x = 1; try { yield return x; /*@a*/x = 2; yield return x; /*@b*/x = 3; yield return x; } finally { L("f" + x); } }
    static IEnumerable<int> It2() { int x = 1; yield return x; /*@c*/x = 2; yield return x; }
    static async System.Threading.Tasks.Task<int> As() { int x = 1; await System.Threading.Tasks.Task.Yield(); L(x); /*@d*/x = 2; await System.Threading.Tasks.Task.Yield(); return x; }
    static void Main() { foreach (var i in It()) { L(i); if (i == 2) break; } foreach (var i in It2()) L(i); L(As().GetAwaiter().GetResult()); }
}
