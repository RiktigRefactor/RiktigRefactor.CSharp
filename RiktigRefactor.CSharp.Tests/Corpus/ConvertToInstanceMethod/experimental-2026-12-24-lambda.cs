// ATTACK a q
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class Q { public int V; }
class P
{
    static Func<int> /*@a*/Name(Q q) { var h = q; return () => h.V + q.V; }
    static void Main()
    {
        Func<Q, int> f = z => 1;
        var q0 = new Q { V = 3 };
        Console.WriteLine(Name(q0)());
    }
}
