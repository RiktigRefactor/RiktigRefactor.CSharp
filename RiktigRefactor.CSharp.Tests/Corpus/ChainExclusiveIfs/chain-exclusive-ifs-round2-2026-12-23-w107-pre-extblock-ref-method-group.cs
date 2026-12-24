// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
static class X { extension(int x) { public void Mut() { x = 2; } } }
class P
{
    static unsafe void T(int i)
    {
        int v = i;
        var w = v; Action f = () => v.Mut();
        /*@a*/if (v == 1) { Console.WriteLine("first"); f(); }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
