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
        for (var k = 0; k < 3; k++) {
        /*@a*/if (v == 1) { Console.WriteLine("first"); Console.WriteLine(k); }
        if (v == 2) { Console.WriteLine("second"); }
        v = k + 1; }
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
