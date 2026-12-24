// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
static class X { public static ref int GetPinnableReference(this ref int x) => ref x; }
class P
{
    static unsafe void T(int i)
    {
        int v = i;
        int* q = null; fixed (int* p = v) { q = p; }
        /*@a*/if (v == 1) { Console.WriteLine("first"); Console.WriteLine(q == null); }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
