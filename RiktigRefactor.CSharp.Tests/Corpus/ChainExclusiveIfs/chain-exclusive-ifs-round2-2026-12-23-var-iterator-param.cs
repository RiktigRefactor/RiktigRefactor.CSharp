// ATTACK a -
// ATTACK b -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{
static IEnumerable<int> It(int v) { Action a = () => { };
        /*@a*/if (v == 1) { Console.WriteLine("one"); a(); }
        if (v == 2) { Console.WriteLine("two"); }
 yield return v; /*@b*/if (v == 1) { yield return 5; } if (v == 2) { yield return 6; } }
    static void Main()
    {
foreach (var x in It(1)) { Console.WriteLine(x); }
    }
}
