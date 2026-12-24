// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{
static void L(out int v, Action a, int k) { v = k; 
        /*@a*/if (v == 1) { Console.WriteLine("one"); a(); }
        if (v == 2) { Console.WriteLine("two"); }
}
    static void Main()
    {
for (var i = 0; i < 4; i++) { var x = i; var k = i; L(out x, () => x = 2, k); }
    }
}
