// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class C { void A() { field2 = 2; Q2 = 2; } int field2; public int Q2 { get; set { field = value; } } public int Q { get => field; set { field = value; Action a = () => { field = 2; };
        /*@a*/if (field == 1) { Console.WriteLine("one"); a(); }
        if (field == 2) { Console.WriteLine("two"); }
} } }
class P
{

    static void Main()
    {
var c = new C(); for (var i = 0; i < 4; i++) { c.Q = i; }
    }
}
