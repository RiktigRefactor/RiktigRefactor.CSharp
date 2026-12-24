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

        /*@a*/if (v == 1) { Console.WriteLine("one"); }
        if (v == 2) { Console.WriteLine("two"); }
#if FOO
        else { Console.WriteLine("else"); }
#endif

    }

    static void Main()
    {
        for (var i = 0; i < 5; i++) { foreach (var c in new[] { false, true }) { T(i, c); } }
    }
}
