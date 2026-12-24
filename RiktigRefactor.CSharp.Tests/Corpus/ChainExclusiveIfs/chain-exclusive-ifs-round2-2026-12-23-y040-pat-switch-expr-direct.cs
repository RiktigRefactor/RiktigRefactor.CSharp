// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
class Cc { public int k; public void Deconstruct([UnscopedRef] out int x, out Span<int> y) { x = k; y = new Span<int>(ref x); } }

class P
{
    static unsafe void T(int i)
    {
        Console.WriteLine(new Cc { k = i } switch { (var v, var s) => F(() => { return 0; }), });
        
        /*@a*/if (i == 1) { Console.WriteLine("first");  }
        if (i == 2) { Console.WriteLine("second"); }
        
    }
static int F(Func<int> f) => f();
    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
