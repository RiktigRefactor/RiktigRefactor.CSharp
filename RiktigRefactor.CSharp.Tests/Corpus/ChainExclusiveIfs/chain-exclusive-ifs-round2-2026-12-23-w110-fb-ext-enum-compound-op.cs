// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
enum E { A, B, C, D }
static class X { public static void Bump(this ref E x) { x = E.C; } }
class P
{
    static unsafe void T(int i)
    {
        E v = (E)i;
        
        /*@a*/if (v == E.B) { Console.WriteLine("first"); v.Bump(); }
        if (v == E.C) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
