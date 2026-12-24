// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
ref struct W { public Span<int> s; public static implicit operator W(Span<int> s) => new W { s = s }; }
class P
{
    static unsafe void T(int i)
    {
        int v = i;
        W s = M(out v); v = i;
        /*@a*/if (v == 1) { Console.WriteLine("first"); s.s[0] = 2; }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }
static Span<int> M([UnscopedRef] out int x) { x = 0; return new Span<int>(ref x); }
    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
