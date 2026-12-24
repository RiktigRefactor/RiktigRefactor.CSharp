// ATTACK a value
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int Set(ref Func<int, int> g) { g = x => 100; return 1; }
    static void Main()
    {
        Func<int, int> f = x => x;
        Console.WriteLine(f(/*[a*/Set(ref f)/*]a*/));
    }
}
