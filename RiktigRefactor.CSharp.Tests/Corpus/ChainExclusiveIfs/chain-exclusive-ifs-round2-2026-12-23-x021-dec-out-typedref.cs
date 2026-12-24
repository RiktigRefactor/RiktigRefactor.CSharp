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
        int v;
        var tr = __makeref(i); M(out v, tr); v = i;
        /*@a*/if (v == 1) { Console.WriteLine("first");  }
        if (v == 2) { Console.WriteLine("second"); }
        
    }
static void M(out int x, TypedReference t) { x = 0; }
    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
