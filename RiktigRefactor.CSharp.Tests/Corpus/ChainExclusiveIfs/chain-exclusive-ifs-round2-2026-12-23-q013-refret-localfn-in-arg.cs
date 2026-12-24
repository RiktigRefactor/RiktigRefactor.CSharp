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
        
        /*@a*/if (v == 1) { Console.WriteLine("first"); R(); }
        if (v == 2) { Console.WriteLine("second"); }
        void R() => M(in v); 
        Console.WriteLine(v);
    }
static void M(in int x) { Unsafe.AsRef(in x) = 2; }
    static void Main()
    {
        for (var i = 0; i < 5; i++) { T(i); }
    }
}
