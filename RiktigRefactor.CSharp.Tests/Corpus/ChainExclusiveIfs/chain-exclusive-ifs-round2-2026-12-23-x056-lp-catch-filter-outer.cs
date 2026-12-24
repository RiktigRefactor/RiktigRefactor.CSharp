// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{
    static unsafe void T(int i)
    {
        int v = i;
        try { try {
        /*@a*/if (v == 1) { Console.WriteLine("first"); throw new Exception(); }
        if (v == 2) { Console.WriteLine("second"); }
        } finally { Console.WriteLine("inner " + v); } } catch when (W(v)) { }
        Console.WriteLine(v);
    }
static bool W(int x) { Console.WriteLine("filter " + x); return true; }
    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
