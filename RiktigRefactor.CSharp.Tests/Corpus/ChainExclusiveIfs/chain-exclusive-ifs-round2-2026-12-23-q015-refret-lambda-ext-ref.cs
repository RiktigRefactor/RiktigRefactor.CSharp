// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
static class X { public static void Mut(this ref int x) { x = 2; } }
class P
{
    static unsafe void T(int i)
    {
        int v = i;
        Action r = () => v.Mut();
        /*@a*/if (v == 1) { Console.WriteLine("first"); r(); }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 5; i++) { T(i); }
    }
}
