// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
// ATTACK k -
// ATTACK l -
// ATTACK m -
// ATTACK n -
// ATTACK o -
// ATTACK p -
// ATTACK q -
// ATTACK r -
struct S { public int x; public int IncGet() => ++x; }
class P {
    static void Main() {
        var arr = new[] { new S(), new S { x = 10 } };
        var q1 = from s in arr let k = 1 select /*[a*/s.IncGet() + s.x/*]a*/; Console.WriteLine(string.Join(",", q1));
        var q2 = from s in arr select /*[b*/s.IncGet() + s.x/*]b*/; Console.WriteLine(string.Join(",", q2));
        var q3 = from i in new[] { 1 } let t = new S() select /*[c*/t.IncGet() + t.x/*]c*/; Console.WriteLine(string.Join(",", q3));
        var q4 = from i in new[] { 1 } from s in arr select /*[d*/s.IncGet() * 100 + s.x + i/*]d*/; Console.WriteLine(string.Join(",", q4));
        var q5 = from s in arr let k = 1 where /*[e*/s.IncGet() > 0/*]e*/ select s.x; Console.WriteLine(string.Join(",", q5));
        var q6 = from s in arr let k = 1 select /*[f*/s.x + k/*]f*/; Console.WriteLine(string.Join(",", q6));
        var q7 = from s in arr let k = 1 select /*[g*/s.ToString() + s.x/*]g*/; Console.WriteLine(string.Join(",", q7));
        var q8 = from s in arr join z in arr on s.x equals z.x select /*[h*/s.IncGet() + z.IncGet() + s.x/*]h*/; Console.WriteLine(string.Join(",", q8));
        var q9 = from s in arr group s by s.x into g select /*[i*/g.Key + g.Count()/*]i*/; Console.WriteLine(string.Join(",", q9));
        foreach (var s in arr) { var r = /*[j*/s.x * 2/*]j*/; /*[k*/Console.WriteLine(s.IncGet() + s.x);/*]k*/ Console.WriteLine(r + s.x); }
        foreach (var (a, b) in new[] { (new S(), 1) }) { /*[l*/Console.WriteLine(a.IncGet() + a.x + b);/*]l*/ Console.WriteLine(a.x); }
        if (arr[0] is var ps) { /*[m*/Console.WriteLine(ps.IncGet() + ps.x);/*]m*/ Console.WriteLine(ps.x); }
        var anon = new { s = new S() }; /*[n*/Console.WriteLine(anon.s.IncGet() + anon.s.x);/*]n*/
        var tup = (s: new S(), 1); /*[o*/Console.WriteLine(tup.s.IncGet() + tup.s.x);/*]o*/ Console.WriteLine(tup.s.x);
        Action<S> act = p => { /*[p*/Console.WriteLine(p.IncGet() + p.x);/*]p*/ Console.WriteLine(p.x); }; act(new S());
        try { throw new Ex(); } catch (Ex ex) { /*[q*/Console.WriteLine(ex.s.IncGet() + ex.s.x);/*]q*/ }
        S? ns = new S(); /*[r*/Console.WriteLine(ns.Value.IncGet() + ns.Value.x + ns?.IncGet());/*]r*/
    }
}
class Ex : Exception { public S s; }
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
