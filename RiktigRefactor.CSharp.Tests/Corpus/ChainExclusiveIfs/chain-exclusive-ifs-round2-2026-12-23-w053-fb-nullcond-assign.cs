// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
class Cc { public int v; }
class P
{
    static unsafe void T(int i)
    {
        int v = i;
        Cc? o = new Cc();
        /*@a*/if (v == 1) { Console.WriteLine("first"); o?.v = v = 2; }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
