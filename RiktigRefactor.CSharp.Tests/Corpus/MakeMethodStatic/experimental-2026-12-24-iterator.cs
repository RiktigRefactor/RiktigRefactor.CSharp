// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    int f;
    IEnumerable<int> /*@a*/It() { yield return f; }
    static void Main()
    {
        var p = new P { f = 1 };
        var e = p.It();
        p.f = 2;
        Console.WriteLine(e.First());
    }
}
