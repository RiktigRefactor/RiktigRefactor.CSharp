// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    int f;
    static int Reset(ref P q) { q = new P { f = 9 }; return 1; }
    int /*@a*/Get(int a) => f + a;
    static void Main()
    {
        P p = new P { f = 1 };
        Console.WriteLine(p.Get(Reset(ref p)));
    }
}
