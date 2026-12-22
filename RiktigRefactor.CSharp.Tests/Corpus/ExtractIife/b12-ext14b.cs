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
// ATTACK s -
// ATTACK t -
// ATTACK u -
// ATTACK v -
// ATTACK w -
// ATTACK x -
readonly struct RS { public readonly int x; public RS(int x) { this.x = x; } }
enum En { A, B }
static class E {
    extension(ref RS r) { public void Set(int v) { r = new RS(v); } public int Bump => (r = new RS(r.x + 1)).x; }
    extension(ref En e) { public void Next() { e = En.B; } }
    extension(ref DateTime d) { public void AddDay() { d = d.AddDays(1); } }
    extension(ref int? n) { public void Fill() { n = 5; } }
    extension(ref bool b) { public void Flip() { b = !b; } public bool Toggle() { b = !b; return b; } }
    extension(ref (int a, int b) t) { public void Swap() { t = (t.b, t.a); } }
    extension(ref Guid g) { public void Clear() { g = Guid.Empty; } }
    extension(ref double d) { public double Half { get { d /= 2; return d; } } }
    extension<T>(ref T t) where T : struct { public void Zero() { t = default; } }
    extension(ref int i) { public void Bump() { i++; } public int Next => ++i; public ref int Self() => ref i; public int this_() => i; }
    extension(in int i) { public int Peek() => i; }
    extension(ref readonly long l) { public long PeekL() => l; }
}
class Holder { public int f; public static int sf; public int[] arr = new int[1]; }
class P {
    static void Main() {
        var r = new RS(1); var e = En.A; var d = new DateTime(2020, 1, 1); int? n = null; bool b = false; var t = (a: 1, b: 2); var g = Guid.NewGuid(); double db = 8; char ch = 'a'; long L = 3; int i = 0;
        /*[a*/r.Set(9);/*]a*/ Console.WriteLine(r.x);
        /*[b*/e.Next();/*]b*/ Console.WriteLine(e);
        /*[c*/d.AddDay();/*]c*/ Console.WriteLine(d.Day);
        /*[d*/n.Fill();/*]d*/ Console.WriteLine(n);
        /*[e*/b.Flip();/*]e*/ Console.WriteLine(b);
        /*[f*/t.Swap();/*]f*/ Console.WriteLine(t);
        /*[g*/g.Clear();/*]g*/ Console.WriteLine(g);
        var h = /*[h*/db.Half + 1/*]h*/; Console.WriteLine(db);
        /*[i*/ch.Zero();/*]i*/ Console.WriteLine((int)ch);
        if (/*[j*/b.Toggle()/*]j*/) Console.WriteLine("t"); Console.WriteLine(b);
        var k = /*[k*/r.Bump/*]k*/; Console.WriteLine(r.x);
        var hd = new Holder();
        /*[l*/hd.f.Bump(); Holder.sf.Bump(); hd.arr[0].Bump();/*]l*/ Console.WriteLine(hd.f + Holder.sf + hd.arr[0]);
        var m = /*[m*/i.Peek() + L.PeekL()/*]m*/; Console.WriteLine(m);
        /*[n*/i.Self() = 42;/*]n*/ Console.WriteLine(i);
        /*[o*/i.Self()++;/*]o*/ Console.WriteLine(i);
        var p = /*[p*/i is { Next: > 0 }/*]p*/; Console.WriteLine(i);
        var q = /*[q*/i switch { { Next: > 0 } => 1, _ => 0 }/*]q*/; Console.WriteLine(i);
        var s = /*[s*/new[] { i.Next, i.Next }/*]s*/; Console.WriteLine(i);
        /*[t*/for (int z = 0; z < 3; z++) i.Bump();/*]t*/ Console.WriteLine(i);
        /*[u*/Console.WriteLine(i.this_() + i.Next);/*]u*/ Console.WriteLine(i);
        var v = /*[v*/i.Next > 0 ? i : -i/*]v*/; Console.WriteLine(i + " " + v);
        /*[w*/E.Bump(ref i);/*]w*/ Console.WriteLine(i);
        /*[x*/_ = E.get_Next(ref i);/*]x*/ Console.WriteLine(i);
    }
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
