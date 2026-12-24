// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
class Cc { public void Deconstruct(out int x, out string y) { x = 0; y = "s"; } }
class P
{
    static unsafe void T(int i)
    {
        if (new Cc() is not (var v, var s)) return;
        v = i;
        /*@a*/if (v == 1) { Console.WriteLine("first"); Console.WriteLine(s); }
        if (v == 2) { Console.WriteLine("second"); }
         Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
