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
        delegate*<in int, void> d = &M;
        /*@a*/if (v == 1) { Console.WriteLine("first"); d(v); }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }
static void M(in int x) { Unsafe.AsRef(in x) = 2; }
    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
