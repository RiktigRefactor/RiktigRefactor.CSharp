// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
class Cc { }
static class X { public static void Deconstruct(this Cc c, [UnscopedRef] out int x, out Span<int> y) { x = 0; y = new Span<int>(ref x); } }
class P
{
    static unsafe void T(int i)
    {
        if (new Cc() is not (var v, var s)) return;
        v = i;
        /*@a*/if (v == 1) { Console.WriteLine("first"); s[0] = 2; }
        if (v == 2) { Console.WriteLine("second"); }
         Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
