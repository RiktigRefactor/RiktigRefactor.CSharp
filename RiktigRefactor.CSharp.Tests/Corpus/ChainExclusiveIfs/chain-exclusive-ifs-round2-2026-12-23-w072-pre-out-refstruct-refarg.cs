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
        Span<int> s = default; M(out v, ref s); v = i;
        /*@a*/if (v == 1) { Console.WriteLine("first"); s[0] = 2; }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }
static void M(out int x, ref Span<int> s) { x = 0; s = new int[1]; }
    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
