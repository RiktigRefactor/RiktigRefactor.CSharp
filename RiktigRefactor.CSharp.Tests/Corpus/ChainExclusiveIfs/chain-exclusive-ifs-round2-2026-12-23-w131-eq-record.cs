// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
record Rr(int x);
class P
{
    static unsafe void T(int i)
    {
        Rr v = new Rr(i);
        
        /*@a*/if (v == null!) { Console.WriteLine("first");  }
        if (v == null) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
