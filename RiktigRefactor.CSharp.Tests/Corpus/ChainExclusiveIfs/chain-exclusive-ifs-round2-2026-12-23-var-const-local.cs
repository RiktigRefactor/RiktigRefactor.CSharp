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
static void T() { const int v = 1; Action a = () => { };
        /*@a*/if (v == 1) { Console.WriteLine("one"); a(); }
        if (v == 2) { Console.WriteLine("two"); }
 int q; /*@b*/if (v == 1) { q = 1; Console.WriteLine(q); return; } if (v == 2) { Console.WriteLine("x"); } }
    static void Main()
    {
T();
    }
}
