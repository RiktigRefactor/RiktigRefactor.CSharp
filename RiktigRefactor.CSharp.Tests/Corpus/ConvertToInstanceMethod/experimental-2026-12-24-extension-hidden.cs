// ATTACK a q
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class Q { } static class X { public static int Twice(this Q q) => 1; }
class P
{
    public static int /*@a*/Twice(Q q) => 2;
    static void Main()
    {
        Console.WriteLine(new Q().Twice() + P.Twice(new Q()));
    }
}
