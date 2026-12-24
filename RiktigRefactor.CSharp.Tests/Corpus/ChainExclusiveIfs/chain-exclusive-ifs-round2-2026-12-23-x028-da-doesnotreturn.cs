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
        int v = i; try {
        
        /*@a*/if (v == 1) { Console.WriteLine("first"); Fail(); }
        if (v == 2) { Console.WriteLine("second"); }
        } catch { Console.WriteLine("caught"); }
        Console.WriteLine(v);
    }
[DoesNotReturn] static void Fail() { throw new Exception(); }
    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
