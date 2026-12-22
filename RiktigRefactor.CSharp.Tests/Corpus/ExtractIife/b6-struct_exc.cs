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
// ATTACK o -
// ATTACK p -
// ATTACK q -
// ATTACK r -
// ATTACK u -
// ATTACK v -
// ATTACK w -
// ATTACK x -
// ATTACK y -
// ATTACK z -
// ATTACK n -
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
struct S { public int x; public void Inc() => x++; public int this[int k] { get => x; set => x = value; } public int P { get => x; set => x = value; } }
[InlineArray(2)] struct Buf { private int _e; }
static class X { public static void RI(this ref int i) => i++; }
class P {
    static void Thrower() => throw new Exception("t");
    static void Fill(Span<int> sp) { sp[0] = 5; }
    static void Main() {
        var s = new S(); var bv = new BitVector32(0); int n = 0; var e = new List<int> { 1, 2 }.GetEnumerator(); var b = new Buf(); var t = (new S(), 1);
        try { /*[a*/s.Inc(); Thrower();/*]a*/ } catch { Console.WriteLine(s.x); }
        try { /*[b*/bv[4] = true; Thrower();/*]b*/ } catch { Console.WriteLine(bv.Data); }
        try { /*[c*/n.RI(); Thrower();/*]c*/ } catch { Console.WriteLine(n); }
        try { /*[d*/e.MoveNext(); Thrower();/*]d*/ } catch { Console.WriteLine(e.Current); }
        try { /*[e*/b[0] = 3; Thrower();/*]e*/ } catch { Console.WriteLine(b[0]); }
        try { /*[f*/Fill(b); Thrower();/*]f*/ } catch { Console.WriteLine(b[0]); }
        try { /*[g*/t.Item1.Inc(); Thrower();/*]g*/ } catch { Console.WriteLine(t.Item1.x); }
        try { /*[h*/s[0] = 9; Thrower();/*]h*/ } catch { Console.WriteLine(s.x); }
        try { /*[i*/s.P = 19; Thrower();/*]i*/ } catch { Console.WriteLine(s.x); }
        try { /*[j*/s.P++; Thrower();/*]j*/ } catch { Console.WriteLine(s.x); }
        try { /*[k*/s.x = 29; Thrower();/*]k*/ } catch { Console.WriteLine(s.x); }
        try { /*[l*/s = new S { x = 39 }; Thrower();/*]l*/ } catch { Console.WriteLine(s.x); }
        try { /*[m*/Thrower(); s.Inc();/*]m*/ } catch { Console.WriteLine(s.x); }
        try { /*[o*/s.Inc();/*]o*/ } catch { Console.WriteLine(s.x); }
        try { /*[p*/n++;/*]p*/ } catch { Console.WriteLine(n); }
        try { /*[q*/n = n + 1;/*]q*/ } finally { Console.WriteLine(n); }
        try { /*[r*/n = checked(n + int.MaxValue); n = 5;/*]r*/ } catch { Console.WriteLine(n); }
        try { /*[u*/n = 100; n = n / (n - 100);/*]u*/ } catch { Console.WriteLine(n); }
        try { /*[v*/n = 200; var arr = new int[n - 201];/*]v*/ } catch { Console.WriteLine(n); }
        try { /*[w*/n = 300; object o = null!; o.ToString();/*]w*/ } catch { Console.WriteLine(n); }
        try { /*[x*/n = 400; n = int.Parse("zz");/*]x*/ } catch { Console.WriteLine(n); }
        try { /*[y*/n = 500; n += "abc"[n];/*]y*/ } catch { Console.WriteLine(n); }
        try { /*[z*/n = 600; _ = new[] { 1 }[n];/*]z*/ } catch { Console.WriteLine(n); }
        Console.WriteLine(Outer());
    }
    static int Outer() {
        int n = 0;
        try { n = 1; try { n = 2; } finally { /*[n*/n = 3; Thrower();/*]n*/ } } catch { return n; }
        return -1;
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
