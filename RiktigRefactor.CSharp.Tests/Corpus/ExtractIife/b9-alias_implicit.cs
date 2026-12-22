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
using System.Diagnostics.CodeAnalysis;
struct W { public int x; [UnscopedRef] public Span<int> AsSpan() => new Span<int>(ref x); [UnscopedRef] public ref int R => ref x; [UnscopedRef] public ref int GetR() => ref x;
    [UnscopedRef] public readonly ref readonly int RO => ref x; public void Inc() => x++; }
ref struct RS { public ref readonly int r; public RS(in int v) { r = ref v; } }
static class X {
    public static ref readonly int Peek(in int v) => ref v;
    public static ref readonly W PeekW(in W v) => ref v;
    public static ref int AsRef(this ref int i) => ref i;
    extension(ref int i) { public ref int AsRef2() => ref i; }
    public static ReadOnlySpan<int> Sp(in int v) => new ReadOnlySpan<int>(in v);
}
class P {
    static void Main() {
        { var w = new W(); var sp = w.AsSpan(); /*[a*/w.x = 5;/*]a*/ Console.WriteLine(sp[0]); }
        { var w = new W(); ref int r = ref w.R; /*[b*/w.x = 5;/*]b*/ Console.WriteLine(r); }
        { var w = new W(); ref int r = ref w.GetR(); /*[c*/w.x = 5;/*]c*/ Console.WriteLine(r); }
        { var w = new W(); ref readonly int r = ref w.RO; /*[d*/w.x = 5;/*]d*/ Console.WriteLine(r); }
        { int a = 1; ref readonly int r = ref X.Peek(a); /*[e*/a = 5;/*]e*/ Console.WriteLine(r); }
        { int a = 1; ref readonly int r = ref X.Peek(in a); /*[f*/a = 5;/*]f*/ Console.WriteLine(r); }
        { int a = 1; var rs = new RS(a); /*[g*/a = 5;/*]g*/ Console.WriteLine(rs.r); }
        { int a = 1; ref int r = ref a.AsRef(); /*[h*/a = 5;/*]h*/ Console.WriteLine(r); }
        { int a = 1; ref int r = ref a.AsRef2(); /*[i*/a = 5;/*]i*/ Console.WriteLine(r); }
        { int a = 1; var sp = X.Sp(a); /*[j*/a = 5;/*]j*/ Console.WriteLine(sp[0]); }
        { var w = new W(); ref readonly W r = ref X.PeekW(w); /*[k*/w.Inc();/*]k*/ Console.WriteLine(r.x); }
        { var w = new W(); var sp = w.AsSpan(); /*[l*/w.Inc();/*]l*/ Console.WriteLine(sp[0]); }
        { int a = 1; ref readonly int r = ref X.Peek(a); /*[m*/a = 5; a++;/*]m*/ Console.WriteLine(r + a); }
        { int a = 1; ref readonly int r = ref X.Peek(a); /*[n*/Console.WriteLine(a);/*]n*/ Console.WriteLine(r); }
        { int a = 1; var sp = X.Sp(a); try { /*[o*/a = 5; throw new Exception();/*]o*/ } catch { Console.WriteLine(sp[0]); } }
        { int a = 1; var sp = X.Sp(a); for (int i = 0; i < 2; i++) { /*[p*/a += 5;/*]p*/ Console.WriteLine(sp[0]); } }
        { int a = 1; var sp = X.Sp(a); int b = /*[q*/a * 2/*]q*/; Console.WriteLine(sp[0] + b); }
        { var w = new W(); var sp = w.AsSpan(); sp[0] = 3; int b = /*[r*/w.x * 2/*]r*/; Console.WriteLine(b); }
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
