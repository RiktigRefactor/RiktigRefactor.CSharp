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
        
        /*@a*/if (v == 1) { Console.WriteLine("first"); 
#pragma warning disable CS9192
M(v);
#pragma warning restore CS9192
 }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }
static void M(ref readonly int x) { Unsafe.AsRef(in x) = 2; }
    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
