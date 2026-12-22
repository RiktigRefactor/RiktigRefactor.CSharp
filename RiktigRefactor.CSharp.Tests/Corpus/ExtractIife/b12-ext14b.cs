// ATTACK f -
// ATTACK l -
// ATTACK m -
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
        r.Set(9); Console.WriteLine(r.x);
        e.Next(); Console.WriteLine(e);
        d.AddDay(); Console.WriteLine(d.Day);
        n.Fill(); Console.WriteLine(n);
        b.Flip(); Console.WriteLine(b);
        /*[f*/t.Swap();/*]f*/ Console.WriteLine(t);
        g.Clear(); Console.WriteLine(g);
        var h = db.Half + 1; Console.WriteLine(db);
        ch.Zero(); Console.WriteLine((int)ch);
        if (b.Toggle()) Console.WriteLine("t"); Console.WriteLine(b);
        var k = r.Bump; Console.WriteLine(r.x);
        var hd = new Holder();
        /*[l*/hd.f.Bump(); Holder.sf.Bump(); hd.arr[0].Bump();/*]l*/ Console.WriteLine(hd.f + Holder.sf + hd.arr[0]);
        var m = /*[m*/i.Peek() + L.PeekL()/*]m*/; Console.WriteLine(m);
        i.Self() = 42; Console.WriteLine(i);
        i.Self()++; Console.WriteLine(i);
        var p = i is { Next: > 0 }; Console.WriteLine(i);
        var q = i switch { { Next: > 0 } => 1, _ => 0 }; Console.WriteLine(i);
        var s = new[] { i.Next, i.Next }; Console.WriteLine(i);
        for (int z = 0; z < 3; z++) i.Bump(); Console.WriteLine(i);
        Console.WriteLine(i.this_() + i.Next); Console.WriteLine(i);
        var v = i.Next > 0 ? i : -i; Console.WriteLine(i + " " + v);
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
