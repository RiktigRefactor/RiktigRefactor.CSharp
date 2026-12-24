// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
static class X { extension(ref int x) { public RS M() => new RS(in x); } }
ref struct RS { ref readonly int r; public RS(in int x) { r = ref x; } public void Set() { Unsafe.AsRef(in r) = 2; } }
class P
{
    static unsafe void T(int i)
    {
        int v = i;
        var s = v.M();
        /*@a*/if (v == 1) { Console.WriteLine("first"); s.Set(); }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
