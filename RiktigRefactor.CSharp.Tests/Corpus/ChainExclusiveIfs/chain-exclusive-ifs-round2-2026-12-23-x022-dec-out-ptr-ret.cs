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
        var p = M(out v); v = i;
        /*@a*/if (v == 1) { Console.WriteLine("first");  }
        if (v == 2) { Console.WriteLine("second"); }
        
    }
static unsafe int* M(out int x) { x = 0; return null; }
    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
