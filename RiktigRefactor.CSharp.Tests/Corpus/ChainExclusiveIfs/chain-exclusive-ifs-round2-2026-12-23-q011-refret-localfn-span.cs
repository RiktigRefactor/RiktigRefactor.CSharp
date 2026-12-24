// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

class P
{
    static unsafe void T(int i)
    {
        int v = i;
        
        /*@a*/if (v == 1) { Console.WriteLine("first"); S()[0] = 2; }
        if (v == 2) { Console.WriteLine("second"); }
        Span<int> S() => new Span<int>(ref v);
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 5; i++) { T(i); }
    }
}
