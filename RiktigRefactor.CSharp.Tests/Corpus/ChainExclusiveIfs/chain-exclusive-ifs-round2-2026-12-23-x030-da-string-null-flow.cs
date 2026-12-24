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
        string? v = i == 0 ? null : i.ToString();
        
        /*@a*/if (v == "1") { Console.WriteLine("first"); Console.WriteLine(v.Length); }
        if (v == null) { Console.WriteLine("second"); }
        if (v == null) return;
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
