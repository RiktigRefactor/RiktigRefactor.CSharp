// ATTACK a q
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class Q { public Q() { Console.WriteLine("Q"); } }
class P
{
    static int Side(int v) { Console.WriteLine("side" + v); return v; }
    static int /*@a*/Twice(int a, Q q, int b) => a - b;
    static void Main()
    {
        Console.WriteLine(Twice(Side(1), new Q(), Side(2)));
    }
}
