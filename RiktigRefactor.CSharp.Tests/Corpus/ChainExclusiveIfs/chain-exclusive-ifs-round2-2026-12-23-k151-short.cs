// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{
    static void T(short v)
    {
        /*@a*/if (v == -32768) { Console.WriteLine("first"); }
        if (v == 32768) { Console.WriteLine("second"); }
    }

    static void Main()
    {
        foreach (var x in new short[] { 0, -1, 65 }) { T(x); }
    }
}
