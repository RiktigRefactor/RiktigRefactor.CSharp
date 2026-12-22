// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK m -
// ATTACK n -
// ATTACK o -
// ATTACK p -
// ATTACK q -
// ATTACK r -
// ATTACK v -
// ATTACK w -
struct S { public int x; }
static class E {
    extension(ref int i) {
        public void Bump() { i++; }
        public int BumpGet() { return ++i; }
        public int Next => ++i;
        public int Val { get => i; set => i = value; }
    }
    extension(ref S s) {
        public void Inc() { s.x++; }
        public int IncGet() => ++s.x;
        public int NextX => ++s.x;
        public int PX { get => s.x; set => s.x = value; }
        public void Deconstruct(out int a, out int b) { a = s.x++; b = 0; }
    }
    extension<T>(ref T t) where T : struct {
        public void Reset() { t = default; }
        public bool ResetGet() { t = default; return true; }
    }
    extension(in S s) { public int Peek() => s.x; }
    extension(S s) { public int ByVal() { s.x++; return s.x; } }
    public static void OldInc(this ref S s) => s.x++;
    public static int OldIncGet(this ref S s) => ++s.x;
    public static int OldBumpGet(this ref int i) => ++i;
}
class P {
    static void Thrower() => throw new Exception("t");
    static void Main() {
        int i = 1; var s = new S(); var t = (s: new S(), n: 5); int j = 7; long L = 9;
        i.Bump(); Console.WriteLine(i);
        var r1 = i.BumpGet(); Console.WriteLine(i + " " + r1);
        var r2 = i.Next; Console.WriteLine(i + " " + r2);
        i.Val = 50; Console.WriteLine(i);
        i.Val += 5; Console.WriteLine(i);
        /*[f*/s.Inc();/*]f*/ Console.WriteLine(s.x);
        var r3 = /*[g*/s.IncGet()/*]g*/; Console.WriteLine(s.x + " " + r3);
        var r4 = /*[h*/s.NextX + 0/*]h*/; Console.WriteLine(s.x + " " + r4);
        /*[i*/s.PX = 70;/*]i*/ Console.WriteLine(s.x);
        j.Reset(); Console.WriteLine(j);
        var r5 = L.ResetGet(); Console.WriteLine(L);
        /*[m*/t.s.Inc(); t.n.Bump();/*]m*/ Console.WriteLine(t.s.x + " " + t.n);
        var r6 = /*[n*/s.Peek() + s.ByVal()/*]n*/; Console.WriteLine(s.x + " " + r6);
        /*[o*/s.OldInc();/*]o*/ Console.WriteLine(s.x);
        var r7 = /*[p*/s.OldIncGet()/*]p*/; Console.WriteLine(s.x + " " + r7);
        var r8 = /*[q*/i.OldBumpGet()/*]q*/; Console.WriteLine(i + " " + r8);
        /*[r*/E.Bump(ref i);/*]r*/ Console.WriteLine(i);
        try { i.Bump(); Thrower(); } catch { Console.WriteLine(i); }
        Console.WriteLine(i.Next + i); Console.WriteLine(i);
        if (i.Next > 0) Console.WriteLine("pos"); Console.WriteLine(i);
        /*[v*/s.PX++;/*]v*/ Console.WriteLine(s.x);
        var r9 = /*[w*/s is { NextX: > 0 }/*]w*/; Console.WriteLine(s.x);
        var r10 = $"{i.Next}"; Console.WriteLine(i + r10);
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
