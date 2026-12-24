// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
ref struct RS { public int q; public void Set() { } public void Deconstruct(out int x, out int y) { x = 0; y = 0; } }
class P
{
    static unsafe void T(int i)
    {
        var r = new RS(); if (r is (var v, var s)) {
        v = i;
        /*@a*/if (v == 1) { Console.WriteLine("first"); r.Set(); }
        if (v == 2) { Console.WriteLine("second"); }
         Console.WriteLine(v);}
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
