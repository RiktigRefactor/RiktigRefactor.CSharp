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
        var acts = new List<Func<int>>();
        /*@a*/if (v == 1) { Console.WriteLine("first"); var q = 1; acts.Add(() => q); }
        if (v == 2) { var q = 2; acts.Add(() => q + v); } foreach (var f in acts) Console.WriteLine(f()); if (v == 3) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
