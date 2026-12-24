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
        while (true) {
        /*@a*/if (v == 1) { Console.WriteLine("first"); break; }
        if (v == 2) { break; } v = 1; if (v == 7) { Console.WriteLine("second"); }
        }
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
