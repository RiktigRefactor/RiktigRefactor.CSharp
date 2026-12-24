// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{
    static void T(bool? v)
    {
        /*@a*/if (v == false) { Console.WriteLine("first"); }
        if (v == default(bool)) { Console.WriteLine("second"); }
    }

    static void Main()
    {
        foreach (var x in new bool?[] { false, true, null }) { T(x); }
    }
}
