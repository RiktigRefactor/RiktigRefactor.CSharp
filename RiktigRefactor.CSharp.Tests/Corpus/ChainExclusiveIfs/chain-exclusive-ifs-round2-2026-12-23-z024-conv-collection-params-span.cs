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
        var s = M(v);
        /*@a*/if (v == 1) { Console.WriteLine("first"); Console.WriteLine(s.Length); }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }
static int[] M(params ReadOnlySpan<int> x) => x.ToArray();
    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
