// ATTACK a q
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
interface I { int Twice() => 1; } class Q : I { }
class P
{
    public static int /*@a*/Twice(Q q) => 2;
    static void Main()
    {
        Console.WriteLine(((I)new Q()).Twice() + P.Twice(new Q()));
    }
}
