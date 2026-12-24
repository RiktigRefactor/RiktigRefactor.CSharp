// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
class Cc { public int x; public ref int Q => ref x; }
class P
{
    static unsafe void T(int i)
    {
        var c = new Cc(); if (c is not { Q: var v }) return;
        v = i;
        /*@a*/if (v == 1) { Console.WriteLine("first"); c.x = 2; }
        if (v == 2) { Console.WriteLine("second"); }
         Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
