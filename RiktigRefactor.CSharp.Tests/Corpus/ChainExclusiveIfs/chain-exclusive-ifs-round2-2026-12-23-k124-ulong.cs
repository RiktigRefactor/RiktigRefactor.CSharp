// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{
    static void T(ulong v)
    {
        /*@a*/if (v == 18446744073709551615) { Console.WriteLine("first"); }
        if (v == 0xFFFFFFFFFFFFFFFF) { Console.WriteLine("second"); }
    }

    static void Main()
    {
        foreach (var x in new ulong[] { 0, 1, ulong.MaxValue, 9223372036854775808 }) { T(x); }
    }
}
