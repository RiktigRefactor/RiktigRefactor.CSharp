// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class C { public int Q { set { Action a = () => { value = 2; };
        /*@a*/if (value == 1) { Console.WriteLine("one"); a(); }
        if (value == 2) { Console.WriteLine("two"); }
} } }
class P
{

    static void Main()
    {
var c = new C(); for (var i = 0; i < 4; i++) { c.Q = i; }
    }
}
