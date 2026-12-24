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
        var a = new[] { i }; ref int r = ref a[0]; var v = r switch { var q => q };
        
        /*@a*/if (v == 1) { Console.WriteLine("first"); a[0] = 2; }
        if (v == 2) { Console.WriteLine("second"); }
         Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
