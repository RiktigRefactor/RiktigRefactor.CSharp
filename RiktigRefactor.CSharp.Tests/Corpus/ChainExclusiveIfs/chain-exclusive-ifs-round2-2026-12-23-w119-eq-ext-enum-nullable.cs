// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
enum E { A, B }
static class X { extension(E?) { public static bool operator ==(E? a, E b) { Console.WriteLine("eq"); return true; } public static bool operator !=(E? a, E b) => false; } }
class P
{
    static unsafe void T(int i)
    {
        E? v = (E)i;
        
        /*@a*/if (v == E.A) { Console.WriteLine("first");  }
        if (v == E.B) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
