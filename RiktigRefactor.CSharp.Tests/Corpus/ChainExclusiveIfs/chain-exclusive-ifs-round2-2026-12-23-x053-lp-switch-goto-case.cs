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
        switch (i) { case 0: v = 2; goto case 1; case 1:
        /*@a*/if (v == 1) { Console.WriteLine("first"); if (i == 1) goto case 0; }
        if (v == 2) { Console.WriteLine("second"); }
        break; }
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
