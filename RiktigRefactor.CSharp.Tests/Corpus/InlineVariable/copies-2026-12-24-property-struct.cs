// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int V; }
class P
{
    static void Main()
    {
        var s = new S { V = 1 };
        var /*@a*/value = s.V;
        s.V = 5;
        Console.WriteLine(value);
    }
}
