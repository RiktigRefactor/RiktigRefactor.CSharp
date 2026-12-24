// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{
    static void T(int v, bool c)
    {

        /*@a*/if (v == 1) lock (typeof(P)) if (c) { Console.WriteLine("one c"); } else if (v == 9) { Console.WriteLine("x"); }
        if (v == 2) { Console.WriteLine("two"); }

    }

    static void Main()
    {
        for (var i = 0; i < 5; i++) { foreach (var c in new[] { false, true }) { T(i, c); } }
    }
}
