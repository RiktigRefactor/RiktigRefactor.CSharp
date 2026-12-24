// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{
    static void T(char v)
    {
        /*@a*/if (v == '\0') { Console.WriteLine("first"); }
        if (v == default) { Console.WriteLine("second"); }
    }

    static void Main()
    {
        foreach (var x in new char[] { 'A', 'a', '\0', '\n', '\uFFFF', '\'', '\a', '\x1b', '\\', '\t' }) { T(x); }
    }
}
