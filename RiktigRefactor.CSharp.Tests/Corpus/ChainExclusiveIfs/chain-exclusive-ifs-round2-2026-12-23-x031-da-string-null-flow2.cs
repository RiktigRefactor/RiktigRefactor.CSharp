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
        
        /*@a*/if (v == null) { Console.WriteLine("first");  }
        if (v == "2") { Console.WriteLine(v.Length); } if (v == "3") { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
