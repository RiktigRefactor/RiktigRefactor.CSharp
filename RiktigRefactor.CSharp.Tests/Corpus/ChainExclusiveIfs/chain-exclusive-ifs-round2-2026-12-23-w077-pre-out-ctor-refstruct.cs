// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
ref struct RS { ref int r; public RS([UnscopedRef] out int x) { x = 0; r = ref x; } public void Set() { r = 2; } }
class P
{
    static unsafe void T(int i)
    {
        int v = i;
        var s = new RS(out v); v = i;
        /*@a*/if (v == 1) { Console.WriteLine("first"); s.Set(); }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
