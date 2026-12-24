// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
[InterpolatedStringHandler] ref struct H { public H(int a, int b) { } public void AppendLiteral(string s) { } public void AppendFormatted(in int q) { Unsafe.AsRef(in q) = 2; } }
class P
{
    static unsafe void T(int i)
    {
        int v = i;
        
        /*@a*/if (v == 1) { Console.WriteLine("first"); M($"x{v}"); }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }
static void M(H h) { }
    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
