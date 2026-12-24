// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
enum E { A, B, C = 1, D = B, Z = 0, N = -1, M = 2 }
enum U : ulong { A, B, Big = ulong.MaxValue, Big2 = 18446744073709551615 }
enum SB : sbyte { A = -128, B = 127, C = unchecked((sbyte)0x80) }
[Flags] enum F { None, X = 1, Y = 2, XY = X | Y, All = 3 }

class P
{
    static void T(E? v)
    {
        /*@a*/if (v == default(E?)) { Console.WriteLine("first"); }
        if (v == default) { Console.WriteLine("second"); }
    }

    static void Main()
    {
        foreach (var x in new E?[] { E.A, E.B, E.M, E.N, (E)7, null }) { T(x); }
    }
}
