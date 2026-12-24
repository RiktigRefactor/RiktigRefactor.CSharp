// ATTACK a q
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class Q { public int V = 1; }
class P
{
    static int V = 5;
    static string /*@a*/Name(Q q) => V + "," + q.V;
    static void Main()
    {
        Console.WriteLine(Name(new Q()));
    }
}
