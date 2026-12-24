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
        Span<int> s = default; for (var k = 0; k < 2; k++) { if (k == 1) { v = i;
        /*@a*/if (v == 1) { Console.WriteLine("first"); s[0] = 2; }
        if (v == 2) { Console.WriteLine("second"); }
        } else { s = M(out v); } }
        Console.WriteLine(v);
    }
static Span<int> M([UnscopedRef] out int x) { x = 0; return new Span<int>(ref x); }
    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
