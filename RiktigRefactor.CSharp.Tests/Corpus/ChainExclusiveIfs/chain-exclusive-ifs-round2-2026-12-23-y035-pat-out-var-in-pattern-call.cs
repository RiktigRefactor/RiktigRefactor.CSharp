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
        if (!M(out var v, out var s)) return;
        v = i;
        /*@a*/if (v == 1) { Console.WriteLine("first"); s[0] = 2; }
        if (v == 2) { Console.WriteLine("second"); }
         Console.WriteLine(v);
    }
static bool M([UnscopedRef] out int x, out Span<int> s) { x = 0; s = new Span<int>(ref x); return true; }
    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
