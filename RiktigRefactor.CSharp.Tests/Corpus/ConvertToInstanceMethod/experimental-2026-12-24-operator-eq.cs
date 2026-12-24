// ATTACK a q
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class Q { public static bool operator ==(Q a, Q b) => true; public static bool operator !=(Q a, Q b) => false; }
class P
{
    static bool /*@a*/Name(Q q) => q == null;
    static void Main()
    {
        Console.WriteLine(Name(new Q()));
    }
}
