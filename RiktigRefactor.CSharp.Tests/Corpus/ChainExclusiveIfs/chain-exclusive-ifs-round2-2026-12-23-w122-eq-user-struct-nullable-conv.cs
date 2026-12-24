// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
struct Int { public int x; public static implicit operator Int(int i) => new Int { x = i }; public static implicit operator int(Int i) { Console.WriteLine("conv"); return i.x; } }
class P
{
    static unsafe void T(int i)
    {
        Int? v = (Int)i;
        
        /*@a*/if (v == 1) { Console.WriteLine("first");  }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
