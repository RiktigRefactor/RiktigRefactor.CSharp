// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
static class X { public static void M(this ref int? x) { x = 2; } }
class P
{
    static unsafe void T(int i)
    {
        int? v = i;
        
        /*@a*/if (v == 1) { Console.WriteLine("first"); v.M(); }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
