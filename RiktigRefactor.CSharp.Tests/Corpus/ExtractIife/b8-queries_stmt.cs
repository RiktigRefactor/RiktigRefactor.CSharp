// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
struct Q { public int x; public Q Select(Func<int, int> f) { x++; return this; } public Q Where(Func<int, bool> f) { x++; return this; } public int Sum() => x; }
class P {
    int fld = 2;
    void Run() {
        var s = new Q(); int[] xs = { 1, 2, 3 }; int k = 10;
        /*[a*/var q = from v in s select v; Console.WriteLine(q.x);/*]a*/ Console.WriteLine(s.x);
        var r1 = /*[b*/(from v in xs where v > fld select v + k).Sum()/*]b*/; Console.WriteLine(r1);
        var r2 = /*[c*/(from v in xs let w = v * fld orderby w descending select (v, w)).First()/*]c*/; Console.WriteLine(r2);
        var r3 = /*[d*/(from v in xs from u in xs where u == v + fld select u).Count()/*]d*/; Console.WriteLine(r3);
        var r4 = /*[e*/(from v in xs group v by v % fld into g select g.Key + g.Count()).Sum()/*]e*/; Console.WriteLine(r4);
        var r5 = /*[f*/(from v in xs join u in xs on v equals u - fld select v).ToArray().Length/*]f*/; Console.WriteLine(r5);
        var r6 = /*[g*/(from v in s select v).x/*]g*/; Console.WriteLine(s.x + " " + r6);
        /*[h*/foreach (var v in from z in xs where z > fld select z) Console.WriteLine(v + k);/*]h*/
    }
    static void Main() => new P().Run();
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
