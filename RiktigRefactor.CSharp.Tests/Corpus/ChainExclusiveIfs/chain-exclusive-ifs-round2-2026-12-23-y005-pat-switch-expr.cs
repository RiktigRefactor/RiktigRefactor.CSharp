// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
class Cc { public void Deconstruct([UnscopedRef] out int x, out Span<int> y) { x = 0; y = new Span<int>(ref x); } }

class P
{
    static unsafe void T(int i)
    {
        int v = i; Console.WriteLine(new Cc() switch { (var a, var s) => F(a, s, i), _ => 0 });
        
        /*@a*/if (v == 1) { Console.WriteLine("first");  }
        if (v == 2) { Console.WriteLine("second"); }
        
    }
static int F(int a0, Span<int> s0, int i) { return 0; }
    static void U(int i) { Func<int> f = () => new Cc() switch { (var v, var s) when (v = i) >= 0 => G(v, s), _ => 0 }; }
    static int G(int v, Span<int> s) { return v; }
    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
