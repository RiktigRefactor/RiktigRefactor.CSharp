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

#if FOO
        ref int r = ref v;
        Action a = null;
#else
        Action a = () => { };
#endif
        /*@a*/if (v == 1) { Console.WriteLine("one"); a(); }
        if (v == 2) { Console.WriteLine("two"); }

    }

    static void Main()
    {
        for (var i = 0; i < 5; i++) { foreach (var c in new[] { false, true }) { T(i, c); } }
    }
}
