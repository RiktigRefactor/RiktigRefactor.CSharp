// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{

    static void Main()
    {
var t = (v: 1, w: 2); Action a = () => t.v = 2;
        /*@a*/if (t.v == 1) { Console.WriteLine("one"); a(); }
        if (t.v == 2) { Console.WriteLine("two"); }
    }
}
