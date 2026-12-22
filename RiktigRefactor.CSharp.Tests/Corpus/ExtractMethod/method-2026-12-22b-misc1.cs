// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
// ATTACK h Extracted
// ATTACK i Extracted
// ATTACK j Extracted
using System;
using System.Runtime.CompilerServices;
struct S { public int x; public void Inc() => x++; }
[InlineArray(2)] struct Buf { S e; }
class H { static S fs; public static S SP { get { /*[a*/field/*]a*/.Inc(); return field; } } }
unsafe class P
{
    int f = 2;
    static void Poke(in int v) => Unsafe.AsRef(in v) = 99;
    static void PokeT(TypedReference tr) { __refvalue(tr, int) = 77; }
    void Run()
    {
        Console.WriteLine(H.SP.x);
        Buf buf = default;
        /*[b*/buf[1]/*]b*/.Inc();
        Console.WriteLine(buf[1].x);
        int x = 1;
        /*[c*/Poke(x);/*]c*/
        Console.WriteLine(x);
        /*[d*/PokeT(__makeref(x));/*]d*/
        Console.WriteLine(x);
        /*[e*/int* p = &x; *p = 5;/*]e*/
        Console.WriteLine(x);
        int n = 7; string t = "abc";
        switch (n, /*[f*/t.Length/*]f*/) { case (7, var len): Console.WriteLine(len); break; }
        int u;
        /*[g*/Console.WriteLine(nameof(u) + f);/*]g*/
        u = 1; Console.WriteLine(u);
        var o = new P { f = /*[h*/f + 1/*]h*/ };
        /*[i*/var o2 = new P { f = f }; var an = new { f, g = f }; var tu = (f, 1);/*]i*/
        Console.WriteLine(o.f + o2.f + an.f + an.g + tu.f);
        Console.WriteLine(/*[j*/o is P { f: 3 } && f == 2/*]j*/);
    }
    static void Main() { new P().Run(); }
}
