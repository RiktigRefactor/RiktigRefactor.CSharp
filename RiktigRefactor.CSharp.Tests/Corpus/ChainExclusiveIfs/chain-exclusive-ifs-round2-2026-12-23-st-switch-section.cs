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

        switch (c)
        {
            case true:
                /*@a*/if (v == 1) { Console.WriteLine("one"); }
                if (v == 2) { Console.WriteLine("two"); }
                break;
            default:
                /*@b*/if (v == 1) { Console.WriteLine("one"); break; }
                if (v == 2) { Console.WriteLine("two"); }
                break;
        }

    }

    static void Main()
    {
        for (var i = 0; i < 5; i++) { foreach (var c in new[] { false, true }) { T(i, c); } }
    }
}
