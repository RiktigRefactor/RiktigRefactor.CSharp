// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
public class Cq { public void M(in int x) { Unsafe.AsRef(in x) = 2; } }
class P
{
    static unsafe void T(int i)
    {
        int v = i;
        dynamic d = new Cq();
        /*@a*/if (v == 1) { Console.WriteLine("first"); d.M(v); }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
