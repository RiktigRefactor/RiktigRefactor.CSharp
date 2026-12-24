// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
class Cc { public void Deconstruct([UnscopedRef] out int x, out Span<int> y) { x = 0; y = new Span<int>(ref x); } }

class P
{
    static unsafe void T(int i)
    {
        int v; Span<int> s; int q; ((v, s), q) = (new Cc(), 1);
        v = i;
        /*@a*/if (v == 1) { Console.WriteLine("first"); s[0] = 2; }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
