// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{
    static unsafe void T(int i)
    {
        int v = i;
        ref int r = ref M(out v); v = i;
        /*@a*/if (v == 1) { Console.WriteLine("first"); r = 2; }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }
static ref int M([UnscopedRef] out int x) { x = 0; return ref x; }
    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
