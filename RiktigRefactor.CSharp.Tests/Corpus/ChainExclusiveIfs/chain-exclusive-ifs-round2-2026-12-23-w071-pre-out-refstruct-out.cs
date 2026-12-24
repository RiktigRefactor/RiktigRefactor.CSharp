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
        M(out v, out var s); v = i;
        /*@a*/if (v == 1) { Console.WriteLine("first"); s[0] = 2; }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }
static void M([UnscopedRef] out int x, out Span<int> s) { x = 0; s = new Span<int>(ref x); }
    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
