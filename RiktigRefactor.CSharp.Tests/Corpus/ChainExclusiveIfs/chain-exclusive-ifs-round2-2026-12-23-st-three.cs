// ATTACK a -
// ATTACK b -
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

        /*@a*/if (v == 1) { Console.WriteLine("one"); }
        /*@b*/if (v == 2) { Console.WriteLine("two"); }
        if (v == 1) { Console.WriteLine("one again"); }

    }

    static void Main()
    {
        for (var i = 0; i < 5; i++) { foreach (var c in new[] { false, true }) { T(i, c); } }
    }
}
