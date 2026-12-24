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
var acts = new List<Action>(); for (var v = 0; v < 4; v++) { Action a = () => { }; acts.Add(() => Console.WriteLine(v));
        /*@a*/if (v == 1) { Console.WriteLine("one"); a(); }
        if (v == 2) { Console.WriteLine("two"); }
} foreach (var x in acts) x();
    }
}
