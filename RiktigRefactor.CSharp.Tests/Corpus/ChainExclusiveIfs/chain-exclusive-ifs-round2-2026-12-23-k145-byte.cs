// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{
    static void T(byte v)
    {
        /*@a*/if (v == 255) { Console.WriteLine("first"); }
        if (v == unchecked((byte)-1)) { Console.WriteLine("second"); }
    }

    static void Main()
    {
        foreach (var x in new byte[] { 0, 1, 65, 255 }) { T(x); }
    }
}
