// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
static class X { public static void M(this ref int x, [InterpolatedStringHandlerArgument("x")] H h) { } }
[InterpolatedStringHandler] ref struct H { public H(int a, int b, ref int x) { x = 2; } public void AppendLiteral(string s) { } public void AppendFormatted(int q) { } }
class P
{
    static unsafe void T(int i)
    {
        int v = i;
        
        /*@a*/if (v == 1) { Console.WriteLine("first"); v.M($"x{1}"); }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
