// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class Q { int v = 3; public static int F(Q q) => q.v; }
class P
{
    static void Main()
    {
        Console.WriteLine(/*@a*/Q.F(new Q()));
    }
}
