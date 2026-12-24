// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{
    static void T(int v)
    {
        /*@a*/if (v == -1) { Console.WriteLine("first"); }
        if (v == unchecked((int)0xFFFFFFFF)) { Console.WriteLine("second"); }
    }

    static void Main()
    {
        foreach (var x in new int[] { 0, 1, 2, -1, 65, int.MinValue, int.MaxValue }) { T(x); }
    }
}
