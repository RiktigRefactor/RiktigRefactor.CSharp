// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
enum E { A, B, C, D }
ref struct RS { ref readonly E r; public RS(in E x) { r = ref x; } public void Set() { Unsafe.AsRef(in r) = E.C; } }
static class X { extension(E) { public static RS operator +(in E x, E y) => new RS(in x); } }
class P
{
    static unsafe void T(int i)
    {
        E v = (E)i;
        
        /*@a*/if (v == E.B) { Console.WriteLine("first"); var s = v + E.A; s.Set(); }
        if (v == E.C) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
