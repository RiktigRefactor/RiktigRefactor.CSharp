// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{
    static void T(long v)
    {
        /*@a*/if (v == -9223372036854775808) { Console.WriteLine("first"); }
        if (v == unchecked((long)0x8000000000000000)) { Console.WriteLine("second"); }
    }

    static void Main()
    {
        foreach (var x in new long[] { 0, 1, -1, long.MinValue, 4294967295, long.MaxValue, 9007199254740993 }) { T(x); }
    }
}
