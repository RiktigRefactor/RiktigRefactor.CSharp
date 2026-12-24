// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{
    static void T(uint v)
    {
        /*@a*/if (v == 4294967295u) { Console.WriteLine("first"); }
        if (v == 4294967295) { Console.WriteLine("second"); }
    }

    static void Main()
    {
        foreach (var x in new uint[] { 0, 1, uint.MaxValue }) { T(x); }
    }
}
