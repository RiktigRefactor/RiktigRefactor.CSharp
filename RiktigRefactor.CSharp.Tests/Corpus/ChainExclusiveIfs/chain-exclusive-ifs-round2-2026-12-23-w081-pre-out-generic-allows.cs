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
        var s = M<Span<int>>(out v); v = i;
        /*@a*/if (v == 1) { Console.WriteLine("first");  }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }
static T M<T>(out int x) where T : allows ref struct { x = 0; return default!; }
    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
