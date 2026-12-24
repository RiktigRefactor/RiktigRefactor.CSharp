// ATTACK a q
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class Q { } class R : Q { }
class P
{
    static string /*@a*/Name(Q q) => K(q);
    static string K(Q q) => "Q"; static string K(R q) => "R";
    static void Main()
    {
        Console.WriteLine(Name(new R()));
    }
}
