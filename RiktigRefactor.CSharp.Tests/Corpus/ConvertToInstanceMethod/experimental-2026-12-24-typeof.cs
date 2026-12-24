// ATTACK a q
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class Q { }
class P
{
    static string /*@a*/Name(Q q) => typeof(P).Name + nameof(Q);
    static void Main()
    {
        Console.WriteLine(Name(new Q()));
    }
}
