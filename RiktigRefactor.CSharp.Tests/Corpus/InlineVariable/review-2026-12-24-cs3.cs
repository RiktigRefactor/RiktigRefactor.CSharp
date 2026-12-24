// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int calls;
    static int Compute() { calls++; return 7; }
    static int Twice(int x) => 2 * x;
    [Conditional("NEVER_DEFINED")] static void Log(int x) { }
    static void Main()
    {
        var /*@a*/value = Compute();
        Log(value);
        Console.WriteLine(calls);
    }
}
