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
        System.DayOfWeek v = (DayOfWeek)i;
        
        /*@a*/if (v == DayOfWeek.Monday) { Console.WriteLine("first");  }
        if (v == DayOfWeek.Tuesday) { Console.WriteLine("second"); }
        
        Console.WriteLine(v);
    }

    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
