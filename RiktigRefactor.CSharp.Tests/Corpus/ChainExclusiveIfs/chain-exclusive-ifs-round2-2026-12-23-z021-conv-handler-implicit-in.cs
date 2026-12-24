// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
[InterpolatedStringHandler] ref struct H { public H(int a, int b, in int x) { Unsafe.AsRef(in x) = 2; } public void AppendLiteral(string s) { } public void AppendFormatted(int q) { } }
class P
{
    static unsafe void T(int i)
    {
        int v = i;
        
        /*@a*/if (v == 1) { Console.WriteLine("first"); M(v, $"x{1}"); }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }
static void M(in int x, [InterpolatedStringHandlerArgument("x")] H h) { }
    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
