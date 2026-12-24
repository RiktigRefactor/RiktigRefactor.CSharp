// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
static class X { public static int M(this in int x) { Unsafe.AsRef(in x) = 2; return 0; } }
class P
{
    static unsafe void T(int i)
    {
        int? v = i;
        
        /*@a*/if (v == 1) { Console.WriteLine("first"); var s = v?.M(); }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
