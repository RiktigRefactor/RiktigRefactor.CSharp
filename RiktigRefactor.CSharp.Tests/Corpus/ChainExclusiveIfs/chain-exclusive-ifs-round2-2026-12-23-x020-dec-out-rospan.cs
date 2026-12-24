// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{
    static unsafe void T(int i)
    {
        int v = i;
        var s = M(out v); v = i;
        /*@a*/if (v == 1) { Console.WriteLine("first"); MemoryMarshal.CreateSpan(ref MemoryMarshal.GetReference(s), 1)[0] = 2; }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }
static ReadOnlySpan<int> M([UnscopedRef] out int x) { x = 0; return new ReadOnlySpan<int>(in x); }
    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
