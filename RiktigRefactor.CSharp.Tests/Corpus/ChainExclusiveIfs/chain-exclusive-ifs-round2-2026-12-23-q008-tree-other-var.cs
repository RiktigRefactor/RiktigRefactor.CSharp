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
        var w = v; Expression<Func<int>> e = () => w;
        /*@a*/if (v == 1) { Console.WriteLine("first"); System.Linq.Expressions.Expression.Lambda<Action>(System.Linq.Expressions.Expression.Assign(e.Body, System.Linq.Expressions.Expression.Constant(2))).Compile()(); }
        if (v == 2) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 5; i++) { T(i); }
    }
}
