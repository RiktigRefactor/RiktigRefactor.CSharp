// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
class Cs { static int n; public static implicit operator string(Cs i) { Console.WriteLine("conv"); return (++n).ToString(); } }
class P
{
    static unsafe void T(int i)
    {
        Cs v = new Cs();
        
        /*@a*/if (v == "1") { Console.WriteLine("first");  }
        if (v == "2") { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
