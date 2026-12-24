// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
class Cc { public void Deconstruct(out int x, out int y) { x = 0; y = 0; } }
class P
{
    static unsafe void T(int i)
    {
        int v = i;
        int w; (v, w) = new Cc(); v = i;
        /*@a*/if (v == 1) { Console.WriteLine("first");  }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
