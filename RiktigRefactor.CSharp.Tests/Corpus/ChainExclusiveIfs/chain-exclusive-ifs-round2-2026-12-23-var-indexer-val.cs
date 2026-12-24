// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class C { public int this[int v, Action a] { set {
        /*@a*/if (v == 1) { Console.WriteLine("one"); a(); }
        if (v == 2) { Console.WriteLine("two"); }
} } }
class P
{

    static void Main()
    {
var c = new C(); for (var i = 0; i < 4; i++) { var x = i; c[x, () => x = 2] = 2; }
    }
}
